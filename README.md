# Bibliothèque

Application de gestion d'une bibliothèque : prêt de livres et de magazines,
retours (en retard, abîmés), réservations, gestion des usagers, des oeuvres
et des exemplaires.

Projet de M2 MIAGE SID (IDMC, Université de Lorraine) : Mouad SAHRAOUI DOUKKALI et Baptiste Fumeron-Lecomte.
Le code suit à la lettre la conception UML faite dans Visual Paradigm :
[docs/conception/Bibliotheque.vpp](docs/conception/Bibliotheque.vpp).

| Domaine | Choix |
|---|---|
| Langage | C# 14 / .NET 10 |
| IHM | ASP.NET Core + Blazor (rendu interactif côté serveur) |
| Persistance | Entity Framework Core 10 + PostgreSQL 17 |
| Tests | xUnit + SQLite en mémoire |
| CI | GitHub Actions |
| Déploiement | Docker Compose ; base possible sur Kapps'UL |

## Architecture : Boundary / Control / Entity

Les diagrammes de séquence ont trois sortes de lignes de vie. Chacune
correspond à un projet :

| Stéréotype | Projet | Contenu |
|---|---|---|
| «boundary» :IHM | `src/Bibliotheque.Web` | `IHM` + pages Blazor |
| «control» :Gestion | `src/Bibliotheque.Controle` | `Gestion` + `BibliothequeContext` (EF Core) |
| «entity» | `src/Bibliotheque.Entites` | les 7 classes du diagramme de classes |

Le lien entre chaque élément UML et le code est dans [docs/TRACABILITE.md](docs/TRACABILITE.md).
Les images des diagrammes sont dans [docs/conception/images](docs/conception/images).

## Démarrer

Prérequis : SDK .NET 10, Docker Desktop, Visual Studio 2026 ou JetBrains
Rider 2025.3+ (ou VS Code + C# Dev Kit).

    git clone https://github.com/Mouadistaa/bibliotheque.git
    cd bibliotheque
    docker compose up -d                            # PostgreSQL sur localhost:5432
    dotnet run --project src/Bibliotheque.Web       # http://localhost:5080

Tests (sans Docker, SQLite en mémoire) :

    dotnet test

Application complète dans Docker et base hébergée sur Kapps'UL : voir
[docs/DEPLOIEMENT.md](docs/DEPLOIEMENT.md).

## Travailler à deux

- `main` est protégée : une branche par tâche, une pull request relue par
  l'autre, CI verte avant fusion.
- Messages de commit : `feat`, `fix`, `test`, `docs`, `conception`, `chore`.
- La conception d'abord : si un comportement doit changer, on modifie le
  `.vpp` dans la même pull request.
