---
description: Réalise une tâche de la roadmap (B0…B5, M0…M5), de la branche à la PR
argument-hint: <code de tâche, ex. B4a>
---

Réalise la tâche **$ARGUMENTS** du projet Bibliothèque, en respectant `CLAUDE.md` à la lettre.

1. **Préparer.**
   - `git fetch --all --prune`.
   - Régénère `docs/conception/SPEC.md` (CLAUDE.md §2) et signale tout changement du `.vpp`.
   - Trouve la tâche dans l'index (CLAUDE.md §9) et lis **toutes ses pages** dans la roadmap PDF : Objectif, Pourquoi, Démarrer quand, Étapes, Vérifier, Livrer.
2. **Vérifier la condition de départ** sur `origin/main` (le rendez-vous attendu est-il fusionné ?). Sinon, arrête-toi et dis précisément ce qui manque et qui doit le livrer.
3. **Lire la conception concernée.**
   - Dans `SPEC.md`, ouvre les sections que la tâche traduit : classes, séquences, activités, états.
   - Dans `docs/conception/ECARTS.md`, repère les points qui touchent la tâche. Un point « À TRANCHER » sur cette tâche : arrête-toi et pose la question.
4. **Créer la branche** indiquée par la roadmap, depuis `origin/main` à jour (ou depuis la branche de base pour une branche empilée).
5. **Implémenter.**
   - Recopie le code de la roadmap fichier par fichier, en réparant les coupures de ligne du PDF.
   - Pour chaque méthode de `Gestion` et d'`IHM`, et pour chaque entité, compare ligne à ligne avec `SPEC.md` : noms, paramètres et leur ordre, numéros de messages en commentaire, gardes en `if`, «create».
   - Corrige seulement les écarts de conformité (`SPEC.md` gagne) et les erreurs de compilation (correction minimale). Note chaque correction.
   - Ne crée aucune opération, règle ou page absente du `.vpp`.
6. **Vérifier.**
   - `dotnet build Bibliotheque.slnx`.
   - `dotnet test Bibliotheque.slnx`.
   - La rubrique « Vérifier » de la roadmap, traduite en commandes : Docker, psql, lancement de l'application et `curl` des pages.
   - Corrige tant que ce n'est pas vert.
7. **Livrer.**
   - Commit avec le message de la roadmap, puis push.
   - `gh pr create` avec le titre de la roadmap, le modèle de PR rempli (cases cochées seulement si c'est vrai) et l'autre membre du binôme en relecteur.
   - **Ne fusionne pas.**
8. **Rendre compte** en quelques lignes :
   - la PR ouverte (lien) ;
   - les corrections faites par rapport au code de la roadmap, et pourquoi ;
   - les écarts de conformité trouvés ;
   - ce que l'humain doit faire maintenant (relire, fusionner, annoncer le rendez-vous sur Discord, tâche suivante).
