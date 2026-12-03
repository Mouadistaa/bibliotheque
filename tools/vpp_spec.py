#!/usr/bin/env python3
"""
vpp_spec.py — extrait la conception d'un projet Visual Paradigm (.vpp) en Markdown lisible.

Usage :
    python tools/vpp_spec.py docs/conception/Bibliotheque.vpp > docs/conception/SPEC.md

Lecture seule : le .vpp est ouvert en mode read-only (aucune modification possible).
Le .vpp est une base SQLite ; chaque élément y est stocké dans un format texte propre
à Visual Paradigm, analysé ici par un petit parseur.
"""
import re
import sqlite3
import sys
from collections import defaultdict

# ----------------------------------------------------------------------------- parseur
class Obj:
    __slots__ = ("id", "name", "type", "props")
    def __init__(self, id_, name, type_, props):
        self.id, self.name, self.type, self.props = id_, name, type_, props
    def get(self, k, d=None):
        return self.props.get(k, d)
    def __repr__(self):
        return f"<{self.type} {self.name!r}>"

class Ref(str):
    """Adresse <a:b:c> vers un autre élément ; .target = dernier identifiant."""
    @property
    def target(self):
        return re.split(r"[:]", self)[-1].split("$")[-1]

class Parser:
    def __init__(self, s):
        self.s, self.i = s, 0
    def ws(self):
        while self.i < len(self.s) and self.s[self.i] in " \t\r\n":
            self.i += 1
    def peek(self):
        self.ws(); return self.s[self.i] if self.i < len(self.s) else ""
    def string(self):
        assert self.s[self.i] == '"'; self.i += 1; out = []
        while True:
            ch = self.s[self.i]
            if ch == "\\": out.append(self.s[self.i + 1]); self.i += 2; continue
            if ch == '"': self.i += 1; return "".join(out)
            out.append(ch); self.i += 1
    def obj(self):
        m = re.compile(r'([A-Za-z0-9._]+):(NULL|"(?:[^"\\]|\\.)*"):(\w+) \{').match(self.s, self.i)
        assert m, self.s[self.i:self.i + 80]
        name = None if m.group(2) == "NULL" else Parser(m.group(2)).string()
        self.i = m.end(); props = {}
        while True:
            if self.peek() == "}": self.i += 1; break
            km = re.compile(r"(@?\w+)=").match(self.s, self.i); assert km, self.s[self.i:self.i + 80]
            self.i = km.end(); props[km.group(1).lstrip("@")] = self.value()
            self.ws()
            if self.s[self.i] == ";": self.i += 1
        return Obj(m.group(1), name, m.group(3), props)
    def value(self):
        c = self.peek()
        if c == '"': return self.string()
        if c == "<":
            j = self.s.index(">", self.i); v = Ref(self.s[self.i + 1:j]); self.i = j + 1; return v
        if c == "{":
            self.i += 1; o = self.obj(); self.ws()
            assert self.s[self.i] == "}"; self.i += 1; return o
        if c == "(":
            self.i += 1; items = []; ui = {}
            while True:
                c = self.peek()
                if c == ")": self.i += 1; break
                if c == ",": self.i += 1; continue
                if c == "@":
                    km = re.compile(r"@(\w+)=").match(self.s, self.i); self.i = km.end()
                    ui[km.group(1)] = self.value(); self.ws()
                    if self.s[self.i] == ";": self.i += 1
                    continue
                items.append(self.value())
            return ui if ui and not items else items
        m = re.compile(r"[^;,)\s]+").match(self.s, self.i); self.i = m.end(); v = m.group(0)
        return None if v == "NULL" else v

def parse(text):
    p = Parser(text); p.ws(); return p.obj()

def walk(o):
    """Tous les objets imbriqués (attributs, opérations, paramètres, extrémités…)."""
    yield o
    for v in o.props.values():
        for x in (v if isinstance(v, list) else [v]):
            if isinstance(x, Obj): yield from walk(x)

