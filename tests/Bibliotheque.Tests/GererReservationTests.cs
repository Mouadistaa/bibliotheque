using Bibliotheque.Controle;
using Bibliotheque.Entites;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Tests;

/// <summary>Paquetage « Gérer réservation », Mouad. Un test (au moins) par diagramme de séquence, à travers «control» Gestion.</summary>
public class GererReservationTests : IDisposable
{
    private readonly BaseDeTest _b = new();
    private Gestion G => _b.Gestion;

    public void Dispose() => _b.Dispose();

    [Fact]
    public void Emprunter_cree_l_emprunt_et_l_exemplaire_passe_Emprunte()
    {
        _b.Catalogue(exemplaires: 1);

        Assert.True(G.Emprunter("Martin", "Germinal"));
        Assert.False(G.Emprunter("Martin", "Germinal"));                 // plus aucun exemplaire en rayon

        using var db = _b.Db();
        var emprunt = db.Emprunts.Single();
        Assert.Equal(new DateOnly(2026, 11, 2), emprunt.Date);
        Assert.Equal(new DateOnly(2026, 11, 2).AddDays(Emprunt.DureeEmprunt), emprunt.DateRetour);
        var exemplaire = db.Exemplaires.Include(x => x.Emprunts).Single();
        Assert.Equal(StatutExemplaire.Emprunte, exemplaire.Statut);
    }

    [Fact]
    public void Reserver_seulement_si_aucun_exemplaire_n_est_en_rayon()
    {
        _b.Catalogue(exemplaires: 1);
        G.AjouterUsager("Bernard", "Hugo", "Metz");

        Assert.False(G.Reserver("Bernard", "Germinal"));                 // [exemplaire = null] non respectée

        G.Emprunter("Martin", "Germinal");
        Assert.True(G.Reserver("Bernard", "Germinal"));
        Assert.False(G.Reserver("Bernard", "Germinal"));                 // déjà réservée
    }

    [Fact]
    public void AnnulerReservation_supprime_la_reservation()
    {
        _b.Catalogue(exemplaires: 1);
        G.AjouterUsager("Bernard", "Hugo", "Metz");
        G.Emprunter("Martin", "Germinal");
        G.Reserver("Bernard", "Germinal");

        Assert.True(G.AnnulerReservation("Bernard", "Germinal"));
        Assert.False(G.AnnulerReservation("Bernard", "Germinal"));

        using var db = _b.Db();
        Assert.Empty(db.Reservations);
    }

    [Fact]
    public void Emprunter_une_oeuvre_reservee_annule_la_reservation()
    {
        _b.Catalogue(exemplaires: 1);
        G.AjouterUsager("Bernard", "Hugo", "Metz");
        G.Emprunter("Martin", "Germinal");
        G.Reserver("Bernard", "Germinal");
        G.Rendre("Germinal", _b.PremierExemplaire(), abime: false);

        Assert.True(G.Emprunter("Bernard", "Germinal"));

        using var db = _b.Db();
        Assert.Empty(db.Reservations);                                   // extension + «include» Annuler résa
    }

    [Fact]
    public void Emprunter_sans_exemplaire_en_rayon_ne_touche_pas_a_la_reservation()
    {
        _b.Catalogue(exemplaires: 1);
        G.AjouterUsager("Bernard", "Hugo", "Metz");
        G.Emprunter("Martin", "Germinal");
        G.Reserver("Bernard", "Germinal");

        Assert.False(G.Emprunter("Bernard", "Germinal"));

        using var db = _b.Db();
        Assert.Single(db.Reservations);                                  // rien n'a été enregistré
    }

    [Fact]
    public void Rendre_a_l_heure_archive_l_emprunt()
    {
        _b.Catalogue(exemplaires: 1);
        G.Emprunter("Martin", "Germinal");
        var id = _b.PremierExemplaire();

        Assert.True(G.Rendre("Germinal", id, abime: false));
        Assert.False(G.Rendre("Germinal", id, abime: false));            // déjà rendu

        using var db = _b.Db();
        var emprunt = db.Emprunts.Single();
        Assert.True(emprunt.Archive);
        Assert.Equal(0, emprunt.NbJourRetard);
    }

    [Fact]
    public void Rendre_en_retard_enregistre_nbJourRetard()
    {
        _b.Catalogue(exemplaires: 1);
        G.Emprunter("Martin", "Germinal");
        HorlogeFixe.AllerAu(new DateOnly(2026, 11, 2).AddDays(Emprunt.DureeEmprunt + 4));

        Assert.True(G.Rendre("Germinal", _b.PremierExemplaire(), abime: false));

        using var db = _b.Db();
        var emprunt = db.Emprunts.Single();
        Assert.Equal(4, emprunt.NbJourRetard);
        Assert.True(emprunt.Archive);
    }

    [Fact]
    public void Rendre_abime_retire_l_exemplaire_et_archive_l_emprunt()
    {
        _b.Catalogue(exemplaires: 2);
        G.Emprunter("Martin", "Germinal");
        var id = _b.PremierExemplaire();

        Assert.True(G.Rendre("Germinal", id, abime: true));

        using var db = _b.Db();
        Assert.Null(db.Exemplaires.Find(id));                            // supprimerExemplaire()
        Assert.Single(db.Exemplaires);
        var emprunt = db.Emprunts.Single();
        Assert.True(emprunt.Archive);
        Assert.Null(emprunt.ExemplaireId);
    }

    [Fact]
    public void Rendre_abime_l_historique_garde_le_titre_de_l_oeuvre()
    {
        _b.Catalogue(exemplaires: 2);
        G.Emprunter("Martin", "Germinal");
        var id = _b.PremierExemplaire();

        Assert.True(G.Rendre("Germinal", id, abime: true));

        using var db = _b.Db();
        // page Exemplaires : l'exemplaire abîmé est retiré (« Retour [Abîmé] / supprimerExemplaire() »)
        var exemplaires = db.Exemplaires.Include(x => x.Oeuvre).ToList();
        Assert.DoesNotContain(exemplaires, x => x.Id == id);
        Assert.Equal("Germinal", Assert.Single(exemplaires).Oeuvre.Titre);
        // page Prêts, historique : l'emprunt archivé affiche toujours le titre de l'oeuvre
        var emprunt = db.Emprunts.Single(e => e.Archive);
        Assert.Null(emprunt.ExemplaireId);
        Assert.Equal("Germinal", db.TitresDesEmprunts()[emprunt.Id]);
    }
}
