using Bibliotheque.Entites;

namespace Bibliotheque.Tests;

/// <summary>Opérations des classes «entity», sans base de données.</summary>
public class EntitesTests : IDisposable
{
    private static (Usager, Livre, Exemplaire) Objets()
    {
        var usager = new Usager("Martin", "Alice", "Nancy");
        var livre = new Livre("Germinal", "Émile Zola");
        var exemplaire = new Exemplaire(livre, "bon état");
        return (usager, livre, exemplaire);
    }

    [Fact]
    public void Emprunt_fixe_la_date_de_retour_a_dureeEmprunt_jours()
    {
        var (usager, livre, exemplaire) = Objets();
        var emprunt = new Emprunt(usager, livre, exemplaire, new DateOnly(2026, 11, 2));

        Assert.Equal(new DateOnly(2026, 11, 2).AddDays(Emprunt.DureeEmprunt), emprunt.DateRetour);
        Assert.Contains(emprunt, usager.Emprunts);
        Assert.Equal(StatutExemplaire.Emprunte, exemplaire.Statut);
    }

    [Fact]
    public void Emprunt_refuse_un_exemplaire_d_une_autre_oeuvre()
    {
        var (usager, _, exemplaire) = Objets();
        var autre = new Magazine("Le Monde diplomatique", "Collectif");

        Assert.Throws<ArgumentException>(() => new Emprunt(usager, autre, exemplaire, new DateOnly(2026, 11, 2)));
    }

    [Fact]
    public void CalculerNbJourRetard_vaut_Today_moins_dateRetour()
    {
        var (usager, livre, exemplaire) = Objets();
        var emprunt = new Emprunt(usager, livre, exemplaire, new DateOnly(2026, 11, 2));

        HorlogeFixe.AllerAu(emprunt.DateRetour);
        Assert.Equal(0, emprunt.CalculerNbJourRetard());
        Assert.Equal(StatutEmprunt.EnCours, emprunt.Statut);

        HorlogeFixe.AllerAu(emprunt.DateRetour.AddDays(5));
        Assert.Equal(5, emprunt.CalculerNbJourRetard());
        Assert.Equal(StatutEmprunt.EnRetard, emprunt.Statut);
    }

    [Fact]
    public void Archiver_fait_passer_l_emprunt_a_Archive_et_l_exemplaire_En_rayon()
    {
        var (usager, livre, exemplaire) = Objets();
        var emprunt = new Emprunt(usager, livre, exemplaire, new DateOnly(2026, 11, 2));

        emprunt.Archiver();

        Assert.Equal(StatutEmprunt.Archive, emprunt.Statut);
        Assert.Equal(StatutExemplaire.EnRayon, exemplaire.Statut);
    }

    [Fact]
    public void Les_operations_supprimer_marquent_l_entite()
    {
        var (usager, livre, exemplaire) = Objets();
        var reservation = new Reservation(usager, livre, new DateOnly(2026, 11, 2));

        usager.SupprimerUsager();
        livre.SupprimerOeuvre();
        exemplaire.SupprimerExemplaire();
        reservation.SupprimerReservation();

        Assert.True(usager.EstSupprime && livre.EstSupprime && exemplaire.EstSupprime && reservation.EstSupprime);
    }

    [Fact]
    public void Usager_et_Oeuvre_suivent_leurs_machines_a_etats()
    {
        var (usager, livre, exemplaire) = Objets();
        Assert.Equal(StatutUsager.SansEmprunt, usager.Statut);
        Assert.Equal(StatutOeuvre.Disponible, livre.Statut);

        // Usager : Sans emprunt → Avec emprunt(s) (Emprunt / nbEmprunts++)
        var emprunt = new Emprunt(usager, livre, exemplaire, new DateOnly(2026, 11, 2));
        Assert.Equal(1, usager.NbEmprunts);
        Assert.Equal(StatutUsager.AvecEmprunts, usager.Statut);

        // Usager : Avec emprunt(s) → Sans emprunt (Retour [nbEmprunts = 1] / nbEmprunts--)
        emprunt.Archiver();
        Assert.Equal(0, usager.NbEmprunts);
        Assert.Equal(StatutUsager.SansEmprunt, usager.Statut);

        // Oeuvre : Disponible → Réservée (Réservation / nbRésa++)
        var reservation = new Reservation(usager, livre, new DateOnly(2026, 11, 2));
        Assert.Equal(1, livre.NbResa);
        Assert.Equal(StatutOeuvre.Reservee, livre.Statut);

        // Oeuvre : Réservée → Disponible (Annulation / nbRésa--) [nbRésa = 1]
        reservation.SupprimerReservation();
        Assert.Equal(0, livre.NbResa);
        Assert.Equal(StatutOeuvre.Disponible, livre.Statut);
    }

    public void Dispose() => HorlogeFixe.Reinitialiser();
}
