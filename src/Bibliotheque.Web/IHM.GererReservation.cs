using Bibliotheque.Controle;
using Bibliotheque.Entites;

namespace Bibliotheque.Web;

/// <summary>Paquetage « Gérer réservation », Mouad.</summary>
public partial class IHM
{
    public void Emprunter(string nom, string titre) =>
        Afficher(_gestion.Emprunter(nom, titre),
            $"Prêt enregistré : retour prévu le {Calendrier.Today().AddDays(Emprunt.DureeEmprunt):dd/MM/yyyy}.",
            "Prêt refusé : aucun exemplaire disponible.");

    public void Reserver(string nom, string titre) =>
        Afficher(_gestion.Reserver(nom, titre),
            $"Réservation enregistrée : « {titre} » pour {nom}.",
            "Réservation refusée : un exemplaire est disponible, ou cet usager a déjà réservé l'œuvre.");

    public void AnnulerReservation(string nom, string titre) =>
        Afficher(_gestion.AnnulerReservation(nom, titre),
            $"Réservation annulée : « {titre} » pour {nom}.",
            "Annulation refusée : cette réservation n'existe plus.");

    public void Rendre(string titre, int id, bool abime) =>
        Afficher(_gestion.Rendre(titre, id, abime),
            abime ? $"Retour enregistré : exemplaire n°{id} abîmé, retiré du fonds."
                  : $"Retour enregistré : exemplaire n°{id} de « {titre} ».",
            $"Retour refusé : l'exemplaire n°{id} n'est pas en prêt.");
}
