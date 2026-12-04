using Bibliotheque.Controle;

namespace Bibliotheque.Web;

/// <summary>Paquetage « Gérer exemplaires et oeuvres », Baptiste.</summary>
public partial class IHM
{
    public void AjouterOeuvre(string titre, string auteur, string type) =>
        Afficher(_gestion.AjouterOeuvre(titre, auteur, type),
            $"{type} enregistré : {titre}.",
            $"Enregistrement refusé : le titre « {titre} » existe déjà.");

    public void SupprimerOeuvre(string titre) =>
        Afficher(_gestion.SupprimerOeuvre(titre),
            $"Œuvre supprimée avec ses exemplaires : {titre}.",
            "Suppression refusée : un exemplaire est emprunté ou l'œuvre est réservée.");

    public void AjouterExemplaire(string titre, string etat) =>
        Afficher(_gestion.AjouterExemplaire(titre, etat),
            $"Exemplaire enregistré : {titre}, {etat}.",
            $"Enregistrement refusé : l'œuvre « {titre} » n'existe plus.");

    public void ModifierExemplaire(string titre, int id, string etat) =>
        Afficher(_gestion.ModifierExemplaire(titre, id, etat),
            $"Exemplaire n°{id} : état modifié ({etat}).",
            $"Modification refusée : l'exemplaire n°{id} n'existe plus.");

    public void SupprimerExemplaire(string titre, int id) =>
        Afficher(_gestion.SupprimerExemplaire(titre, id),
            $"Exemplaire n°{id} supprimé.",
            $"Suppression refusée : l'exemplaire n°{id} est emprunté.");
}
