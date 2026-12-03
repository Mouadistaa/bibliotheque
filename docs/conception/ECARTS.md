# Écarts entre les roadmaps et le .vpp, et décisions

Ce fichier recense les points où le code des roadmaps fait plus, ou autre chose, que le `.vpp` (lu à travers `SPEC.md`).
Établi le 3 décembre 2026 par comparaison du code des deux roadmaps avec la version finale du `.vpp`.

Statuts :
- **DÉCIDÉ** : Claude Code applique la décision indiquée.
- **À TRANCHER** : Claude Code s'arrête et demande avant de coder la partie concernée.

## Ce qui a été vérifié et qui est conforme

- **Les 7 classes.** Mêmes attributs, mêmes types, mêmes opérations avec leurs paramètres dans le même ordre. `{static}` sur `dureeEmprunt` et les 6 `identification`, `{abstract}` sur `Oeuvre`.
- **Les 5 associations.** Multiplicités respectées : `Oeuvre 1 — 0..* Exemplaire`, `Exemplaire 0..1 — 0..* Emprunt`, `Usager 1 — 0..* Emprunt`, `Usager 1 — 0..* Réservation`, `Oeuvre 1 — 0..* Réservation`. Deux généralisations : `Livre` et `Magazine` héritent d'`Oeuvre`.
- **Les 15 diagrammes de séquence.** Messages, ordre, numéros et gardes, y compris la renumérotation d'« Emprunter » (3→6, et 3→8 avec l'extension) et de « Rendre » (3→10).
- **Les 5 machines à états.** Les valeurs des `enum` (`StatutUsager`, `StatutOeuvre`, `StatutExemplaire`, `StatutEmprunt`) sont exactement les états du `.vpp`. Réservation n'a qu'un état (« En attente »), donc pas d'`enum`.
- **Les attributs dérivés.** `/nbEmprunts` et `/nbRésa` sont des propriétés calculées (`NbEmprunts`, `NbResa`).

## E1. Valeur de `dureeEmprunt` — DÉCIDÉ