# ----------------------------------------------------------------------------- chargement
def load(path):
    con = sqlite3.connect(f"file:{path}?mode=ro", uri=True)
    D = lambda x: x.decode("utf-8") if isinstance(x, bytes) else x
    me = {}
    for i, t, p, n, d in con.execute("select ID, MODEL_TYPE, PARENT_ID, NAME, DEFINITION from MODEL_ELEMENT"):
        o = parse(D(d)); o.props["_parent"] = p; me[i] = o
    allobj = {}
    for o in me.values():
        for x in walk(o): allobj[x.id] = x
    diags = [(i, t, p, n, parse(D(d))) for i, t, p, n, d in con.execute("select ID, DIAGRAM_TYPE, PARENT_MODEL_ID, NAME, DEFINITION from DIAGRAM")]
    shapes = defaultdict(list)
    for i, t, dg, m, comp, d in con.execute("select ID, SHAPE_TYPE, DIAGRAM_ID, MODEL_ELEMENT_ID, COMPOSITE_MODEL_ELEMENT_ADDRESS, DEFINITION from DIAGRAM_ELEMENT"):
        shapes[dg].append((i, t, m, parse(D(d))))
    return me, allobj, diags, shapes

def num(v, d=0):
    try: return int(v)
    except (TypeError, ValueError): return d

def geom(o):
    return num(o.get("x")), num(o.get("y")), num(o.get("width")), num(o.get("height"))

# ----------------------------------------------------------------------------- rendu
VIS = {"71": "+", "65": "-", "68": "#", "73": "~"}
STATIC = ("65", "classifier")
STD_ATTR = {"pmLastModified", "pmAuthor", "type", "type_string", "pmCreateDateTime", "_modelViews",
            "lastModifiedTime", "_modelEditable", "scope", "visibility", "_parent", "documentation_plain"}   # VP enregistre {static} sous la forme scope=65

def tname(allobj, o):
    t = o.get("type")
    if isinstance(t, Ref): return allobj[t.target].name if t.target in allobj else "?"
    if isinstance(t, Obj): return t.name
    return o.get("type_string") or ""

