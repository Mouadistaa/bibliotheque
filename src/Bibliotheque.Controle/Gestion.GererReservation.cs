using Bibliotheque.Entites;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Controle;

/// <summary>Paquetage « Gérer réservation » (Front Office) — Mouad.</summary>
public partial class Gestion
{
    /// <summary>
    /// Séquences « Emprunter exemplaire » et son extension
    /// « Emprunter un exemplaire d'une oeuvre réservée » (qui inclut « Annuler résa »).
    /// Numéros : ceux de « Emprunter exemplaire », puis entre parenthèses
    /// ceux de l'extension.
    /// </summary>
    public bool Emprunter(string nom, string titre)
    {
        if (Vide(nom, titre)) return false;
        using var db = _fabrique.CreateDbContext();
        var usager = db.Usagers.Identification(nom);                      // 3 (3) : identification(nom)
        if (usager is null) return false;
        var oeuvre = db.Oeuvres.Identification(titre);                    // 4 (4) : identification(titre)
        if (oeuvre is null) return false;

        var reservation = db.Reservations.Identification(usager, oeuvre); // — (5) : identification(usager, oeuvre)
        reservation?.SupprimerReservation();                              // — (6) : [réservation existante] supprimerReservation()

        var exemplaire = db.Exemplaires.Identification(oeuvre);           // 5 (7) : identification(oeuvre)
        if (exemplaire is null) return false;

        db.Emprunts.Add(new Emprunt(usager, oeuvre, exemplaire, Calendrier.Today()));   // 6 (8) : «create» Emprunt(usager, oeuvre, exemplaire, dateJour)
        db.SaveChanges();
        return true;
    }

    /// <summary>Séquence « Réserver Oeuvre ».</summary>
    public bool Reserver(string nom, string titre)
    {
        if (Vide(nom, titre)) return false;
        using var db = _fabrique.CreateDbContext();
        var usager = db.Usagers.Identification(nom);                      // 3 : identification(nom)
        if (usager is null) return false;
        var oeuvre = db.Oeuvres.Identification(titre);                    // 4 : identification(titre)
        if (oeuvre is null) return false;
        var exemplaire = db.Exemplaires.Identification(oeuvre);           // 5 : identification(oeuvre)
        if (exemplaire is not null) return false;                         // garde [exemplaire = null] : sinon on emprunte
        if (db.Reservations.Identification(usager, oeuvre) is not null) return false;   // déjà réservée par cet usager

        db.Reservations.Add(new Reservation(usager, oeuvre, Calendrier.Today()));       // 6 : «create» Réservation(usager, oeuvre, dateJour)
        db.SaveChanges();
        return true;
    }

    /// <summary>Séquence « Annuler résa ».</summary>
    public bool AnnulerReservation(string nom, string titre)
    {
        if (Vide(nom, titre)) return false;
        using var db = _fabrique.CreateDbContext();
        var usager = db.Usagers.Identification(nom);                      // 3 : identification(nom)
        if (usager is null) return false;
        var oeuvre = db.Oeuvres.Identification(titre);                    // 4 : identification(titre)
        if (oeuvre is null) return false;
        var reservation = db.Reservations.Identification(usager, oeuvre); // 5 : identification(usager, oeuvre)
        if (reservation is null) return false;

        reservation.SupprimerReservation();                               // 6 : supprimerReservation()
        db.SaveChanges();
        return true;
    }

    /// <summary>
    /// Séquence « Rendre exemplaire » et ses extensions
    /// « Rendre un exemplaire en retard » et « rendre un exemplaire abimé ».
    /// </summary>
    public bool Rendre(string titre, int id, bool abime)
    {
        if (Vide(titre)) return false;
        using var db = _fabrique.CreateDbContext();
        var oeuvre = db.Oeuvres.Identification(titre);                    // 3 : identification(titre)
        if (oeuvre is null) return false;
        var exemplaire = db.Exemplaires.Identification(oeuvre, id);       // 4 : identification(oeuvre, id)
        if (exemplaire is null) return false;
        var emprunt = db.Emprunts.Identification(exemplaire);             // 5 : identification(exemplaire)
        if (emprunt is null) return false;                                // exemplaire déjà en rayon

        if (Calendrier.Today() > emprunt.DateRetour)                      // [Today() > dateRetour]
        {
            var nbJourRetard = emprunt.CalculerNbJourRetard();            // 6 : calculerNbJourRetard()
            emprunt.EnregistrerNbJourRetard(nbJourRetard);                // 7 : enregistrerNbJourRetard(nbJourRetard)
        }

        if (abime)                                                        // [abime]
        {
            exemplaire.ModifierExemplaire(EtatMauvais);                   // 8 : modifierExemplaire("mauvais état")
            exemplaire.SupprimerExemplaire();                             // 9 : supprimerExemplaire()
        }

        emprunt.Archiver();                                               // 10 : archiver()
        db.SaveChanges();
        return true;
    }
}
