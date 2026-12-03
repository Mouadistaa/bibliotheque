using Bibliotheque.Entites;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Controle;

/// <summary>Paquetage « Gérer exemplaires et oeuvres » (Back Office) — Baptiste.</summary>
public partial class Gestion
{
    /// <summary>Séquence « Ajouter oeuvre ».</summary>
    public bool AjouterOeuvre(string titre, string auteur, string type)
    {
        if (Vide(titre, auteur, type)) return false;
        using var db = _fabrique.CreateDbContext();
        if (db.Oeuvres.Identification(titre) is not null) return false;   // titre déjà utilisé

        Oeuvre? oeuvre = type switch
        {
            "Livre" => new Livre(titre, auteur),                          // 3 : [type = "Livre"] «create» Livre(titre, auteur)
            "Magazine" => new Magazine(titre, auteur),                    // 4 : [type = "Magazine"] «create» Magazine(titre, auteur)
            _ => null,
        };
        if (oeuvre is null) return false;
        db.Oeuvres.Add(oeuvre);
        db.SaveChanges();
        return true;
    }

    /// <summary>Séquence « Supprimer oeuvre ».</summary>
    public bool SupprimerOeuvre(string titre)
    {
        if (Vide(titre)) return false;
        using var db = _fabrique.CreateDbContext();
        var oeuvre = db.Oeuvres
            .Include(o => o.Exemplaires).ThenInclude(x => x.Emprunts)
            .Include(o => o.Reservations)
            .Identification(titre);                                       // 3 : identification(titre)
        if (oeuvre is null) return false;
        if (oeuvre.Exemplaires.Any(x => x.Statut == StatutExemplaire.Emprunte)
            || oeuvre.Statut != StatutOeuvre.Disponible) return false;    // 4 : garde [aucun exemplaire emprunté et aucune réservation]

        oeuvre.SupprimerOeuvre();                                         // 4 : supprimerOeuvre()
        db.SaveChanges();
        return true;
    }

    /// <summary>Séquence « Ajouter exemplaire ».</summary>
    public bool AjouterExemplaire(string titre, string etat)
    {
        if (Vide(titre, etat)) return false;
        using var db = _fabrique.CreateDbContext();
        var oeuvre = db.Oeuvres.Identification(titre);                    // 3 : identification(titre)
        if (oeuvre is null) return false;

        db.Exemplaires.Add(new Exemplaire(oeuvre, etat));                 // 4 : «create» Exemplaire(oeuvre, etat)
        db.SaveChanges();
        return true;
    }

    /// <summary>Séquence « modifier exemplaire ».</summary>
    public bool ModifierExemplaire(string titre, int id, string etat)
    {
        if (Vide(titre, etat)) return false;
        using var db = _fabrique.CreateDbContext();
        var oeuvre = db.Oeuvres.Identification(titre);                    // 3 : identification(titre)
        if (oeuvre is null) return false;
        var exemplaire = db.Exemplaires.Identification(oeuvre, id);       // 4 : identification(oeuvre, id)
        if (exemplaire is null) return false;

        exemplaire.ModifierExemplaire(etat);                              // 5 : modifierExemplaire(etat)
        db.SaveChanges();
        return true;
    }

    /// <summary>Séquence « Supprimer exemplaire ».</summary>
    public bool SupprimerExemplaire(string titre, int id)
    {
        if (Vide(titre)) return false;
        using var db = _fabrique.CreateDbContext();
        var oeuvre = db.Oeuvres.Identification(titre);                    // 3 : identification(titre)
        if (oeuvre is null) return false;
        var exemplaire = db.Exemplaires.Include(x => x.Emprunts)
            .Identification(oeuvre, id);                                  // 4 : identification(oeuvre, id)
        if (exemplaire is null) return false;
        if (exemplaire.Statut != StatutExemplaire.EnRayon) return false;  // garde [exemplaire en rayon]

        exemplaire.SupprimerExemplaire();                                 // 5 : supprimerExemplaire()
        db.SaveChanges();
        return true;
    }
}
