# Image de l'application Blazor (Bibliotheque.Web)
#   docker compose --profile app up -d --build      → http://localhost:8080
# La chaîne de connexion se donne par variable d'environnement :
#   ConnectionStrings__Bibliotheque="Host=...;Port=5432;Database=...;Username=...;Password=..."

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY global.json ./
COPY src/Bibliotheque.Entites/Bibliotheque.Entites.csproj src/Bibliotheque.Entites/
COPY src/Bibliotheque.Controle/Bibliotheque.Controle.csproj src/Bibliotheque.Controle/
COPY src/Bibliotheque.Web/Bibliotheque.Web.csproj src/Bibliotheque.Web/
RUN dotnet restore src/Bibliotheque.Web/Bibliotheque.Web.csproj
COPY src/ src/
RUN dotnet publish src/Bibliotheque.Web/Bibliotheque.Web.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Bibliotheque.Web.dll"]
