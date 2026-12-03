using Bibliotheque.Controle;
using Bibliotheque.Entites;

namespace Bibliotheque.Web;

/// <summary>Paquetage « Gérer réservation » — Mouad.</summary>
public partial class IHM
{
    public void Emprunter(string nom, string titre) =>
        Afficher(_gestion.Emprunter(nom, titre),
            $"Emprunt de « {titre} » par « {nom} » enregistré (retour prévu sous {Emprunt.DureeEmprunt} jours).",
            "Emprunt impossible : usager ou oeuvre introuvable, ou aucun exemplaire en rayon (vous pouvez réserver).");

    public void Reserver(string nom, string titre) =>
        Afficher(_gestion.Reserver(nom, titre),
            $"Réservation de « {titre} » pour « {nom} » enregistrée.",
            "Réservation impossible : introuvable, déjà réservée, ou un exemplaire est en rayon (empruntez-le).");

    public void AnnulerReservation(string nom, string titre) =>
        Afficher(_gestion.AnnulerReservation(nom, titre),
            $"Réservation de « {titre} » pour « {nom} » annulée.",
            "Annulation impossible : réservation introuvable.");

    public void Rendre(string titre, int id, bool abime) =>
        Afficher(_gestion.Rendre(titre, id, abime),
            abime ? $"Exemplaire n°{id} rendu abîmé : emprunt archivé, exemplaire retiré."
                  : $"Exemplaire n°{id} de « {titre} » rendu : emprunt archivé.",
            "Retour impossible : exemplaire introuvable ou non emprunté.");
}
