using Bibliotheque.Controle;
using Bibliotheque.Entites;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Tests;

/// <summary>Paquetage « Gérer usager » — Baptiste. Un test (au moins) par diagramme de séquence, à travers «control» Gestion.</summary>
public class GererUsagerTests : IDisposable
{
    private readonly BaseDeTest _b = new();
    private Gestion G => _b.Gestion;

    public void Dispose() => _b.Dispose();

    [Fact]
    public void AjouterUsager_cree_l_usager_et_refuse_un_nom_deja_utilise()
    {
        Assert.True(G.AjouterUsager("Martin", "Alice", "Nancy"));
        Assert.False(G.AjouterUsager("Martin", "Paul", "Metz"));
        Assert.False(G.AjouterUsager("", "Paul", "Metz"));

        using var db = _b.Db();
        Assert.Equal("Alice", db.Usagers.Identification("Martin")!.Prenom);
    }

    [Fact]
    public void ModifierUsager_identifie_par_l_ancien_nom()
    {
        G.AjouterUsager("Martin", "Alice", "Nancy");

        Assert.True(G.ModifierUsager("Martin", "Martin-Durand", "Alice", "Metz"));
        Assert.False(G.ModifierUsager("Inconnu", "X", "Y", "Z"));

        using var db = _b.Db();
        Assert.Null(db.Usagers.Identification("Martin"));
        Assert.Equal("Metz", db.Usagers.Identification("Martin-Durand")!.Adresse);
    }

    [Fact]
    public void SupprimerUsager_refuse_tant_qu_un_emprunt_est_en_cours()
    {
        _b.Catalogue();
        G.Emprunter("Martin", "Germinal");

        Assert.False(G.SupprimerUsager("Martin"));                       // [aucun emprunt en cours]

        G.Rendre("Germinal", _b.PremierExemplaire(), abime: false);
        Assert.True(G.SupprimerUsager("Martin"));

        using var db = _b.Db();
        Assert.Empty(db.Usagers);
        Assert.Empty(db.Emprunts);                                       // ses emprunts archivés partent avec lui
    }
}
