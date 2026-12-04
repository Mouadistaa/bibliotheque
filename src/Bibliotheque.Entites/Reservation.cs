using System.ComponentModel.DataAnnotations.Schema;

namespace Bibliotheque.Entites;

/// <summary>«entity» Réservation (sans accent dans le code).</summary>
public class Reservation : ISupprimable
{
    /// <summary>-id : int</summary>
    public int Id { get; private set; }

    /// <summary>-date : Date</summary>
    public DateOnly Date { get; private set; }

    /// <summary>Association « fait » : Réservation 0..* - 1 Usager.</summary>
    public Usager Usager { get; private set; } = null!;
    public int UsagerId { get; private set; }

    /// <summary>Association « a » : Réservation 0..* - 1 Oeuvre.</summary>
    public Oeuvre Oeuvre { get; private set; } = null!;
    public int OeuvreId { get; private set; }

    [NotMapped]
    public bool EstSupprime { get; private set; }

    /// <summary>Constructeur réservé à EF Core.</summary>
    private Reservation() { }

    /// <summary>+Réservation(usager : Usager, oeuvre : Oeuvre, dateJour : Date)</summary>
    public Reservation(Usager usager, Oeuvre oeuvre, DateOnly dateJour)
    {
        Usager = usager;
        Oeuvre = oeuvre;
        Date = dateJour;
        usager.Reservations.Add(this);
        oeuvre.Reservations.Add(this);
    }

    /// <summary>+supprimerReservation() : void</summary>
    public void SupprimerReservation() => EstSupprime = true;
}
