using Bibliotheque.Controle;
using Bibliotheque.Entites;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Tests;

/// <summary>Paquetage « Gérer exemplaires et oeuvres » — Baptiste. Un test (au moins) par diagramme de séquence, à travers «control» Gestion.</summary>
public class GererOeuvresExemplairesTests : IDisposable
{
    private readonly BaseDeTest _b = new();
    private Gestion G => _b.Gestion;

    public void Dispose() => _b.Dispose();

    [Fact]
    public void AjouterOeuvre_cree_un_Livre_ou_un_Magazine_selon_le_type()
    {
        Assert.True(G.AjouterOeuvre("Germinal", "Émile Zola", "Livre"));
        Assert.True(G.AjouterOeuvre("Sciences Humaines", "Collectif", "Magazine"));
        Assert.False(G.AjouterOeuvre("Autre", "X", "BD"));               // type inconnu
        Assert.False(G.AjouterOeuvre("Germinal", "Zola", "Livre"));      // titre déjà utilisé

        using var db = _b.Db();
        Assert.IsType<Livre>(db.Oeuvres.Identification("Germinal"));
        Assert.IsType<Magazine>(db.Oeuvres.Identification("Sciences Humaines"));
    }

    [Fact]
    public void SupprimerOeuvre_refuse_si_un_exemplaire_est_emprunte_ou_si_l_oeuvre_est_reservee()
    {
        _b.Catalogue(exemplaires: 1);
        G.AjouterUsager("Bernard", "Hugo", "Metz");
        G.Emprunter("Martin", "Germinal");
        G.Reserver("Bernard", "Germinal");

        Assert.False(G.SupprimerOeuvre("Germinal"));                     // un exemplaire est emprunté
        G.Rendre("Germinal", _b.PremierExemplaire(), abime: false);
        Assert.False(G.SupprimerOeuvre("Germinal"));                     // l'oeuvre est encore réservée
        G.AnnulerReservation("Bernard", "Germinal");
        Assert.True(G.SupprimerOeuvre("Germinal"));                      // [aucun exemplaire emprunté et aucune réservation]

        using var db = _b.Db();
        Assert.Empty(db.Oeuvres);
        Assert.Empty(db.Exemplaires);
        Assert.Null(db.Emprunts.Single().ExemplaireId);                  // l'emprunt archivé est conservé
    }

    [Fact]
    public void AjouterExemplaire_et_modifierExemplaire()
    {
        _b.Catalogue(exemplaires: 1);
        var id = _b.PremierExemplaire();

        Assert.False(G.AjouterExemplaire("Inconnu", "bon état"));
        Assert.True(G.ModifierExemplaire("Germinal", id, "état moyen"));
        Assert.False(G.ModifierExemplaire("Germinal", id + 99, "état moyen"));

        using var db = _b.Db();
        Assert.Equal("état moyen", db.Exemplaires.Find(id)!.Etat);
    }

    [Fact]
    public void SupprimerExemplaire_seulement_s_il_est_en_rayon()
    {
        _b.Catalogue(exemplaires: 1);
        var id = _b.PremierExemplaire();
        G.Emprunter("Martin", "Germinal");

        Assert.False(G.SupprimerExemplaire("Germinal", id));             // [exemplaire en rayon]

        G.Rendre("Germinal", id, abime: false);
        Assert.True(G.SupprimerExemplaire("Germinal", id));

        using var db = _b.Db();
        Assert.Empty(db.Exemplaires);
    }
}