- **Le `.vpp`** déclare `-dureeEmprunt : int {static}`, sans valeur initiale.
- **Les roadmaps** utilisent 21 jours, partout : code, tests, IHM, rapport.
- **Décision :** coder `DureeEmprunt = 21`, comme la roadmap.
- **Dans le `.vpp` :** la valeur initiale `21` reste à saisir à la main dans Visual Paradigm (propriétés de l'attribut → *Initial value*). C'est facultatif pour le code.

## E2. Suppression d'une oeuvre réservée, d'un usager avec réservations — DÉCIDÉ (le `.vpp` est à jour)

**Règle métier retenue (3 décembre 2026) :**
- **Une oeuvre réservée ne peut pas être supprimée.** Le bibliothécaire annule d'abord les réservations (« Annuler résa »), car un usager qui attend ne doit pas perdre sa réservation sans le savoir.
- **Supprimer un usager supprime ses réservations et ses emprunts archivés.** Il quitte la bibliothèque : il n'y a personne à prévenir.

**Ce que dit maintenant le `.vpp` :**
- Séquence « Supprimer oeuvre », message 4 : `[aucun exemplaire emprunté et aucune réservation] public void supprimerOeuvre()`.
- Machine à états d'Oeuvre : `supprimerOeuvre()` part seulement de « Disponible » (`nbRésa = 0`), comme avant.
- Machine à états de Réservation : nouvelle sortie `En attente → (final) : Suppression de l'usager / supprimerReservation()`.
- Machine à états d'Emprunt : nouvelle sortie `Archivé → (final) : Suppression de l'usager`.

**Ce que Claude Code doit changer par rapport aux roadmaps :**

1. **B4a, `Gestion.SupprimerOeuvre`** : la garde du message 4 devient
   ```csharp
   if (oeuvre.Exemplaires.Any(x => x.Statut == StatutExemplaire.Emprunte)
       || oeuvre.Statut != StatutOeuvre.Disponible) return false;   // 4 : garde [aucun exemplaire emprunté et aucune réservation]
   ```
   Le reste est inchangé. `.Include(o => o.Reservations)` est déjà dans le code de la roadmap : il est indispensable pour que `oeuvre.Statut` soit juste.
2. **B4b** :
   - `IHM.SupprimerOeuvre`, message d'échec : `"Suppression impossible : oeuvre introuvable, exemplaire emprunté ou réservation en attente."` ;
   - message de succès : `$"Oeuvre « {titre} » supprimée avec ses exemplaires."` (il n'y a plus de réservations à supprimer) ;
   - page `Oeuvres.razor`, texte d'aide de « Supprimer oeuvre » : `Supprime aussi ses exemplaires. Refusé si un exemplaire est emprunté ou si l'oeuvre est réservée.`
3. **B4c** : le test `SupprimerOeuvre_supprime_exemplaires_et_reservations_sauf_si_un_exemplaire_est_emprunte` est remplacé par :
   ```csharp
   [Fact]
   public void SupprimerOeuvre_refuse_si_un_exemplaire_est_emprunte_ou_si_l_oeuvre_est_reservee()
   {
       _b.Catalogue(exemplaires: 1);
       G.AjouterUsager("Bernard", "Hugo", "Metz");
       G.Emprunter("Martin", "Germinal");
       G.Reserver("Bernard", "Germinal");

       Assert.False(G.SupprimerOeuvre("Germinal"));                 // un exemplaire est emprunté
       G.Rendre("Germinal", _b.PremierExemplaire(), abime: false);
       Assert.False(G.SupprimerOeuvre("Germinal"));                 // l'oeuvre est encore réservée
       G.AnnulerReservation("Bernard", "Germinal");
       Assert.True(G.SupprimerOeuvre("Germinal"));                  // [aucun exemplaire emprunté et aucune réservation]

       using var db = _b.Db();
       Assert.Empty(db.Oeuvres);
       Assert.Empty(db.Exemplaires);
       Assert.Null(db.Emprunts.Single().ExemplaireId);              // l'emprunt archivé est conservé
   }
   ```
   Mets aussi à jour le tableau « Test → Diagramme vérifié » de la PR.
4. **Inchangé** : `SupprimerUsager` et sa cascade EF Core (réservations et emprunts archivés), qui correspondent maintenant aux nouvelles sorties des machines à états de Réservation et d'Emprunt. Le test `SupprimerUsager_refuse_tant_qu_un_emprunt_est_en_cours` reste tel quel.
5. **M5** (traçabilité, faite par Mouad) : la ligne « Supprimer oeuvre » du tableau 3 doit citer la nouvelle garde.

## E3. Contrôles techniques autorisés hors diagrammes — DÉCIDÉ

Ce ne sont pas des messages des diagrammes. Ils rendent le modèle exécutable sans faire planter la base, et sont signalés dans `docs/TRACABILITE.md` §4 et dans le rapport. **C'est la liste complète : aucun autre contrôle ne doit être ajouté.**

1. Saisie vide refusée (`Gestion.Vide(...)`) dans toutes les méthodes de `Gestion`.
2. `AjouterUsager` refuse un nom déjà utilisé ; `ModifierUsager` refuse un nouveau nom déjà utilisé. Les deux réutilisent `identification(nom)`.
3. `AjouterOeuvre` refuse un titre déjà utilisé (réutilise `identification(titre)`) et un type autre que « Livre » ou « Magazine ».
4. `Reserver` refuse une deuxième réservation du même usager pour la même oeuvre (réutilise `identification(usager, oeuvre)`).
5. Le constructeur `Emprunt(...)` lève `ArgumentException` si l'exemplaire n'appartient pas à l'oeuvre.
6. Index uniques en base : `usager.Nom`, `oeuvre.Titre`, `(UsagerId, OeuvreId)` de `reservation`. Ils garantissent qu'une `identification` ne renvoie jamais deux objets.

## E4. Sens de `identification(oeuvre)` pour Exemplaire — DÉCIDÉ

- **Le `.vpp`** déclare `+identification(oeuvre : Oeuvre) : Exemplaire {static}`, sans préciser lequel.
- **Décision (roadmap M2) :** l'opération renvoie le premier exemplaire **en rayon** de l'oeuvre (le plus petit `Id`), ou `null` s'il n'y en a aucun.
- **Pourquoi :** c'est le seul sens compatible avec la garde `[exemplaire = null]` de « Réserver Oeuvre » et avec « Emprunter exemplaire ».

## E5. Points mineurs, sans impact sur le code — DÉCIDÉ

- **Nom du paquetage.** Il s'appelle « Gérer exemplaires et oeuvres » (sous-paquetages « gérer oeuvres » et « gérer exemplaires ») dans le `.vpp`, et « Gérer oeuvres et exemplaires » dans les roadmaps. On garde les noms de fichiers des roadmaps (`Gestion.GererOeuvresExemplaires.cs`).
- **Garde de la séquence « Rendre un exemplaire en retard ».** Son message 7 (`enregistrerNbJourRetard`) n'a pas de garde, contrairement au message 7 de « Rendre exemplaire ». Les deux diagrammes donnent une seule méthode `Rendre` : la garde `[Today() > dateRetour]` couvre les messages 6 et 7.
- **Diagramme d'activité « Emprunter un exemplaire d'une oeuvre réservée ».** Il écrit « Identifier Réservation(Usager, Oeuvre, DateJour) », mais la séquence appelle `identification(usager, oeuvre)`. Le code suit la séquence, qui est le diagramme de référence pour `Gestion`.
- **Acteur Usager.** Le diagramme de cas d'utilisation contient un acteur « Usager », relié seulement au Bibliothécaire. Le Bibliothécaire reste le seul utilisateur de l'application : pas d'écran pour l'usager.
- **Diagramme « Emprunter exemplaire Details ».** C'est une description de cas d'utilisation : rien à coder.
- **Attributs dérivés renommés.** Si les attributs dérivés ont été renommés sans « / » (case *Derived* cochée dans VP), `SPEC.md` les signale quand même comme dérivés. Ils restent des propriétés calculées.

## Procédure si le `.vpp` change

1. Mouad modifie le `.vpp` dans Visual Paradigm, sur une branche `conception/…`.
2. Claude Code régénère `SPEC.md` (`python tools/vpp_spec.py …`) et lit le diff.
3. Il met à jour ce fichier si un écart est résolu ou apparaît, puis adapte le code dans la même PR.
