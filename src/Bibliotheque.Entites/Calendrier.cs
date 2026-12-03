namespace Bibliotheque.Entites;

/// <summary>
/// <c>Today()</c> des diagrammes (activité « Rendre exemplaire », garde <c>[Today() &gt; dateRetour]</c>).
/// L'horloge est remplaçable pour que les tests puissent simuler un retard.
/// </summary>
public static class Calendrier
{
    public static TimeProvider Horloge { get; set; } = TimeProvider.System;

    public static DateOnly Today() =>
        DateOnly.FromDateTime(Horloge.GetLocalNow().DateTime);
}
