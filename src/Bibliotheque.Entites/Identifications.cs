namespace Bibliotheque.Entites;

/// <summary>
/// Les opérations de classe <c>identification(...)</c> {static} du diagramme de classes.
/// Dans les diagrammes de séquence, « :Gestion » envoie <c>identification(...)</c> à la ligne de vie
/// de la classe ; en C#, on l'envoie à l'ensemble des objets de cette classe :
/// <c>db.Usagers.Identification(nom)</c>. Ce sont de simples requêtes LINQ, sans dépendance à EF Core.
/// </summary>
public static class Identifications
{
    /// <summary>Usager : +identification(nom : string) : Usager {static}</summary>
    public static Usager? Identification(this IQueryable<Usager> usagers, string nom) =>
        usagers.FirstOrDefault(u => u.Nom == nom);

    /// <summary>Oeuvre : +identification(titre : string) : Oeuvre {static}</summary>
    public static Oeuvre? Identification(this IQueryable<Oeuvre> oeuvres, string titre) =>
        oeuvres.FirstOrDefault(o => o.Titre == titre);

    /// <summary>
    /// Exemplaire : +identification(oeuvre : Oeuvre) : Exemplaire {static}
    /// Résultat : un exemplaire de l'oeuvre qui est « En rayon » (null si aucun).
    /// </summary>
    public static Exemplaire? Identification(this IQueryable<Exemplaire> exemplaires, Oeuvre oeuvre) =>
        exemplaires
            .Where(e => e.OeuvreId == oeuvre.Id && !e.Emprunts.Any(emp => !emp.Archive))
            .OrderBy(e => e.Id)
            .FirstOrDefault();

    /// <summary>Exemplaire : +identification(oeuvre : Oeuvre, id : int) : Exemplaire {static}</summary>
    public static Exemplaire? Identification(this IQueryable<Exemplaire> exemplaires, Oeuvre oeuvre, int id) =>
        exemplaires.FirstOrDefault(e => e.OeuvreId == oeuvre.Id && e.Id == id);

    /// <summary>
    /// Emprunt : +identification(exemplaire : Exemplaire) : Emprunt {static}
    /// Résultat : l'emprunt non archivé de cet exemplaire (null si l'exemplaire est en rayon).
    /// </summary>
    public static Emprunt? Identification(this IQueryable<Emprunt> emprunts, Exemplaire exemplaire) =>
        emprunts.FirstOrDefault(e => e.ExemplaireId == exemplaire.Id && !e.Archive);

    /// <summary>Réservation : +identification(usager : Usager, oeuvre : Oeuvre) : Réservation {static}</summary>
    public static Reservation? Identification(this IQueryable<Reservation> reservations, Usager usager, Oeuvre oeuvre) =>
        reservations.FirstOrDefault(r => r.UsagerId == usager.Id && r.OeuvreId == oeuvre.Id);
}
