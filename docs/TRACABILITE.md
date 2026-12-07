# Traçabilité conception → code

La conception de référence est docs/conception/Bibliotheque.vpp (Visual Paradigm).
Ce document fait le lien entre chaque élément du modèle et le code. Règle
d'équipe : on ne code rien qui ne soit pas dans la conception ; si la
conception doit changer, on modifie d'abord le .vpp, dans la même PR.

## 1. Architecture BCE (Boundary / Control / Entity)

| Stéréotype | Ligne de vie | Projet .NET | Classe(s) |
|---|---|---|---|
| «boundary» | `:IHM` | `src/Bibliotheque.Web` (Blazor) | `IHM` + les pages `Components/Pages/*.razor` |
| «control» | `:Gestion` | `src/Bibliotheque.Controle` | `Gestion` (+ `BibliothequeContext` pour la persistance) |
| «entity» | `:Usager`, `:Oeuvre`, … | `src/Bibliotheque.Entites` | `Usager`, `Oeuvre`, `Livre`, `Magazine`, `Exemplaire`, `Emprunt`, `Reservation` |

Dépendances : `Web → Controle → Entites`. Les entités ne connaissent ni EF Core ni Blazor.

## 2. Conventions de nommage UML → C#

| UML (.vpp) | C# | Exemple |
|---|---|---|
| Classe | même nom, sans accent | `Réservation` → `Reservation` |
| Attribut `-nom : type` | propriété `Nom { get; private set; }` | `-nbJourRetard : int` → `NbJourRetard` |
| Opération `+nom(...)` | méthode en PascalCase | `+modifierUsager(...)` → `ModifierUsager(...)` |
| Constructeur `+Classe(...)` | constructeur public | `+Emprunt(usager, oeuvre, exemplaire, dateJour)` |
| Attribut `{static}` | propriété statique | `-dureeEmprunt : int {static}` → `Emprunt.DureeEmprunt` |
| `{static} identification(...)` | méthode d'extension sur l'ensemble des objets | `db.Usagers.Identification(nom)` (`Identifications.cs`) |
| Types `string` / `int` / `boolean` / `Date` | `string` / `int` / `bool` / `DateOnly` | |
| `Today()` | `Calendrier.Today()` | |
| `{abstract}` | `abstract class` | `Oeuvre` |
| Généralisation | héritage (table unique, colonne `type`) | `Livre : Oeuvre` |
| Association + multiplicités | navigation + clé étrangère EF Core | `Exemplaire 0..1 — 0..* Emprunt` → `Emprunt.ExemplaireId` (nullable) |
| Machine à états | `enum` + propriété calculée `Statut` | `Usager.Statut` : `SansEmprunt` / `AvecEmprunts` ; `Oeuvre.Statut` : `Disponible` / `Reservee` ; `Exemplaire.Statut` : `EnRayon` / `Emprunte` ; `Emprunt.Statut` : `EnCours` / `EnRetard` / `Archive` |
| Attribut dérivé `/nom : type` | propriété calculée, jamais stockée | `/nbEmprunts : int` → `Usager.NbEmprunts` ; `/nbRésa : int` → `Oeuvre.NbResa` |
| Message `public booléen xxx(...)` vers `:Gestion` | `bool Gestion.Xxx(...)` | |
| Message `public void xxx(...)` vers `:IHM` | `void IHM.Xxx(...)` | |
| Garde `[condition]` sur un message | `if` avant l'appel | `[abime] supprimerExemplaire()` |
| `supprimerXxx()` | l'entité se marque (`ISupprimable`), le contexte la supprime au `SaveChanges` | |

## 3. Cas d'utilisation → séquence → code

Chaque méthode de `Gestion` reprend son diagramme de séquence ; les numéros
des messages sont écrits en commentaire dans le code.

