namespace Bibliotheque.Entites;

/// <summary>«entity» Magazine — généralisation de <see cref="Oeuvre"/>.</summary>
public class Magazine : Oeuvre
{
    /// <summary>Constructeur réservé à EF Core.</summary>
    private Magazine() { }

    /// <summary>+Magazine(titre : string, auteur : string)</summary>
    public Magazine(string titre, string auteur) : base(titre, auteur) { }
}
