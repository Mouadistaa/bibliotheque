using System.ComponentModel.DataAnnotations.Schema;

namespace Bibliotheque.Entites;

/// <summary>États du diagramme « Exemplaire State Machine Diagram ».</summary>
public enum StatutExemplaire
{
    /// <summary>En rayon</summary>
    EnRayon,

    /// <summary>Emprunté</summary>
    Emprunte,
}

/// <summary>«entity» Exemplaire.</summary>
public class Exemplaire : ISupprimable
{
    /// <summary>-id : int</summary>
    public int Id { get; private set; }

    /// <summary>-etat : string (ex. « bon état », « mauvais état »)</summary>
    public string Etat { get; private set; } = "";

    /// <summary>Association « possède » : Exemplaire 0..* — 1 Oeuvre.</summary>
    public Oeuvre Oeuvre { get; private set; } = null!;
    public int OeuvreId { get; private set; }

    /// <summary>Association « a » : Exemplaire 0..1 — 0..* Emprunt.</summary>
    public List<Emprunt> Emprunts { get; } = [];

    [NotMapped]
    public bool EstSupprime { get; private set; }

    /// <summary>
    /// État courant de la machine à états : « Emprunté » tant qu'un emprunt non archivé existe,
    /// sinon « En rayon ». Nécessite que <see cref="Emprunts"/> soit chargé.
    /// </summary>
    public StatutExemplaire Statut =>
        Emprunts.Any(e => !e.Archive) ? StatutExemplaire.Emprunte : StatutExemplaire.EnRayon;

    /// <summary>Constructeur réservé à EF Core.</summary>
    private Exemplaire() { }

    /// <summary>+Exemplaire(oeuvre : Oeuvre, etat : string)</summary>
    public Exemplaire(Oeuvre oeuvre, string etat)
    {
        Oeuvre = oeuvre;
        Etat = etat;
        oeuvre.Exemplaires.Add(this);
    }

    /// <summary>+modifierExemplaire(etat : string) : void</summary>
    public void ModifierExemplaire(string etat) => Etat = etat;

    /// <summary>+supprimerExemplaire() : void</summary>
    public void SupprimerExemplaire() => EstSupprime = true;
}
