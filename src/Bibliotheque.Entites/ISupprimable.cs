namespace Bibliotheque.Entites;

/// <summary>
/// Entité qu'une opération <c>supprimerXxx()</c> de la conception peut retirer.
/// L'entité se marque elle-même ; le contexte EF Core la supprime au <c>SaveChanges</c>.
/// Les entités restent ainsi indépendantes de la base de données.
/// </summary>
public interface ISupprimable
{
    bool EstSupprime { get; }
}
