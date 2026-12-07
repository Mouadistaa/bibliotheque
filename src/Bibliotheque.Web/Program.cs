using Bibliotheque.Controle;
using Bibliotheque.Web;
using Bibliotheque.Web.Components;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Persistance : PostgreSQL via EF Core. Un contexte par opération de Gestion (fabrique).
builder.Services.AddDbContextFactory<BibliothequeContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Bibliotheque")));

// BCE : «control» Gestion, «boundary» IHM (une instance par onglet/circuit Blazor)
builder.Services.AddScoped<Gestion>();
builder.Services.AddScoped<IHM>();
builder.Services.AddScoped<Catalogue>();

var app = builder.Build();

// Création du schéma au démarrage, si la base est vide.
// --reset-demo : supprime la base, la recrée et recharge les données de démo.
var reinitialiserDemo = args.Contains("--reset-demo");
using (var scope = app.Services.CreateScope())
{
    var fabrique = scope.ServiceProvider.GetRequiredService<IDbContextFactory<BibliothequeContext>>();
    using var db = fabrique.CreateDbContext();
    if (reinitialiserDemo) db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
    if (reinitialiserDemo || app.Configuration.GetValue<bool>("Bibliotheque:DonneesDeDemo"))
        DonneesDeDemo.Charger(scope.ServiceProvider.GetRequiredService<Gestion>(), db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
