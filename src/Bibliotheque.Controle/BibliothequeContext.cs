using Bibliotheque.Entites;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Controle;

/// <summary>
/// Persistance EF Core des classes «entity». Les associations et multiplicités suivent
/// le diagramme de classes :
/// <list type="bullet">
/// <item>Oeuvre 1 — 0..* Exemplaire (« possède ») : supprimer une oeuvre supprime ses exemplaires.</item>
/// <item>Exemplaire 0..1 — 0..* Emprunt (« a ») : un emprunt archivé survit au retrait de son exemplaire.</item>
/// <item>Usager 1 — 0..* Emprunt (« fait »), Usager 1 — 0..* Réservation (« fait »), Oeuvre 1 — 0..* Réservation (« a »).</item>
/// <item>Livre et Magazine spécialisent Oeuvre (une table, colonne discriminante « type »).</item>
/// </list>
/// </summary>
public class BibliothequeContext(DbContextOptions<BibliothequeContext> options) : DbContext(options)
{
    public DbSet<Usager> Usagers => Set<Usager>();
    public DbSet<Oeuvre> Oeuvres => Set<Oeuvre>();
    public DbSet<Exemplaire> Exemplaires => Set<Exemplaire>();
    public DbSet<Emprunt> Emprunts => Set<Emprunt>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usager>(e =>
        {
            e.ToTable("usager");
            e.Property(u => u.Nom).IsRequired().HasMaxLength(100);
            e.Property(u => u.Prenom).IsRequired().HasMaxLength(100);
            e.Property(u => u.Adresse).IsRequired().HasMaxLength(250);
            // identification(nom) doit désigner un seul usager
            e.HasIndex(u => u.Nom).IsUnique();
        });

        modelBuilder.Entity<Oeuvre>(e =>
        {
            e.ToTable("oeuvre");
            e.HasDiscriminator<string>("type")
                .HasValue<Livre>("Livre")
                .HasValue<Magazine>("Magazine");
            e.Property(o => o.Titre).IsRequired().HasMaxLength(200);
            e.Property(o => o.Auteur).IsRequired().HasMaxLength(150);
            // identification(titre) doit désigner une seule oeuvre
            e.HasIndex(o => o.Titre).IsUnique();
        });

        modelBuilder.Entity<Exemplaire>(e =>
        {
            e.ToTable("exemplaire");
            e.Property(x => x.Etat).IsRequired().HasMaxLength(50);
            e.HasOne(x => x.Oeuvre)
                .WithMany(o => o.Exemplaires)
                .HasForeignKey(x => x.OeuvreId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Emprunt>(e =>
        {
            e.ToTable("emprunt");
            e.HasOne(x => x.Usager)
                .WithMany(u => u.Emprunts)
                .HasForeignKey(x => x.UsagerId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Exemplaire)
                .WithMany(x => x.Emprunts)
                .HasForeignKey(x => x.ExemplaireId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Reservation>(e =>
        {
            e.ToTable("reservation");
            e.HasOne(x => x.Usager)
                .WithMany(u => u.Reservations)
                .HasForeignKey(x => x.UsagerId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Oeuvre)
                .WithMany(o => o.Reservations)
                .HasForeignKey(x => x.OeuvreId)
                .OnDelete(DeleteBehavior.Cascade);
            // identification(usager, oeuvre) doit désigner une seule réservation
            e.HasIndex(x => new { x.UsagerId, x.OeuvreId }).IsUnique();
        });
    }

    /// <summary>
    /// Les opérations supprimerXxx() des entités les marquent (<see cref="ISupprimable"/>) ;
    /// la suppression réelle a lieu ici, au moment de l'enregistrement.
    /// </summary>
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        foreach (var entree in ChangeTracker.Entries<ISupprimable>().Where(e => e.Entity.EstSupprime).ToList())
            entree.State = EntityState.Deleted;
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }
}
