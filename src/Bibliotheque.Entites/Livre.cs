namespace Bibliotheque.Entites;

/// <summary>«entity» Livre — généralisation de <see cref="Oeuvre"/>.</summary>
public class Livre : Oeuvre
{
    /// <summary>Constructeur réservé à EF Core.</summary>
    private Livre() { }

    /// <summary>+Livre(titre : string, auteur : string)</summary>
    public Livre(string titre, string auteur) : base(titre, auteur) { }
}
