namespace Bibliotheque.Entites;

/// <summary>États du diagramme « Emprunt State Machine Diagram ».</summary>
public enum StatutEmprunt
{
    /// <summary>En cours</summary>
    EnCours,

    /// <summary>En retard ([Today() &gt; dateRetour])</summary>
    EnRetard,

    /// <summary>Archivé</summary>
    Archive,
}

/// <summary>«entity» Emprunt.</summary>
public class Emprunt
{
    /// <summary>-dureeEmprunt : int {static} — durée du prêt en jours.</summary>
    public static int DureeEmprunt { get; } = 21;

    /// <summary>-id : int</summary>
    public int Id { get; private set; }

    /// <summary>-date : Date — date de l'emprunt (dateJour).</summary>
    public DateOnly Date { get; private set; }

    /// <summary>-dateRetour : Date — date de retour prévue.</summary>
    public DateOnly DateRetour { get; private set; }

    /// <summary>-nbJourRetard : int</summary>
    public int NbJourRetard { get; private set; }

    /// <summary>-archive : boolean</summary>
    public bool Archive { get; private set; }

    /// <summary>Association « fait » : Emprunt 0..* — 1 Usager.</summary>
    public Usager Usager { get; private set; } = null!;
    public int UsagerId { get; private set; }

    /// <summary>
    /// Association « a » : Emprunt 0..* — 0..1 Exemplaire
    /// (un emprunt archivé peut survivre à son exemplaire retiré).
    /// </summary>
    public Exemplaire? Exemplaire { get; private set; }
    public int? ExemplaireId { get; private set; }

    /// <summary>État courant de la machine à états.</summary>
    public StatutEmprunt Statut =>
        Archive ? StatutEmprunt.Archive
        : Calendrier.Today() > DateRetour ? StatutEmprunt.EnRetard
        : StatutEmprunt.EnCours;

    /// <summary>Constructeur réservé à EF Core.</summary>
    private Emprunt() { }

    /// <summary>+Emprunt(usager : Usager, oeuvre : Oeuvre, exemplaire : Exemplaire, dateJour : Date)</summary>
    public Emprunt(Usager usager, Oeuvre oeuvre, Exemplaire exemplaire, DateOnly dateJour)
    {
        var memeOeuvre = exemplaire.Oeuvre is not null
            ? ReferenceEquals(exemplaire.Oeuvre, oeuvre) || (oeuvre.Id != 0 && exemplaire.Oeuvre.Id == oeuvre.Id)
            : exemplaire.OeuvreId == oeuvre.Id;
        if (!memeOeuvre)
            throw new ArgumentException("L'exemplaire n'appartient pas à cette oeuvre.", nameof(exemplaire));

        Usager = usager;
        Exemplaire = exemplaire;
        Date = dateJour;
        DateRetour = dateJour.AddDays(DureeEmprunt);
        usager.Emprunts.Add(this);
        exemplaire.Emprunts.Add(this);
    }

    /// <summary>
    /// +calculerNbJourRetard() : int — activité « Calculer NbJourRetard = Today() - DateRetour ».
    /// </summary>
    public int CalculerNbJourRetard() => Math.Max(0, Calendrier.Today().DayNumber - DateRetour.DayNumber);

    /// <summary>
    /// +enregistrerNbJourRetard(nbJourRetard : int) : void — activité « Enregistrer NbJourRetard dans l'emprunt ».
    /// </summary>
    public void EnregistrerNbJourRetard(int nbJourRetard) => NbJourRetard = nbJourRetard;

    /// <summary>+archiver() : void — activité « Archiver l'emprunt ».</summary>
    public void Archiver() => Archive = true;
}
