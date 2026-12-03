using Bibliotheque.Controle;

namespace Bibliotheque.Web;

/// <summary>Paquetage « Gérer exemplaires et oeuvres » — Baptiste.</summary>
public partial class IHM
{
    public void AjouterOeuvre(string titre, string auteur, string type) =>
        Afficher(_gestion.AjouterOeuvre(titre, auteur, type),
            $"{type} « {titre} » ajouté.",
            "Ajout impossible : champ vide, type inconnu ou titre déjà utilisé.");

    public void SupprimerOeuvre(string titre) =>
        Afficher(_gestion.SupprimerOeuvre(titre),
            $"Oeuvre « {titre} » supprimée avec ses exemplaires.",
            "Suppression impossible : oeuvre introuvable, exemplaire emprunté ou réservation en attente.");

    public void AjouterExemplaire(string titre, string etat) =>
        Afficher(_gestion.AjouterExemplaire(titre, etat),
            $"Exemplaire de « {titre} » ajouté.",
            "Ajout impossible : oeuvre introuvable ou état vide.");

    public void ModifierExemplaire(string titre, int id, string etat) =>
        Afficher(_gestion.ModifierExemplaire(titre, id, etat),
            $"Exemplaire n°{id} de « {titre} » modifié.",
            "Modification impossible : oeuvre ou exemplaire introuvable.");

    public void SupprimerExemplaire(string titre, int id) =>
        Afficher(_gestion.SupprimerExemplaire(titre, id),
            $"Exemplaire n°{id} de « {titre} » supprimé.",
            "Suppression impossible : exemplaire introuvable ou emprunté.");
}