| Paquetage | Cas d'utilisation | IHM / Gestion | Messages vers les «entity» | Page | Test |
|---|---|---|---|---|---|
| Gérer usager | Ajouter usager | `AjouterUsager(nom, prenom, adresse)` | «create» `Usager(...)` | `/usagers` | `AjouterUsager_cree_l_usager…` |
| Gérer usager | Modifier usager | `ModifierUsager(ancienNom, nom, prenom, adresse)` | `identification(nom)`, `modifierUsager(...)` | `/usagers` | `ModifierUsager_identifie…` |
| Gérer usager | Supprimer usager | `SupprimerUsager(nom)` | `identification(nom)`, `[aucun emprunt en cours] supprimerUsager()` | `/usagers` | `SupprimerUsager_refuse…` |
| Gérer oeuvres | Ajouter oeuvre | `AjouterOeuvre(titre, auteur, type)` | «create» `Livre(...)` ou `Magazine(...)` selon `[type]` | `/oeuvres` | `AjouterOeuvre_cree…` |
| Gérer oeuvres | Supprimer oeuvre | `SupprimerOeuvre(titre)` | `identification(titre)`, `[aucun exemplaire emprunté et aucune réservation] supprimerOeuvre()` | `/oeuvres` | `SupprimerOeuvre_refuse…` |
| Gérer exemplaires | Ajouter exemplaire | `AjouterExemplaire(titre, etat)` | `identification(titre)`, «create» `Exemplaire(oeuvre, etat)` | `/exemplaires` | `AjouterExemplaire_et_modifierExemplaire` |
| Gérer exemplaires | modifier exemplaire | `ModifierExemplaire(titre, id, etat)` | `identification(titre)`, `identification(oeuvre, id)`, `modifierExemplaire(etat)` | `/exemplaires` | idem |
| Gérer exemplaires | Supprimer exemplaire | `SupprimerExemplaire(titre, id)` | `identification(...)` ×2, `[exemplaire en rayon] supprimerExemplaire()` | `/exemplaires` | `SupprimerExemplaire_seulement…` |
| Gérer réservation | Emprunter exemplaire | `Emprunter(nom, titre)` | `identification(nom)`, `identification(titre)`, `identification(oeuvre)`, «create» `Emprunt(...)` | `/emprunts` | `Emprunter_cree_l_emprunt…` |
| Gérer réservation | Emprunter un exemplaire d'une oeuvre réservée («extend», «include» Annuler résa) | `Emprunter(nom, titre)` + `identification(usager, oeuvre)`, `[réservation existante] supprimerReservation()` | | `/emprunts` | `Emprunter_une_oeuvre_reservee…` |
| Gérer réservation | Réserver Oeuvre | `Reserver(nom, titre)` | `identification(...)` ×3, `[exemplaire = null]` «create» `Réservation(...)` | `/reservations` | `Reserver_seulement_si…` |
| Gérer réservation | Annuler résa | `AnnulerReservation(nom, titre)` | `identification(...)` ×3, `supprimerReservation()` | `/reservations` | `AnnulerReservation_supprime…` |
| Gérer réservation | Rendre exemplaire | `Rendre(titre, id, abime)` | `identification(...)` ×3, `archiver()` | `/emprunts` | `Rendre_a_l_heure…` |
| Gérer réservation | Rendre un exemplaire en retard («extend») | `Rendre(titre, id, abime)` | `[Today() > dateRetour] calculerNbJourRetard()`, `enregistrerNbJourRetard(n)` | `/emprunts` | `Rendre_en_retard…` |
| Gérer réservation | rendre un exemplaire abimé («extend») | `Rendre(titre, id, abime)` | `[abime] modifierExemplaire("mauvais état")`, `[abime] supprimerExemplaire()` | `/emprunts` | `Rendre_abime…` |

## 4. Choix d'implémentation (ce que la conception ne dit pas)

Ces points ne changent aucun comportement du modèle ; ils le rendent
exécutable.

- Identifiants : la conception identifie un usager par son nom et une oeuvre
  par son titre. La base impose donc l'unicité de `usager.Nom`,
  de `oeuvre.Titre` et d'une réservation par couple usager/oeuvre.
- Contrôles de saisie hors diagrammes (liste complète) : saisie vide
  refusée dans toutes les méthodes de `Gestion` ; `AjouterUsager` et
  `ModifierUsager` refusent un nom déjà utilisé ; `AjouterOeuvre` refuse un
  titre déjà utilisé et un type autre que « Livre » ou « Magazine » ; `Reserver`
  refuse une double réservation en réutilisant `identification(usager, oeuvre)` ;
  le constructeur `Emprunt(...)` lève `ArgumentException` si l'exemplaire
  n'appartient pas à l'oeuvre.
- Durée d'emprunt : le modèle ne donne pas de valeur initiale à
  `dureeEmprunt`, on retient 21 jours.
- Suppressions : une oeuvre réservée ne peut pas être supprimée
  (garde du message 4 de « Supprimer oeuvre ») ; supprimer un usager supprime
  ses réservations et ses emprunts archivés (sorties des machines à états de
  Réservation et d'Emprunt).
- `identification(oeuvre)` d'Exemplaire : premier exemplaire en rayon, plus
  petit `Id`, seul sens compatible avec la garde `[exemplaire = null]` de
  « Réserver Oeuvre ».
- Exemplaire retiré : ses emprunts archivés sont conservés avec `ExemplaireId = null`,
  d'où la multiplicité `0..1`. Pour que l'historique affiche encore le titre,
  la table `emprunt` garde en colonne fantôme (`OeuvreId`, sans propriété C#)
  l'oeuvre reçue par `Emprunt(usager, oeuvre, exemplaire, dateJour)` :
  la classe `Emprunt` du diagramme n'est pas modifiée.
- Listes affichées : `Catalogue`, en lecture seule. Ce n'est pas un cas
  d'utilisation : toute modification passe par `IHM → Gestion`.
- Résultat affiché : `IHM` garde le booléen renvoyé par `Gestion` pour
  afficher un message au bibliothécaire.
- Pages : l'usager, l'oeuvre ou l'exemplaire est choisi dans une liste
  déroulante ou sur la ligne du tableau ; la page transmet son nom, son titre
  ou son numéro à `IHM`, avec les paramètres du message 1.