def main(path):
    me, allobj, diags, shapes = load(path)
    out = []
    w = out.append
    by_type = defaultdict(list)
    for o in me.values(): by_type[o.type].append(o)
    dname = {i: n for i, t, p, n, o in diags}

    w("# Spécification extraite du .vpp\n")
    w(f"Source : `{path}` — généré par `tools/vpp_spec.py`. **Ne pas éditer à la main** : relancer le script.\n")
    w("Ce fichier est la traduction fidèle du projet Visual Paradigm. En cas de doute, c'est lui (donc le .vpp) qui fait foi, pas les roadmaps.\n")
    counts = defaultdict(int)
    for i, t, p, n, o in diags: counts[t] += 1
    w("## 0. Inventaire des diagrammes\n")
    for t, n in sorted(counts.items()): w(f"- {t} : {n}")
    w("")

    # ---- classes
    w("## 1. Diagramme de classes\n")
    classes = sorted(by_type["Class"], key=lambda o: o.name)
    gens = []
    for g in by_type["Generalization"]:
        f, t = g.get("fromModel"), g.get("toModel")
        gens.append((allobj[f.target].name, allobj[t.target].name))
    for c in classes:
        flags = []
        if c.get("abstract") == "T": flags.append("{abstract}")
        parents = [sup for sup, sub in gens if sub == c.name]
        w(f"### Classe `{c.name}` {' '.join(flags)}".rstrip())
        if parents: w(f"Hérite de : `{'`, `'.join(parents)}`")
        attrs = [x for x in (c.get("Child") or []) if isinstance(x, Obj) and x.type == "Attribute"]
        ops = [x for x in (c.get("Child") or []) if isinstance(x, Obj) and x.type == "Operation"]
        w("\n| Attribut | Type | Visibilité | Remarque |\n|---|---|---|---|")
        for a in attrs:
            rem = []
            if a.get("scope") in STATIC: rem.append("{static}")
            if a.name.startswith("/"): rem.append("dérivé")
            for k, val in a.props.items():          # tout autre réglage VP (ex. Derived coché, valeur initiale)
                if k in STD_ATTR or val in (None, "F"): continue
                if "deriv" in k.lower() and val == "T": rem.append("dérivé"); continue
                rem.append(f"{k}={val if not isinstance(val, Obj) else (val.get('value_string') or val.name)}")
            w(f"| `{a.name}` | `{tname(allobj, a)}` | {VIS.get(a.get('visibility'), '-')} | {' '.join(rem)} |")
        w("\n| Opération | Paramètres | Retour | Remarque |\n|---|---|---|---|")
        for op in ops:
            params = [p for p in (op.get("Child") or []) if isinstance(p, Obj) and p.type == "Parameter"]
            ps = ", ".join(f"{p.name} : {tname(allobj, p)}" for p in params)
            rt = op.get("returnType")
            rts = allobj[rt.target].name if isinstance(rt, Ref) and rt.target in allobj else (rt.name if isinstance(rt, Obj) else (op.get("returnType_string") or ""))
            if not rts and tname(allobj, op): rts = tname(allobj, op)
            rem = ["{static}"] if op.get("scope") in STATIC else []
            if op.get("description"): rem.append(op.get("description").replace("\n", " "))
            w(f"| {VIS.get(op.get('visibility'), '+')}`{op.name}` | {ps} | {rts} | {' '.join(rem)} |")
        subs = [x for x in (c.get("Child") or []) if isinstance(x, Ref)]
        w("")
    w("### Associations\n")
    w("| De | Nom | Vers | Multiplicité (de → vers) |\n|---|---|---|---|")
    for a in by_type["Association"]:
        f, t = a.get("from"), a.get("to")
        if not (isinstance(f, Obj) and isinstance(t, Obj)): continue
        fe, te = f.get("EndModelElement"), t.get("EndModelElement")
        fn = allobj[fe.target].name if isinstance(fe, Ref) and fe.target in allobj else "?"
        tn = allobj[te.target].name if isinstance(te, Ref) and te.target in allobj else "?"
        if allobj.get(fe.target if isinstance(fe, Ref) else "", Obj("", "", "", {})).type != "Class": continue
        mf, mt = f.get("multiplicity") or "non précisée", t.get("multiplicity") or "non précisée"
        w(f"| `{fn}` | {a.name or ''} | `{tn}` | {mf} → {mt} |")
    w("\n### Généralisations\n")
    for sup, sub in gens: w(f"- `{sub}` hérite de `{sup}`")
    w("")

    # ---- cas d'utilisation
    w("## 2. Cas d'utilisation\n")
    pk = {o.id: o for o in by_type["Package"]}
    def path_of(o):
        ch = []; p = o.get("_parent")
        while p in pk: ch.append(pk[p].name); p = pk[p].get("_parent")
        return " › ".join(reversed(ch))
    ucd = [i for i, t, p, n, o in diags if t == "UseCaseDiagram"]
    on_diag = {m for d in ucd for _, _, m, _ in shapes[d]}
    w("| ID | Cas d'utilisation | Paquetage | Sur le diagramme |\n|---|---|---|---|")
    for u in sorted(by_type["UseCase"], key=lambda o: o.get("userID") or ""):
        w(f"| {u.get('userID') or ''} | {u.name} | {path_of(u)} | {'oui' if u.id in on_diag else '**non**'} |")
    w("\n### Relations entre cas\n")
    for t in ("Include", "Extend"):
        for r in by_type[t]:
            f, to = r.get("fromModel"), r.get("toModel")
            w(f"- «{t.lower()}» : `{allobj[f.target].name}` → `{allobj[to.target].name}`")
    w("\n### Acteurs\n")
    for a in by_type["Actor"]: w(f"- {a.name}")
    w("")

    # ---- rattachement des diagrammes
    w("## 2 bis. Rattachement des diagrammes (diagramme → élément parent)\n")
    w("| Diagramme | Type | Rattaché à |\n|---|---|---|")
    for i, t, p, n, o in sorted(diags, key=lambda d: (d[1], d[3])):
        par = me.get(p)
        w(f"| {n} | {t} | {(par.type + ' ' + repr(par.name)) if par else '(racine)'} |")
    w("")

    # ---- séquences
    w("## 3. Diagrammes de séquence (contenu exact, dans l'ordre des numéros)\n")
    w("Format : `n° : émetteur → récepteur : message` ; «create» = message de création ; les gardes sont dans le texte du message.\n")
    seqs = sorted([d for d in diags if d[1] == "InteractionDiagram"], key=lambda d: d[3])
    for i, t, p, n, o in seqs:
        w(f"### {n}\n")
        life = {}
        for sid, st, m, so in shapes[i]:
            if st in ("InteractionLifeLine", "InteractionActor") and m in me:
                L = me[m]; stereo = ""
                for s in (L.get("stereotypes") or []):
                    if isinstance(s, Ref) and s.target in allobj: stereo = f"«{allobj[s.target].name}» "
                label = L.name if st == "InteractionActor" else f"{L.name or ''}:{L.get('baseClassifier_string') or ''}"
                life[m] = f"{stereo}{label}"
        w("Lignes de vie : " + ", ".join(f"`{v}`" for v in life.values()) + "\n")
        msgs = []
        for sid, st, m, so in shapes[i]:
            if st == "Message" and m in me:
                M = me[m]
                fe, te = M.get("from"), M.get("to")
                fr = life.get(fe.get("EndModelElement").target, "?") if isinstance(fe, Obj) else "?"
                to = life.get(te.get("EndModelElement").target, "?") if isinstance(te, Obj) else "?"
                kind = {"2": "«create» ", "1": "(retour) ", "3": "«destroy» "}.get(M.get("type"), "")
                msgs.append((M.get("sequenceNumber") or "", fr, to, kind + (M.name or "")))
        def key(s):
            return [int(x) if x.isdigit() else 0 for x in re.split(r"[.]", s[0] or "0")]
        for sq, fr, to, txt in sorted(msgs, key=key):
            w(f"- **{sq}** : `{fr}` → `{to}` : `{txt}`")
        w("")

    # ---- activités
    w("## 4. Diagrammes d'activité\n")
    for i, t, p, n, o in sorted([d for d in diags if d[1] == "ActivityDiagram"], key=lambda d: d[3]):
        w(f"### {n}\n")
        nodes, flows = {}, []
        for sid, st, m, so in shapes[i]:
            if m in me and me[m].type in ("ActivityAction", "InitialNode", "ActivityFinalNode", "DecisionNode", "ForkNode", "JoinNode", "MergeNode", "Activity"):
                N = me[m]
                label = {"InitialNode": "(début)", "ActivityFinalNode": "(fin)", "ForkNode": "(fourche)", "JoinNode": "(jointure)",
                         "DecisionNode": f"◇ {N.name or ''}".strip(), "MergeNode": "(fusion)", "Activity": f"[activité appelée] {N.name}"}.get(N.type, N.name)
                nodes[m] = (label, geom(so)[1])
        for sid, st, m, so in shapes[i]:
            if st == "ControlFlow" and m in me:
                F = me[m]; f, to = F.get("fromModel"), F.get("toModel")
                if isinstance(f, Ref) and isinstance(to, Ref):
                    flows.append((nodes.get(f.target, ("?", 0)), nodes.get(to.target, ("?", 0)), F.name or ""))
        for (a, ay), (b, by), g in sorted(flows, key=lambda x: (x[0][1], x[1][1])):
            w(f"- {a} → {b}" + (f"  **[{g}]**" if g else ""))
        w("")

    # ---- états
    w("## 5. Diagrammes d'états-transitions\n")
    for i, t, p, n, o in sorted([d for d in diags if d[1] == "StateDiagram"], key=lambda d: d[3]):
        w(f"### {n}\n")
        st_names = {}
        for sid, st, m, so in shapes[i]:
            if m in me and me[m].type in ("State2", "InitialPseudoState", "FinalState2"):
                S = me[m]
                st_names[m] = {"InitialPseudoState": "(initial)", "FinalState2": "(final)"}.get(S.type, S.name)
        w("États : " + ", ".join(f"`{v}`" for v in st_names.values() if not v.startswith("(")) + "\n")
        for sid, st, m, so in shapes[i]:
            if st == "Transition2" and m in me:
                T = me[m]; f, to = T.get("fromModel"), T.get("toModel")
                g = T.get("guard"); gs = ""
                if isinstance(g, Ref) and g.target in allobj:
                    G = allobj[g.target]; spec = G.get("specification")
                    txt = (spec.get("value_string") if isinstance(spec, Obj) else None) or G.get("value_string") or G.name or ""
                    gs = f" — garde : `[{txt}]`"
                w(f"- {st_names.get(f.target, '?')} → {st_names.get(to.target, '?')} : `{T.name or ''}`{gs}")
        w("")
    print("\n".join(out))

if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit("usage : python tools/vpp_spec.py <fichier.vpp>")
    sys.stdout.reconfigure(encoding="utf-8")
    main(sys.argv[1])
