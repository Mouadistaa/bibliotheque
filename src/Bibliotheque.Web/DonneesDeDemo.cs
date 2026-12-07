using Bibliotheque.Controle;
using Bibliotheque.Entites;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Web;

/// <summary>
/// Jeu de données de démonstration, créé au démarrage si la base est vide
/// et si « Bibliotheque:DonneesDeDemo » vaut true (activé en Development),
/// ou si l'application est lancée avec --reset-demo.
/// Tout passe par les opérations de Gestion, donc par les mêmes règles que l'IHM.
/// Pour les prêts passés (retards, historique), on avance l'horloge de Calendrier
/// au jour voulu le temps de l'opération, puis on remet l'horloge système.
/// </summary>
public static class DonneesDeDemo
{
    public static void Charger(Gestion gestion, BibliothequeContext db)
    {
        if (db.Usagers.Any() || db.Oeuvres.Any()) return;

        var aujourdhui = Calendrier.Today();
        var horlogeSysteme = Calendrier.Horloge;
        try
        {
            Usagers(gestion);
            Catalogue(gestion);
            Historique(gestion, db, jour => Calendrier.Horloge = new HorlogeDemo(aujourdhui.AddDays(-jour)));
        }
        finally
        {
            Calendrier.Horloge = horlogeSysteme;
        }
    }

    private static void Usagers(Gestion g)
    {
        Exiger(g.AjouterUsager("Lefèvre", "Camille", "12 rue des Carmes, 54000 Nancy"));
        Exiger(g.AjouterUsager("Moreau", "Julien", "5 avenue Foch, 57000 Metz"));
        Exiger(g.AjouterUsager("Girard", "Élodie", "27 rue Saint-Dizier, 54000 Nancy"));
        Exiger(g.AjouterUsager("Rousseau", "Antoine", "14 rue des Tanneurs, 67000 Strasbourg"));
        Exiger(g.AjouterUsager("Fontaine", "Léa", "3 place de la Carrière, 54000 Nancy"));
        Exiger(g.AjouterUsager("Mercier", "Thomas", "41 boulevard d'Austrasie, 54000 Nancy"));
        Exiger(g.AjouterUsager("Chevalier", "Inès", "9 rue Serpenoise, 57000 Metz"));
        Exiger(g.AjouterUsager("Benali", "Yasmine", "18 rue Thiers, 88100 Saint-Dié-des-Vosges"));
    }

    private static void Catalogue(Gestion g)
    {
        // (titre, auteur, état de chaque exemplaire)
        (string Titre, string Auteur, string[] Etats)[] oeuvres =
        [
            ("Les Misérables", "Victor Hugo", ["bon état", "état moyen"]),
            ("Notre-Dame de Paris", "Victor Hugo", ["bon état"]),
            ("Germinal", "Émile Zola", ["bon état"]),
            ("L'Assommoir", "Émile Zola", ["bon état"]),
            ("L'Étranger", "Albert Camus", ["bon état", "bon état"]),
            ("La Peste", "Albert Camus", ["bon état", "bon état"]),
            ("Le Petit Prince", "Antoine de Saint-Exupéry", ["bon état", "bon état", "bon état"]),
            ("Vol de nuit", "Antoine de Saint-Exupéry", ["bon état"]),
            ("L'Amant", "Marguerite Duras", ["bon état", "bon état"]),
            ("Madame Bovary", "Gustave Flaubert", ["bon état"]),
            ("Le Rouge et le Noir", "Stendhal", ["bon état", "bon état"]),
            ("Bel-Ami", "Guy de Maupassant", ["bon état"]),
        ];
        foreach (var (titre, auteur, etats) in oeuvres)
        {
            Exiger(g.AjouterOeuvre(titre, auteur, "Livre"));
            foreach (var etat in etats)
                Exiger(g.AjouterExemplaire(titre, etat));
        }
    }

    /// <summary>Prêts, retours et réservations, groupés par cas de démo ; <c>ilYa(n)</c> fixe Today() à J-n.</summary>
    private static void Historique(Gestion g, BibliothequeContext db, Action<int> ilYa)
    {
        void Emprunter(int jours, string nom, string titre) { ilYa(jours); Exiger(g.Emprunter(nom, titre)); }
        void Reserver(int jours, string nom, string titre) { ilYa(jours); Exiger(g.Reserver(nom, titre)); }
        void Rendre(int jours, string nom, string titre)
        {
            ilYa(jours);
            var id = db.Emprunts.AsNoTracking()
                .Where(e => !e.Archive && e.Usager.Nom == nom && e.Exemplaire!.Oeuvre.Titre == titre)
                .Select(e => e.ExemplaireId!.Value).Single();
            Exiger(g.Rendre(titre, id, abime: false));
        }

        // Historique : prêts rendus (archivés), dont un rendu en retard
        Emprunter(70, "Mercier", "Vol de nuit");
        Emprunter(60, "Girard", "Le Petit Prince");
        Emprunter(50, "Chevalier", "Les Misérables");
        Emprunter(45, "Lefèvre", "L'Amant");
        Rendre(45, "Girard", "Le Petit Prince");
        Rendre(40, "Mercier", "Vol de nuit");                    // rendu avec 9 jours de retard
        Rendre(35, "Chevalier", "Les Misérables");
        Rendre(30, "Lefèvre", "L'Amant");

        // Prêts en retard (durée de prêt : 21 jours)
        Emprunter(38, "Rousseau", "Germinal");                   // 17 jours de retard
        Emprunter(31, "Mercier", "Madame Bovary");               // 10 jours de retard
        Emprunter(26, "Chevalier", "L'Assommoir");               //  5 jours de retard

        // Œuvre réservée puis rendue : réservation en attente, exemplaire en rayon
        Emprunter(20, "Moreau", "Notre-Dame de Paris");
        Reserver(10, "Fontaine", "Notre-Dame de Paris");
        Rendre(1, "Moreau", "Notre-Dame de Paris");

        // Autres réservations en attente (sur des œuvres sans exemplaire en rayon)
        Reserver(15, "Girard", "Germinal");
        Reserver(9, "Benali", "L'Assommoir");
        Reserver(6, "Moreau", "Madame Bovary");

        // Prêts en cours, pas en retard ; les deux exemplaires de La Peste sont sortis
        Emprunter(12, "Lefèvre", "Le Rouge et le Noir");
        Emprunter(8, "Girard", "La Peste");
        Emprunter(5, "Moreau", "L'Étranger");
        Emprunter(2, "Rousseau", "La Peste");
    }

    /// <summary>Une opération refusée signifie que le jeu de données viole une règle : on s'arrête.</summary>
    private static void Exiger(bool reussi)
    {
        if (!reussi) throw new InvalidOperationException("Données de démo : une opération de Gestion a été refusée.");
    }

    /// <summary>Horloge figée à midi le jour donné (Today() renvoie ce jour).</summary>
    private sealed class HorlogeDemo(DateOnly jour) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(jour.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}
