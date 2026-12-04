using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Controle;

/// <summary>
/// «control» Gestion : reçoit le message n°2 de chaque diagramme de séquence
/// (<c>public booléen xxx(...)</c>) et enchaîne les messages vers les «entity».
/// La classe est « partial » : UNE seule classe Gestion (la ligne de vie :Gestion des séquences),
/// écrite dans plusieurs fichiers, un par paquetage de cas d'utilisation,
/// pour que Mouad et Baptiste puissent coder en parallèle sans conflit Git.
/// </summary>
public partial class Gestion
{
    /// <summary>État donné à un exemplaire rendu abîmé (activité « Rendre un exemplaire abîmé »).</summary>
    public const string EtatMauvais = "mauvais état";

    private readonly IDbContextFactory<BibliothequeContext> _fabrique;

    public Gestion(IDbContextFactory<BibliothequeContext> fabrique)
    {
        _fabrique = fabrique;
    }

    /// <summary>Vrai si au moins une des valeurs est vide (saisie incomplète dans l'IHM).</summary>
    private static bool Vide(params string[] valeurs) =>
        valeurs.Any(string.IsNullOrWhiteSpace);
}
