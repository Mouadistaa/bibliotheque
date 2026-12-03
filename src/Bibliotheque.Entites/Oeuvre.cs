using System.ComponentModel.DataAnnotations.Schema;

namespace Bibliotheque.Entites;

/// <summary>États du diagramme « Oeuvre State Machine Diagram ».</summary>
public enum StatutOeuvre
{
    /// <summary>Disponible</summary>
    Disponible,

    /// <summary>Réservée</summary>
    Reservee,
}

/// <summary>«entity» Oeuvre {abstract} — spécialisée en <see cref="Livre"/> et <see cref="Magazine"/>.</summary>
public abstract class Oeuvre : ISupprimable
{
    /// <summary>-id : int</summary>
    public int Id { get; private set; }

    /// <summary>-titre : string</summary>
    public string Titre { get; private set; } = "";

    /// <summary>-auteur : string</summary>
    public string Auteur { get; private set; } = "";

    /// <summary>Association « possède » : Oeuvre 1 — 0..* Exemplaire.</summary>
    public List<Exemplaire> Exemplaires { get; } = [];

    /// <summary>Association « a » : Oeuvre 1 — 0..* Réservation.</summary>
    public List<Reservation> Reservations { get; } = [];

    /// <summary>
    /// /nbRésa : int — attribut dérivé : nombre de réservations en attente sur l'oeuvre.
    /// Calculé à chaque lecture, jamais stocké. Nécessite que <see cref="Reservations"/> soit chargé.
    /// </summary>
    public int NbResa => Reservations.Count(r => !r.EstSupprime);

    /// <summary>
    /// État courant de la machine à états : « Réservée » dès que nbRésa &gt; 0,
    /// sinon « Disponible ».
    /// </summary>
    public StatutOeuvre Statut =>
        NbResa > 0 ? StatutOeuvre.Reservee : StatutOeuvre.Disponible;

    [NotMapped]
    public bool EstSupprime { get; private set; }

    /// <summary>Constructeur réservé à EF Core.</summary>
    protected Oeuvre() { }

    /// <summary>+Oeuvre(titre : string, auteur : string)</summary>
    public Oeuvre(string titre, string auteur)
    {
        Titre = titre;
        Auteur = auteur;
    }

    /// <summary>+supprimerOeuvre() : void</summary>
    public void SupprimerOeuvre() => EstSupprime = true;
}
