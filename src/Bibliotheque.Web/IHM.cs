using Bibliotheque.Controle;

namespace Bibliotheque.Web;

/// <summary>
/// «boundary» IHM : reçoit le message n°1 de chaque diagramme de séquence
/// (<c>public void xxx(...)</c>, envoyé par le Bibliothécaire depuis une page) et
/// transmet le message n°2 à <see cref="Gestion"/>.
/// Classe « partial » comme Gestion : une seule classe, un fichier par paquetage.
/// </summary>
public partial class IHM
{
    private readonly Gestion _gestion;

    public IHM(Gestion gestion)
    {
        _gestion = gestion;
    }

    /// <summary>Résultat du dernier message transmis à Gestion (null avant toute action).</summary>
    public bool? DernierResultat { get; private set; }

    /// <summary>Message affiché au bibliothécaire après la dernière action.</summary>
    public string DernierMessage { get; private set; } = "";

    /// <summary>Retient le booléen renvoyé par Gestion et le message à afficher.</summary>
    private void Afficher(bool resultat, string succes, string echec)
    {
        DernierResultat = resultat;
        DernierMessage = resultat ? succes : echec;
    }
}
