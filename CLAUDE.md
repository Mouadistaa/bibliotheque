# Projet Bibliothèque — instructions pour Claude Code

Application C# / .NET 10 qui **implémente à l'identique** la conception UML
`docs/conception/Bibliotheque.vpp` (Visual Paradigm). Projet de M2 MIAGE, binôme
Baptiste Fumeron-Lecomte (tâches **B**) et Mouad Sahraoui Doukkali (tâches **M**).
Langue du projet : **français** (code métier, commentaires, commits, PR, messages à l'utilisateur).

## 1. Hiérarchie des sources : qui a raison en cas de désaccord

1. **`docs/conception/Bibliotheque.vpp`**, lu à travers **`docs/conception/SPEC.md`** (extraction fidèle, générée par script). C'est la seule référence fonctionnelle.
2. **`docs/conception/ECARTS.md`** : décisions déjà prises sur les points où les roadmaps et le `.vpp` divergent.
3. **Les roadmaps** `docs/roadmaps/Roadmap_Baptiste.pdf` et `docs/roadmaps/Roadmap_Mouad.pdf` : l'ordre des tâches, les branches, et le code de référence à recopier.
4. Ton propre jugement : **jamais** pour une règle métier. Seulement pour faire compiler un code technique (voir §7).

Si les roadmaps contredisent `SPEC.md` sur un point absent d'`ECARTS.md`, **arrête-toi et demande** (voir §8).

## 2. Premier réflexe à chaque session

```bash
git fetch --all --prune && git status
python tools/vpp_spec.py docs/conception/Bibliotheque.vpp > docs/conception/SPEC.md   # Windows : py au lieu de python
git diff --stat docs/conception/SPEC.md
```
Si `SPEC.md` a changé, le `.vpp` a été modifié depuis la dernière extraction. Lis le diff et signale-le avant de coder.
Python est absent ? `winget install Python.Python.3.12`.

## 3. Architecture (BCE) : un projet par stéréotype des diagrammes de séquence

| Stéréotype | Ligne de vie | Projet | Contenu |
|---|---|---|---|
| «boundary» | `:IHM` | `src/Bibliotheque.Web` | `IHM` (partial, un fichier par paquetage) + pages Blazor |
| «control» | `:Gestion` | `src/Bibliotheque.Controle` | `Gestion` (partial) + `BibliothequeContext` (EF Core) |
| «entity» | `:Usager`, `:Oeuvre`… | `src/Bibliotheque.Entites` | les 7 classes du diagramme de classes |
| tests | — | `tests/Bibliotheque.Tests` | xUnit, SQLite en mémoire |

Dépendances : `Web → Controle → Entites`, jamais l'inverse. Les entités ne connaissent ni EF Core ni Blazor.
Stack : .NET 10, C# 14, Blazor (Interactive Server), EF Core 10 + Npgsql, PostgreSQL 17 (Docker), xUnit, GitHub Actions.

## 4. Règles de traduction UML → C# (non négociables)

- **Noms** : ceux du `.vpp` en PascalCase, sans accent. `modifierUsager` → `ModifierUsager`, `Réservation` → `Reservation`, `nbRésa` → `NbResa`.
- **Attribut** `-nom : type` → `public T Nom { get; private set; }`. Types : `string`, `int`, `bool` (boolean), `DateOnly` (Date).
- **Attribut dérivé** (`/nbEmprunts`, `/nbRésa`, ou case *Derived* cochée) → propriété **calculée**, jamais stockée.
- **`{static}`** → membre statique. `identification(...)` `{static}` → méthode d'extension dans `Identifications.cs` (`db.Usagers.Identification(nom)`).
- **`{abstract}`** → `abstract class` (`Oeuvre`). Généralisation → héritage (`Livre : Oeuvre`), une seule table avec la colonne `type`.
- **Association et multiplicité** : liste côté `0..*`, référence + `…Id` côté `1`, nullable côté `0..1`.
- **Machine à états** → `enum Statut…` + propriété calculée `Statut` (l'état se déduit des attributs). Chaque état du `.vpp` = une valeur, rien de plus.
- **Une méthode de `Gestion` = un diagramme de séquence** (les extensions «extend» ajoutent des messages gardés à la méthode du cas de base) :
  - message 1 (`public void xxx(...)` vers `:IHM`) → `void IHM.Xxx(...)` ;
  - message 2 (`public booléen xxx(...)` vers `:Gestion`) → `bool Gestion.Xxx(...)` ;
  - messages 3, 4, 5… → **une ligne par message, dans l'ordre**, avec en commentaire de fin de ligne `// n : texte du message` (`// 3 (3) : …` quand une extension renumérote) ;
  - garde `[condition]` → `if` juste avant le message ; «create» → `new …` ajouté au contexte ;
  - `Today()` → `Calendrier.Today()` ;
  - une identification qui ne trouve rien → `return false;`. Tout est enregistré par un seul `SaveChanges()` à la fin.
- **`supprimerXxx()`** → l'entité se marque (`ISupprimable.EstSupprime`), et `BibliothequeContext.SaveChanges` la supprime.
- **Aucune opération métier, aucune page, aucune règle absente du `.vpp`.** Les seuls contrôles hors diagrammes autorisés sont ceux listés dans `ECARTS.md` (§ « Contrôles techniques autorisés »).

## 5. Mode de travail : une tâche = une branche = une PR

- Les tâches sont codées **B0…B5** (Baptiste) et **M0…M5** (Mouad). Leur détail est dans la roadmap correspondante (index en §9). La commande `/tache <code>` déroule une tâche complète.
- **Condition de départ** : vérifie sur `origin/main` que le rendez-vous attendu (R1…R6) est fusionné. Sinon, stop : dis ce qui manque.
- **Branches** : le nom exact donné par la roadmap (`feature/…`, `test/…`, `fix/…`, `docs/…`). Créée depuis `origin/main` à jour, sauf pour les branches empilées (B4b sur B4a, M4b sur M4a).
- **Commits** : `type(portée): description` en français (`feat`, `fix`, `test`, `docs`, `conception`, `chore`), comme dans la roadmap.
- **PR** : `gh pr create` avec le titre de la roadmap (`B4a · Gestion Gérer usager et oeuvres`) et le modèle `.github/pull_request_template.md` rempli. Relecteur : l'autre membre du binôme (`--reviewer`).
- **Interdits Git** : pousser sur `main`, fusionner une PR (c'est l'humain qui fusionne après relecture), `--force`, réécrire l'historique d'une branche partagée.
- **Propriété des fichiers** : chaque fichier a un propriétaire (tableau « Les fichiers : qui touche à quoi » de la roadmap). En mode « tâches B seulement », **ne modifie aucun fichier de Mouad**. S'il le faut, écris le changement demandé et laisse l'humain le transmettre.

## 6. Commandes

```bash
dotnet build Bibliotheque.slnx            # 0 erreur exigé
dotnet test Bibliotheque.slnx             # tout vert exigé
docker compose up -d                      # PostgreSQL de dev (localhost:5432)
dotnet run --project src/Bibliotheque.Web # http://localhost:5080
docker exec -it bibliotheque-postgres psql -U bibliotheque -d bibliotheque -c "\dt"
docker compose down -v                    # repartir d'une base vide (EnsureCreated ne migre pas)
gh pr create --base main --title "…" --body-file …  ;  gh pr checks
```

## 7. Le code des roadmaps

- Il est **déjà conforme** : recopie-le tel quel, fichier par fichier. Il a été extrait d'un PDF, donc **répare les coupures de ligne**, mais ne change rien d'autre.
- Il n'a pas pu être compilé quand les roadmaps ont été écrites. Si une erreur de compilation ou un test rouge vient de ce code :
  - fais **la correction minimale** qui garde la même intention ;
  - signale-la dans la PR (section « Ce qui change ») et dans ton compte rendu ;
  - ne change jamais une règle métier pour faire passer un test.
- **Vérifie chaque fichier contre `SPEC.md`** avant de commiter : mêmes noms, mêmes paramètres dans le même ordre, mêmes numéros et gardes. Le code d'une roadmap peut contenir une erreur ; `SPEC.md` gagne, sauf décision contraire dans `ECARTS.md`.
- Pas de migrations EF Core (`EnsureCreated`, comme la roadmap). Pas de paquets NuGet hors de la roadmap. Pas de secrets dans le dépôt (Kapps'UL : `dotnet user-secrets`).

## 8. Quand t'arrêter et demander (n'improvise jamais dans ces cas)

- Un écart roadmap ↔ `SPEC.md` absent d'`ECARTS.md`, ou un point marqué **À TRANCHER** dans `ECARTS.md`.
- Le besoin d'une opération, d'un attribut ou d'un état qui n'existe pas dans le `.vpp`.
- Une condition de départ (rendez-vous) non remplie sur `origin/main`.
- Une modification du `.vpp` : **tu ne modifies jamais `docs/conception/Bibliotheque.vpp`**. Seul Mouad le change, dans Visual Paradigm.

## 9. Index des tâches dans les roadmaps (pages du PDF)

| Tâche | Roadmap | Pages | Branche | Rendez-vous |
|---|---|---|---|---|
| B0 poste | Baptiste | 10-11 | — | — |
| B1 lecture conception | Baptiste | 11-13 | — | attend R1 |
| B2 Docker, CI, mise en page | Baptiste | 14-24 | `feature/socle-technique` | → R2′ |
| relire M2 | Baptiste | 24 | — | — |
| B3 EF Core, coquilles, BaseDeTest | Baptiste | 25-37 | `feature/socle-donnees` | attend R2 → **R3** |
| B4a Gestion (8 cas) | Baptiste | 37-43 | `feature/gestion-catalogue` | attend R3 → **R4a** |
| B4b IHM et pages | Baptiste | 43-53 | `feature/ihm-catalogue` (sur B4a) | — |
| B4c tests | Baptiste | 53-57 | `test/gerer-catalogue` | attend R4a (+R4b pour 3 tests) |
| B5 démo, Docker, CI PostgreSQL, Kapps'UL | Baptiste | 58-66 | `feature/demo-deploiement` | attend R5 → R6 |
| M0 poste + validation .vpp | Mouad | 10-12 | — | — |
| M1 squelette solution | Mouad | 12-17 | `main` (seul commit direct) | → **R1** |
| M2 entités | Mouad | 17-34 | `feature/entites` | → **R2** |
| M3 tests entités | Mouad | 34-40 | `test/entites` | — |
| M4a Gestion réservation | Mouad | 40-45 | `feature/gestion-reservation` | attend R3 → **R4b** |
| M4b IHM et pages | Mouad | 45-53 | `feature/ihm-reservation` (sur M4a) | — |
| M4c tests | Mouad | 53-57 | `test/gerer-reservation` | attend R4a + R4b |
| M5 accueil, traçabilité | Mouad | 57-65 | `docs/tracabilite` | attend R5 → R6 |

Ordre si une seule personne fait tout : M1, M2, B2, B3, M3, B4a, M4a, B4b, M4b, B4c, M4c, B5, M5.

## 10. Définition de « terminé » pour une tâche

- [ ] `dotnet build` : 0 erreur. `dotnet test` : tous les tests sont verts.
- [ ] Chaque méthode de `Gestion` touchée a été relue message par message contre sa section de `SPEC.md`.
- [ ] Aucune règle, page ou opération hors `.vpp` (sauf `ECARTS.md`).
- [ ] La rubrique « Vérifier » de la roadmap est faite (les commandes, pas les clics Visual Studio).
- [ ] Commit, push, PR ouverte avec le modèle rempli. **Pas de fusion.**
- [ ] Compte rendu à l'utilisateur en 5 lignes : ce qui est fait, les écarts corrigés, ce que l'humain doit faire (relecture, fusion, annonce du rendez-vous sur Discord).
