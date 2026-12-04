using Bibliotheque.Controle;

namespace Bibliotheque.Web;

/// <summary>Paquetage « Gérer usager », Baptiste.</summary>
public partial class IHM
{
    public void AjouterUsager(string nom, string prenom, string adresse) =>
        Afficher(_gestion.AjouterUsager(nom, prenom, adresse),
            $"Usager enregistré : {prenom} {nom}.",
            $"Enregistrement refusé : un usager porte déjà le nom {nom}.");

    public void ModifierUsager(string ancienNom, string nom, string prenom, string adresse) =>
        Afficher(_gestion.ModifierUsager(ancienNom, nom, prenom, adresse),
            $"Usager modifié : {prenom} {nom}.",
            $"Modification refusée : un autre usager porte déjà le nom {nom}.");

    public void SupprimerUsager(string nom) =>
        Afficher(_gestion.SupprimerUsager(nom),
            $"Usager supprimé : {nom}.",
            $"Suppression refusée : {nom} a un prêt en cours.");
}
