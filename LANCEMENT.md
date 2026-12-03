# Lancer Claude Code sur le projet Bibliothèque

## 1. Installer le kit (une fois)

1. Le dépôt doit exister : c'est la tâche M1 de Mouad (rendez-vous R1). Clone-le, par exemple dans `C:\dev\bibliotheque`.
2. Copie **tout le contenu de ce dossier** à la racine du dépôt, à côté de `Bibliotheque.slnx` :
   ```
   bibliotheque/
   ├── CLAUDE.md                     instructions permanentes de Claude Code
   ├── LANCEMENT.md                  ce fichier
   ├── .claude/settings.json         garde-fous : .vpp intouchable, pas de merge, pas de force push
   ├── .claude/commands/             /tache, /conformite, /spec
   ├── tools/vpp_spec.py             extrait le .vpp en Markdown (lecture seule)
   └── docs/
       ├── conception/SPEC.md        la conception, lisible par Claude Code
       ├── conception/ECARTS.md      écarts roadmaps ↔ .vpp et décisions
       └── roadmaps/*.pdf            les deux roadmaps
   ```
3. Python est nécessaire pour régénérer `SPEC.md` : `winget install Python.Python.3.12`, puis vérifie avec `py --version`.
4. Vérifie que `docs/conception/Bibliotheque.vpp` est bien **la version finale** du projet, celle où tu as coché « Derived ». Puis régénère la spec :
   ```
   py tools/vpp_spec.py docs/conception/Bibliotheque.vpp > docs/conception/SPEC.md
   ```
5. Commite le kit sur une branche, par une PR que Mouad relit : `docs/kit-claude-code` (`docs: kit Claude Code`). Il en profite aussi.

## 2. Avant de lancer : le `.vpp` du dépôt doit être le bon

Le kit correspond au `.vpp` du 3 décembre, celui qui intègre la décision E2 (on ne supprime pas une oeuvre réservée). Mouad doit mettre **ce** fichier dans `docs/conception/Bibliotheque.vpp`. Claude Code applique ensuite les changements de code listés dans `ECARTS.md` (point E2) pendant B4a, B4b et B4c.

Facultatif : la valeur initiale `21` de `dureeEmprunt` dans Visual Paradigm (`ECARTS.md`, point E1).

## 3. Lancer

Dans un terminal, à la racine du dépôt : `claude`. Puis colle **un** de ces deux prompts.

### A. Tu ne fais que tes tâches (B), Mouad fait les siennes

```
Tu travailles sur le projet Bibliothèque. Lis CLAUDE.md, puis docs/conception/ECARTS.md, puis parcours docs/conception/SPEC.md (régénère-le d'abord comme indiqué dans CLAUDE.md §2).
Je suis Baptiste : tu ne réalises QUE mes tâches B0 à B5, et tu ne modifies aucun fichier dont Mouad est propriétaire.
Commence sans rien coder : dis-moi quels rendez-vous (R1 à R6) sont déjà fusionnés sur origin/main, quelle est ma prochaine tâche, et si sa condition de départ est remplie. Ensuite, attends que je lance /tache <code>.
```

### B. Claude Code fait tout le projet

```
Tu travailles sur le projet Bibliothèque. Lis CLAUDE.md, puis docs/conception/ECARTS.md, puis parcours docs/conception/SPEC.md (régénère-le d'abord comme indiqué dans CLAUDE.md §2).
Tu réalises toutes les tâches, B et M, dans l'ordre de CLAUDE.md §9 (« si une seule personne fait tout »). Une tâche à la fois : branche, code, vérification, PR, puis tu t'arrêtes pour que je relise et fusionne avant la tâche suivante.
Commence sans rien coder : fais l'état des lieux (ce qui est déjà sur origin/main) et dis-moi par quelle tâche on commence.
```

## 4. Le rythme ensuite

1. `/tache B2`, et ainsi de suite. Claude Code va jusqu'à la PR et te fait un compte rendu.
2. Tu relis la PR : `gh pr view --web`, ou sur GitHub.
3. Mouad approuve, et toi tu fusionnes. Claude Code ne fusionne jamais.
4. Si la PR est un rendez-vous, tu l'annonces sur Discord (« R3 est sur main »).
5. Tâche suivante.

**Avant R6 et la recette croisée**, lance `/conformite`. C'est l'audit complet code ↔ `.vpp`, celui que fera le professeur.

**Si Mouad modifie le `.vpp`** : `git pull`, puis `/spec`. Claude Code dit ce qui a changé et ce qu'il faut adapter.

## 5. Ce que Claude Code ne fera pas (exprès)

- Modifier le `.vpp` : c'est Mouad, dans Visual Paradigm.
- Fusionner une PR, pousser sur `main`, forcer un push.
- Ajouter une règle, une page ou une opération qui n'est pas dans le `.vpp`. Il s'arrête et demande.
- Les clics Visual Studio des roadmaps : il fait la même chose en ligne de commande (`dotnet`, `git`, `gh`, `docker`).
- Les tâches non techniques : B0 (installer ton poste), M0, la recette dans le navigateur, le rapport Google Docs. Il peut t'aider à les préparer si tu lui demandes.
