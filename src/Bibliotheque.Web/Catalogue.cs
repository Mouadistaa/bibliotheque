using Bibliotheque.Controle;
using Bibliotheque.Entites;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Web;

/// <summary>
/// Lecture seule, pour afficher les listes dans les pages.
/// Ce n'est pas un cas d'utilisation : aucune donnée n'est modifiée ici
/// (toutes les modifications passent par IHM → Gestion, comme dans les séquences).
/// </summary>
public class Catalogue(IDbContextFactory<BibliothequeContext> fabrique)
{
    public List<Usager> Usagers()
    {
        using var db = fabrique.CreateDbContext();
        return db.Usagers.AsNoTracking()
            .Include(u => u.Emprunts)
            .Include(u => u.Reservations)
            .OrderBy(u => u.Nom).ToList();
    }

    public List<Oeuvre> Oeuvres()
    {
        using var db = fabrique.CreateDbContext();
        return db.Oeuvres.AsNoTracking()
            .Include(o => o.Exemplaires).ThenInclude(x => x.Emprunts)
            .Include(o => o.Reservations)
            .OrderBy(o => o.Titre).ToList();
    }

    public List<Exemplaire> Exemplaires()
    {
        using var db = fabrique.CreateDbContext();
        return db.Exemplaires.AsNoTracking()
            .Include(x => x.Oeuvre)
            .Include(x => x.Emprunts)
            .OrderBy(x => x.Oeuvre.Titre).ThenBy(x => x.Id).ToList();
    }

    public List<Emprunt> Emprunts()
    {
        using var db = fabrique.CreateDbContext();
        return db.Emprunts.AsNoTracking()
            .Include(e => e.Usager)
            .Include(e => e.Exemplaire).ThenInclude(x => x!.Oeuvre)
            .OrderBy(e => e.Archive).ThenByDescending(e => e.Date).ToList();
    }

    /// <summary>Titre de l'oeuvre par id d'emprunt, y compris quand l'exemplaire a été retiré.</summary>
    public Dictionary<int, string> TitresDesEmprunts()
    {
        using var db = fabrique.CreateDbContext();
        return db.TitresDesEmprunts();
    }

    public List<Reservation> Reservations()
    {
        using var db = fabrique.CreateDbContext();
        return db.Reservations.AsNoTracking()
            .Include(r => r.Usager)
            .Include(r => r.Oeuvre)
            .OrderBy(r => r.Date).ToList();
    }
}
