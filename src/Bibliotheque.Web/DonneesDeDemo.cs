using Bibliotheque.Controle;

namespace Bibliotheque.Web;

/// <summary>
/// Jeu de données de démonstration, créé au premier démarrage si la base est vide
/// et si « Bibliotheque:DonneesDeDemo » vaut true (activé en Development).
/// Il passe par les opérations de Gestion, donc par les mêmes règles que l'IHM.
/// </summary>
public static class DonneesDeDemo
{
    public static void Charger(Gestion gestion, BibliothequeContext db)
    {
        if (db.Usagers.Any() || db.Oeuvres.Any()) return;

        gestion.AjouterUsager("Martin", "Alice", "12 rue des Lilas, 54000 Nancy");
        gestion.AjouterUsager("Bernard", "Hugo", "3 place Stanislas, 54000 Nancy");
        gestion.AjouterUsager("Petit", "Chloé", "8 quai Kléber, 67000 Strasbourg");

        gestion.AjouterOeuvre("Les Misérables", "Victor Hugo", "Livre");
        gestion.AjouterOeuvre("Le Petit Prince", "Antoine de Saint-Exupéry", "Livre");
        gestion.AjouterOeuvre("Science & Vie n°1300", "Collectif", "Magazine");

        gestion.AjouterExemplaire("Les Misérables", "bon état");
        gestion.AjouterExemplaire("Les Misérables", "bon état");
        gestion.AjouterExemplaire("Le Petit Prince", "bon état");
        gestion.AjouterExemplaire("Science & Vie n°1300", "bon état");

        gestion.Emprunter("Martin", "Le Petit Prince");
        gestion.Reserver("Bernard", "Le Petit Prince");
    }
}
