using System.ComponentModel.DataAnnotations.Schema;

namespace Bibliotheque.Entites;

/// <summary>États du diagramme « Usager State Machine Diagram ».</summary>
public enum StatutUsager
{
    /// <summary>Sans emprunt</summary>
    SansEmprunt,

    /// <summary>Avec emprunt(s)</summary>
    AvecEmprunts,
}

/// <summary>«entity» Usager.</summary>
public class Usager : ISupprimable
{
    /// <summary>-id : int</summary>
    public int Id { get; private set; }

    /// <summary>-nom : string</summary>
    public string Nom { get; private set; } = "";

    /// <summary>-prenom : string</summary>
    public string Prenom { get; private set; } = "";

    /// <summary>-adresse : string</summary>
    public string Adresse { get; private set; } = "";

    /// <summary>Association « fait » : Usager 1 — 0..* Emprunt.</summary>
    public List<Emprunt> Emprunts { get; } = [];

    /// <summary>Association « fait » : Usager 1 — 0..* Réservation.</summary>
    public List<Reservation> Reservations { get; } = [];

    /// <summary>
    /// /nbEmprunts : int — attribut dérivé : nombre d'emprunts en cours (non archivés).
    /// Calculé à chaque lecture, jamais stocké. Nécessite que <see cref="Emprunts"/> soit chargé.
    /// </summary>
    public int NbEmprunts => Emprunts.Count(e => !e.Archive);

    /// <summary>
    /// État courant de la machine à états : « Avec emprunt(s) » dès que nbEmprunts &gt; 0,
    /// sinon « Sans emprunt ».
    /// </summary>
    public StatutUsager Statut =>
        NbEmprunts > 0 ? StatutUsager.AvecEmprunts : StatutUsager.SansEmprunt;

    [NotMapped]
    public bool EstSupprime { get; private set; }

    /// <summary>Constructeur réservé à EF Core.</summary>
    private Usager() { }

    /// <summary>+Usager(nom : string, prenom : string, adresse : string)</summary>
    public Usager(string nom, string prenom, string adresse)
    {
        Nom = nom;
        Prenom = prenom;
        Adresse = adresse;
    }

    /// <summary>+modifierUsager(nom : string, prenom : string, adresse : string) : void</summary>
    public void ModifierUsager(string nom, string prenom, string adresse)
    {
        Nom = nom;
        Prenom = prenom;
        Adresse = adresse;
    }

    /// <summary>+supprimerUsager() : void</summary>
    public void SupprimerUsager() => EstSupprime = true;
}
