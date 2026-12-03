using Bibliotheque.Controle;
using Bibliotheque.Entites;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Tests;

/// <summary>Base SQLite en mémoire + Gestion, recréées pour chaque test.</summary>
public sealed class BaseDeTest : IDisposable
{
    private readonly SqliteConnection _connexion = new("DataSource=:memory:");

    public IDbContextFactory<BibliothequeContext> Fabrique { get; }
    public Gestion Gestion { get; }

    public BaseDeTest()
    {
        _connexion.Open();
        var options = new DbContextOptionsBuilder<BibliothequeContext>().UseSqlite(_connexion).Options;
        Fabrique = new FabriqueDeTest(options);
        using (var db = Fabrique.CreateDbContext())
            db.Database.EnsureCreated();
        Gestion = new Gestion(Fabrique);
        HorlogeFixe.AllerAu(new DateOnly(2026, 11, 2));
    }

    public BibliothequeContext Db() => Fabrique.CreateDbContext();

    /// <summary>Un usager « Martin », une oeuvre « Germinal » avec <paramref name="exemplaires"/> exemplaires.</summary>
    public void Catalogue(int exemplaires = 1)
    {
        Assert.True(Gestion.AjouterUsager("Martin", "Alice", "Nancy"));
        Assert.True(Gestion.AjouterOeuvre("Germinal", "Émile Zola", "Livre"));
        for (var i = 0; i < exemplaires; i++)
            Assert.True(Gestion.AjouterExemplaire("Germinal", "bon état"));
    }

    public int PremierExemplaire()
    {
        using var db = Db();
        return db.Exemplaires.OrderBy(x => x.Id).First().Id;
    }

    public void Dispose()
    {
        _connexion.Dispose();
        HorlogeFixe.Reinitialiser();
    }

    private sealed class FabriqueDeTest(DbContextOptions<BibliothequeContext> options) : IDbContextFactory<BibliothequeContext>
    {
        public BibliothequeContext CreateDbContext() => new(options);
    }
}
