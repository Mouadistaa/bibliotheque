# Déployer l'application

Le code ne dépend que de la chaîne de connexion
`ConnectionStrings:Bibliotheque`. Deux façons de lancer l'application :

| Option | Quand | Comment |
|---|---|---|
| A. PostgreSQL dans Docker | Développement : chacun sa base | `docker compose up -d` puis `dotnet run --project src/Bibliotheque.Web` → http://localhost:5080 |
| B. Tout dans Docker | Démo, poste sans SDK .NET | `docker compose --profile app up -d --build` → http://localhost:8080 |

## Données de démonstration

En développement et dans Docker, une base vide reçoit 3 usagers, 3 oeuvres, 4
exemplaires, 1 emprunt et 1 réservation. Pour repartir de zéro : `docker compose down -v`.
