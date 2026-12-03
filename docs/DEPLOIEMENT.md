# Déployer l'application

Le code ne dépend que de la chaîne de connexion
`ConnectionStrings:Bibliotheque`. Trois façons de lancer l'application :

| Option | Quand | Comment |
|---|---|---|
| A. PostgreSQL dans Docker | Développement : chacun sa base | `docker compose up -d` puis `dotnet run --project src/Bibliotheque.Web` → http://localhost:5080 |
| B. Tout dans Docker | Démo, poste sans SDK .NET | `docker compose --profile app up -d --build` → http://localhost:8080 |
| C. PostgreSQL sur Kapps'UL | Base partagée, démo au professeur | voir ci-dessous |

## Option C : Kapps'UL

1. Sur Kapps'UL (identifiants UL), déployer un serveur PostgreSQL et noter
   hôte, port, base, utilisateur, mot de passe.
2. Sur chaque poste, hors du dépôt :

        dotnet user-secrets set "ConnectionStrings:Bibliotheque" "Host=<hôte>;Port=<port>;Database=<base>;Username=<utilisateur>;Password=<mot de passe>" --project src/Bibliotheque.Web

3. Lancer normalement. Le schéma est créé au premier démarrage.

Le mot de passe ne va jamais dans le dépôt. Pour revenir à Docker :
`dotnet user-secrets remove "ConnectionStrings:Bibliotheque" --project src/Bibliotheque.Web`.

Avec Docker (option B), passer la même chaîne dans la variable
`ConnectionStrings__Bibliotheque`. Hors du campus, le VPN de l'UL peut être
nécessaire.

## Données de démonstration

En développement et dans Docker, une base vide reçoit 3 usagers, 3 oeuvres, 4
exemplaires, 1 emprunt et 1 réservation. Pour repartir de zéro : `docker compose down -v`.
