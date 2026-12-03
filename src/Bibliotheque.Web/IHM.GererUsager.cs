using Bibliotheque.Controle;

namespace Bibliotheque.Web;

/// <summary>Paquetage « Gérer usager » — Baptiste.</summary>
public partial class IHM
{
    public void AjouterUsager(string nom, string prenom, string adresse) =>
        Afficher(_gestion.AjouterUsager(nom, prenom, adresse),
            $"Usager « {nom} » ajouté.",
            "Ajout impossible : champ vide ou nom déjà utilisé.");

    public void ModifierUsager(string ancienNom, string nom, string prenom, string adresse) =>
        Afficher(_gestion.ModifierUsager(ancienNom, nom, prenom, adresse),
            $"Usager « {ancienNom} » modifié.",
            "Modification impossible : usager introuvable, champ vide ou nouveau nom déjà utilisé.");

    public void SupprimerUsager(string nom) =>
        Afficher(_gestion.SupprimerUsager(nom),
            $"Usager « {nom} » supprimé.",
            "Suppression impossible : usager introuvable ou emprunt en cours.");
}
