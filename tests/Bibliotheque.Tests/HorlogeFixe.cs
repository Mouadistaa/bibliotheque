using Bibliotheque.Entites;

// Calendrier.Horloge est statique : les tests ne doivent pas tourner en parallèle.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Bibliotheque.Tests;

/// <summary>
/// Horloge figée sur un jour donné, pour que les tests maîtrisent Today()
/// (garde [Today() &gt; dateRetour] des diagrammes « Rendre exemplaire »).
/// </summary>
public sealed class HorlogeFixe(DateOnly jour) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(jour.ToDateTime(new TimeOnly(10, 0)), TimeSpan.Zero);
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    /// <summary>Fait croire à l'application qu'on est le <paramref name="jour"/> donné.</summary>
    public static void AllerAu(DateOnly jour) => Calendrier.Horloge = new HorlogeFixe(jour);

    /// <summary>Remet la vraie horloge.</summary>
    public static void Reinitialiser() => Calendrier.Horloge = TimeProvider.System;
}
