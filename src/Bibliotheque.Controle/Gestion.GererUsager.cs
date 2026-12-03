using Bibliotheque.Entites;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Controle;

/// <summary>Paquetage « Gérer usager » (Front Office) — Baptiste.</summary>
public partial class Gestion
{
    /// <summary>Séquence « Ajouter usager ».</summary>
    public bool AjouterUsager(string nom, string prenom, string adresse)
    {
        if (Vide(nom, prenom, adresse)) return false;
        using var db = _fabrique.CreateDbContext();
        if (db.Usagers.Identification(nom) is not null) return false;     // nom déjà utilisé

        db.Usagers.Add(new Usager(nom, prenom, adresse));                 // 3 : «create» Usager(nom, prenom, adresse)
        db.SaveChanges();
        return true;
    }

    /// <summary>Séquence « Modifier usager ».</summary>
    public bool ModifierUsager(string ancienNom, string nom, string prenom, string adresse)
    {
        if (Vide(ancienNom, nom, prenom, adresse)) return false;
        using var db = _fabrique.CreateDbContext();
        var usager = db.Usagers.Identification(ancienNom);                // 3 : identification(nom)
        if (usager is null) return false;
        if (nom != ancienNom && db.Usagers.Identification(nom) is not null) return false;   // nouveau nom déjà utilisé

        usager.ModifierUsager(nom, prenom, adresse);                      // 4 : modifierUsager(nom, prenom, adresse)
        db.SaveChanges();
        return true;
    }

    /// <summary>Séquence « Supprimer usager ».</summary>
    public bool SupprimerUsager(string nom)
    {
        if (Vide(nom)) return false;
        using var db = _fabrique.CreateDbContext();
        var usager = db.Usagers.Include(u => u.Emprunts).Identification(nom);   // 3 : identification(nom)
        if (usager is null) return false;
        if (usager.Statut != StatutUsager.SansEmprunt) return false;      // garde [aucun emprunt en cours]

        usager.SupprimerUsager();                                         // 4 : supprimerUsager()
        db.SaveChanges();
        return true;
    }
}
