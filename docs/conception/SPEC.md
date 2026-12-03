# Spécification extraite du .vpp

Source : `docs/conception/Bibliotheque.vpp` — généré par `tools/vpp_spec.py`. **Ne pas éditer à la main** : relancer le script.

Ce fichier est la traduction fidèle du projet Visual Paradigm. En cas de doute, c'est lui (donc le .vpp) qui fait foi, pas les roadmaps.

## 0. Inventaire des diagrammes

- ActivityDiagram : 15
- ClassDiagram : 1
- InteractionDiagram : 15
- StateDiagram : 5
- UseCaseDescriptionDiagram : 1
- UseCaseDiagram : 1

## 1. Diagramme de classes

### Classe `Emprunt`

| Attribut | Type | Visibilité | Remarque |
|---|---|---|---|
| `id` | `int` | - |  |
| `date` | `Date` | - |  |
| `dateRetour` | `Date` | - |  |
| `nbJourRetard` | `int` | - |  |
| `archive` | `boolean` | - |  |
| `dureeEmprunt` | `int` | - | {static} |

| Opération | Paramètres | Retour | Remarque |
|---|---|---|---|
| +`Emprunt` | usager : Usager, oeuvre : Oeuvre, exemplaire : Exemplaire, dateJour : Date |  |  |
| +`identification` | exemplaire : Exemplaire | Emprunt | {static} |
| +`calculerNbJourRetard` |  | int |  |
| +`enregistrerNbJourRetard` | nbJourRetard : int | void |  |
| +`archiver` |  | void |  |

### Classe `Exemplaire`

| Attribut | Type | Visibilité | Remarque |
|---|---|---|---|
| `id` | `int` | - |  |
| `etat` | `string` | - |  |

| Opération | Paramètres | Retour | Remarque |
|---|---|---|---|
| +`Exemplaire` | oeuvre : Oeuvre, etat : string |  |  |
| +`identification` | oeuvre : Oeuvre | Exemplaire | {static} |
| +`identification` | oeuvre : Oeuvre, id : int | Exemplaire | {static} |
| +`modifierExemplaire` | etat : string | void |  |
| +`supprimerExemplaire` |  | void |  |

### Classe `Livre`
Hérite de : `Oeuvre`

| Attribut | Type | Visibilité | Remarque |
|---|---|---|---|

| Opération | Paramètres | Retour | Remarque |
|---|---|---|---|
| +`Livre` | titre : string, auteur : string |  |  |

### Classe `Magazine`
Hérite de : `Oeuvre`

| Attribut | Type | Visibilité | Remarque |
|---|---|---|---|

| Opération | Paramètres | Retour | Remarque |
|---|---|---|---|
| +`Magazine` | titre : string, auteur : string |  |  |

### Classe `Oeuvre` {abstract}

| Attribut | Type | Visibilité | Remarque |
|---|---|---|---|
| `id` | `int` | - |  |
| `titre` | `string` | - |  |
| `auteur` | `string` | - |  |
| `nbRésa` | `int` | - | dérivé |

| Opération | Paramètres | Retour | Remarque |
|---|---|---|---|
| +`Oeuvre` | titre : string, auteur : string |  |  |
| +`identification` | titre : string | Oeuvre | {static} |
| +`supprimerOeuvre` |  | void |  |

### Classe `Réservation`

| Attribut | Type | Visibilité | Remarque |
|---|---|---|---|
| `id` | `int` | - |  |
| `date` | `Date` | - |  |

| Opération | Paramètres | Retour | Remarque |
|---|---|---|---|
| +`Réservation` | usager : Usager, oeuvre : Oeuvre, dateJour : Date |  |  |
| +`identification` | usager : Usager, oeuvre : Oeuvre | Réservation | {static} |
| +`supprimerReservation` |  | void |  |

### Classe `Usager`

| Attribut | Type | Visibilité | Remarque |
|---|---|---|---|
| `id` | `int` | - |  |
| `nom` | `string` | - |  |
| `prenom` | `string` | - |  |
| `adresse` | `string` | - |  |
| `nbEmprunts` | `int` | - | dérivé |

| Opération | Paramètres | Retour | Remarque |
|---|---|---|---|
| +`Usager` | nom : string, prenom : string, adresse : string |  |  |
| +`identification` | nom : string | Usager | {static} |
| +`modifierUsager` | nom : string, prenom : string, adresse : string | void |  |
| +`supprimerUsager` |  | void |  |

### Associations

| De | Nom | Vers | Multiplicité (de → vers) |
|---|---|---|---|
| `Exemplaire` | a | `Emprunt` | 0..1 → 0..* |
| `Emprunt` | fait | `Usager` | 0..* → 1 |
| `Usager` | fait | `Réservation` | 1 → 0..* |
| `Oeuvre` | a | `Réservation` | 1 → 0..* |
| `Oeuvre` | possède | `Exemplaire` | 1 → 0..* |

### Généralisations

- `Livre` hérite de `Oeuvre`
- `Magazine` hérite de `Oeuvre`

## 2. Cas d'utilisation

| ID | Cas d'utilisation | Paquetage | Sur le diagramme |
|---|---|---|---|
| UC06 | modifier exemplaire | Back Office › Gérer exemplaires et oeuvres › gérer exemplaires | oui |
| UC08 | Réserver Oeuvre | Front Office › Gérer réservation | oui |
| UC09 | Rendre exemplaire | Front Office › Gérer réservation | oui |
| UC10 | Ajouter usager | Front Office › Gérer usager | oui |
| UC13 | Ajouter exemplaire | Back Office › Gérer exemplaires et oeuvres › gérer exemplaires | oui |
| UC14 | Supprimer exemplaire | Back Office › Gérer exemplaires et oeuvres › gérer exemplaires | oui |
| UC15 | Modifier usager | Front Office › Gérer usager | oui |
| UC16 | Supprimer usager | Front Office › Gérer usager | oui |
| UC18 | Annuler résa | Front Office › Gérer réservation | oui |
| UC19 | rendre un exemplaire abimé | Front Office › Gérer réservation | oui |
| UC20 | Rendre un exemplaire en retard | Front Office › Gérer réservation | oui |
| UC21 | Emprunter un exemplaire d'une oeuvre réservée | Front Office › Gérer réservation | oui |
| UC22 | Ajouter oeuvre | Back Office › Gérer exemplaires et oeuvres › gérer oeuvres | oui |
| UC23 | Supprimer oeuvre | Back Office › Gérer exemplaires et oeuvres › gérer oeuvres | oui |
| UC24 | Emprunter exemplaire | Front Office › Gérer réservation | oui |

### Relations entre cas

- «include» : `Emprunter un exemplaire d'une oeuvre réservée` → `Annuler résa`
- «extend» : `Rendre exemplaire` → `rendre un exemplaire abimé`
- «extend» : `Rendre exemplaire` → `Rendre un exemplaire en retard`
- «extend» : `Emprunter exemplaire` → `Emprunter un exemplaire d'une oeuvre réservée`

### Acteurs

- Bibliothécaire
- Usager

## 2 bis. Rattachement des diagrammes (diagramme → élément parent)

| Diagramme | Type | Rattaché à |
|---|---|---|
| Ajouter exemplaire Activity Diagram | ActivityDiagram | UseCase 'Ajouter exemplaire' |
| Ajouter oeuvre Activity Diagram | ActivityDiagram | UseCase 'Ajouter oeuvre' |
| Ajouter usager Activity Diagram | ActivityDiagram | UseCase 'Ajouter usager' |
| Annuler résa Activity Diagram | ActivityDiagram | UseCase 'Annuler résa' |
| Emprunter exemplaire Activity Diagram | ActivityDiagram | UseCase 'Emprunter exemplaire' |
| Emprunter un exemplaire d'une oeuvre réservée Activity Diagram | ActivityDiagram | UseCase "Emprunter un exemplaire d'une oeuvre réservée" |
| Modifier usager Activity Diagram | ActivityDiagram | UseCase 'Modifier usager' |
| Rendre un exemplaire Activity Diagram | ActivityDiagram | UseCase 'Rendre exemplaire' |
| Rendre un exemplaire abimé Activity Diagram | ActivityDiagram | Activity 'Rendre un exemplaire abimé' |
| Rendre un exemplaire en retard Activity Diagram | ActivityDiagram | Activity 'Rendre un exemplaire en retard' |
| Reserver Oeuvre Activity Diagram | ActivityDiagram | UseCase 'Réserver Oeuvre' |
| Supprimer exemplaire Activity Diagram | ActivityDiagram | UseCase 'Supprimer exemplaire' |
| Supprimer oeuvre Activity Diagram | ActivityDiagram | UseCase 'Supprimer oeuvre' |
| Supprimer usager Activity Diagram | ActivityDiagram | UseCase 'Supprimer usager' |
| modifier exemplaire Activity Diagram | ActivityDiagram | UseCase 'modifier exemplaire' |
| Diagramme de Classes Bibliothèque | ClassDiagram | (racine) |
| Ajouter exemplaire Sequence Diagram | InteractionDiagram | UseCase 'Ajouter exemplaire' |
| Ajouter oeuvre Sequence Diagram | InteractionDiagram | UseCase 'Ajouter oeuvre' |
| Ajouter usager Sequence Diagram | InteractionDiagram | UseCase 'Ajouter usager' |
| Annuler résa Sequence Diagram | InteractionDiagram | UseCase 'Annuler résa' |
| Emprunter un exemplaire Sequence Diagram | InteractionDiagram | UseCase 'Emprunter exemplaire' |
| Emprunter un exemplaire d'une oeuvre réservée Sequence Diagram | InteractionDiagram | UseCase "Emprunter un exemplaire d'une oeuvre réservée" |
| Modifier usager Sequence Diagram | InteractionDiagram | UseCase 'Modifier usager' |
| Rendre exemplaire Sequence Diagram | InteractionDiagram | UseCase 'Rendre exemplaire' |
| Rendre un exemplaire en retard Sequence Diagram | InteractionDiagram | UseCase 'Rendre un exemplaire en retard' |
| Réserver Oeuvre Sequence Diagram | InteractionDiagram | UseCase 'Réserver Oeuvre' |
| Supprimer exemplaire Sequence Diagram | InteractionDiagram | UseCase 'Supprimer exemplaire' |
| Supprimer oeuvre Sequence Diagram | InteractionDiagram | UseCase 'Supprimer oeuvre' |
| Supprimer usager Sequence Diagram | InteractionDiagram | UseCase 'Supprimer usager' |
| modifier exemplaire Sequence Diagram | InteractionDiagram | UseCase 'modifier exemplaire' |
| rendre un exemplaire abimé Sequence Diagram | InteractionDiagram | UseCase 'rendre un exemplaire abimé' |
| Emprunt State Machine Diagram | StateDiagram | Class 'Emprunt' |
| Exemplaire State Machine Diagram | StateDiagram | Class 'Exemplaire' |
| Oeuvre State Machine Diagram | StateDiagram | Class 'Oeuvre' |
| Réservation State Machine Diagram | StateDiagram | Class 'Réservation' |
| Usager State Machine Diagram | StateDiagram | Class 'Usager' |
| Emprunter exemplaire Details | UseCaseDescriptionDiagram | (racine) |
| Use Case Diagram1 | UseCaseDiagram | (racine) |

## 3. Diagrammes de séquence (contenu exact, dans l'ordre des numéros)

Format : `n° : émetteur → récepteur : message` ; «create» = message de création ; les gardes sont dans le texte du message.

### Ajouter exemplaire Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Oeuvre`, `«entity» :Exemplaire`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void ajouterExemplaire(String titre, String etat)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen ajouterExemplaire(String titre, String etat)`
- **3** : `«control» :Gestion` → `«entity» :Oeuvre` : `public Oeuvre identification(String titre)`
- **4** : `«control» :Gestion` → `«entity» :Exemplaire` : `«create» public Exemplaire(Oeuvre oeuvre, String etat)`

### Ajouter oeuvre Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Livre`, `«entity» :Magazine`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void ajouterOeuvre(String titre, String auteur, String type)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen ajouterOeuvre(String titre, String auteur, String type)`
- **3** : `«control» :Gestion` → `«entity» :Livre` : `«create» [type = "Livre"] public Livre(String titre, String auteur)`
- **4** : `«control» :Gestion` → `«entity» :Magazine` : `«create» [type = "Magazine"] public Magazine(String titre, String auteur)`

### Ajouter usager Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Usager`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void ajouterUsager(String nom, String prenom, String adresse)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen ajouterUsager(String nom, String prenom, String adresse)`
- **3** : `«control» :Gestion` → `«entity» :Usager` : `«create» public Usager(String nom, String prenom, String adresse)`

### Annuler résa Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Usager`, `«entity» :Oeuvre`, `«entity» :Réservation`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void annulerReservation(String nom, String titre)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen annulerReservation(String nom, String titre)`
- **3** : `«control» :Gestion` → `«entity» :Usager` : `public Usager identification(String nom)`
- **4** : `«control» :Gestion` → `«entity» :Oeuvre` : `public Oeuvre identification(String titre)`
- **5** : `«control» :Gestion` → `«entity» :Réservation` : `public Réservation identification(Usager usager, Oeuvre oeuvre)`
- **6** : `«control» :Gestion` → `«entity» :Réservation` : `public void supprimerReservation()`

### Emprunter un exemplaire Sequence Diagram

Lignes de vie : `«entity» :Emprunt`, `«entity» :Exemplaire`, `«entity» :Oeuvre`, `«entity» :Usager`, `«control» :Gestion`, `«boundary» :IHM`, `Bibliothécaire`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void emprunter(String nom, String titre)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen emprunter(String nom, String titre)`
- **3** : `«control» :Gestion` → `«entity» :Usager` : `public Usager identification(String nom)`
- **4** : `«control» :Gestion` → `«entity» :Oeuvre` : `public Oeuvre identification(String titre)`
- **5** : `«control» :Gestion` → `«entity» :Exemplaire` : `public Exemplaire identification(Oeuvre oeuvre)`
- **6** : `«control» :Gestion` → `«entity» :Emprunt` : `«create» public Emprunt(Usager usager, Oeuvre oeuvre, Exemplaire exemplaire, Date dateJour)`

### Emprunter un exemplaire d'une oeuvre réservée Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Usager`, `«entity» :Oeuvre`, `«entity» :Réservation`, `«entity» :Exemplaire`, `«entity» :Emprunt`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void emprunter(String nom, String titre)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen emprunter(String nom, String titre)`
- **3** : `«control» :Gestion` → `«entity» :Usager` : `public Usager identification(String nom)`
- **4** : `«control» :Gestion` → `«entity» :Oeuvre` : `public Oeuvre identification(String titre)`
- **5** : `«control» :Gestion` → `«entity» :Réservation` : `public Réservation identification(Usager usager, Oeuvre oeuvre)`
- **6** : `«control» :Gestion` → `«entity» :Réservation` : `[réservation existante] public void supprimerReservation()`
- **7** : `«control» :Gestion` → `«entity» :Exemplaire` : `public Exemplaire identification(Oeuvre oeuvre)`
- **8** : `«control» :Gestion` → `«entity» :Emprunt` : `«create» public Emprunt(Usager usager, Oeuvre oeuvre, Exemplaire exemplaire, Date dateJour)`

### Modifier usager Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Usager`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void modifierUsager(String ancienNom, String nom, String prenom, String adresse)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen modifierUsager(String ancienNom, String nom, String prenom, String adresse)`
- **3** : `«control» :Gestion` → `«entity» :Usager` : `public Usager identification(String nom)`
- **4** : `«control» :Gestion` → `«entity» :Usager` : `public void modifierUsager(String nom, String prenom, String adresse)`

### Rendre exemplaire Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Oeuvre`, `«entity» :Exemplaire`, `«entity» :Emprunt`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void rendre(String titre, int id, booléen abime)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen rendre(String titre, int id, booléen abime)`
- **3** : `«control» :Gestion` → `«entity» :Oeuvre` : `public Oeuvre identification(String titre)`
- **4** : `«control» :Gestion` → `«entity» :Exemplaire` : `public Exemplaire identification(Oeuvre oeuvre, int id)`
- **5** : `«control» :Gestion` → `«entity» :Emprunt` : `public Emprunt identification(Exemplaire exemplaire)`
- **6** : `«control» :Gestion` → `«entity» :Emprunt` : `[Today() > dateRetour] public int calculerNbJourRetard()`
- **7** : `«control» :Gestion` → `«entity» :Emprunt` : `[Today() > dateRetour] public void enregistrerNbJourRetard(int nbJourRetard)`
- **8** : `«control» :Gestion` → `«entity» :Exemplaire` : `[abime] public void modifierExemplaire(String etat)`
- **9** : `«control» :Gestion` → `«entity» :Exemplaire` : `[abime] public void supprimerExemplaire()`
- **10** : `«control» :Gestion` → `«entity» :Emprunt` : `public void archiver()`

### Rendre un exemplaire en retard Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Oeuvre`, `«entity» :Exemplaire`, `«entity» :Emprunt`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void rendre(String titre, int id, booléen abime)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen rendre(String titre, int id, booléen abime)`
- **3** : `«control» :Gestion` → `«entity» :Oeuvre` : `public Oeuvre identification(String titre)`
- **4** : `«control» :Gestion` → `«entity» :Exemplaire` : `public Exemplaire identification(Oeuvre oeuvre, int id)`
- **5** : `«control» :Gestion` → `«entity» :Emprunt` : `public Emprunt identification(Exemplaire exemplaire)`
- **6** : `«control» :Gestion` → `«entity» :Emprunt` : `[Today() > dateRetour] public int calculerNbJourRetard()`
- **7** : `«control» :Gestion` → `«entity» :Emprunt` : `public void enregistrerNbJourRetard(int nbJourRetard)`
- **8** : `«control» :Gestion` → `«entity» :Emprunt` : `public void archiver()`

### Réserver Oeuvre Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Usager`, `«entity» :Oeuvre`, `«entity» :Exemplaire`, `«entity» :Réservation`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void reserver(String nom, String titre)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen reserver(String nom, String titre)`
- **3** : `«control» :Gestion` → `«entity» :Usager` : `public Usager identification(String nom)`
- **4** : `«control» :Gestion` → `«entity» :Oeuvre` : `public Oeuvre identification(String titre)`
- **5** : `«control» :Gestion` → `«entity» :Exemplaire` : `public Exemplaire identification(Oeuvre oeuvre)`
- **6** : `«control» :Gestion` → `«entity» :Réservation` : `«create» [exemplaire = null] public Réservation(Usager usager, Oeuvre oeuvre, Date dateJour)`

### Supprimer exemplaire Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Oeuvre`, `«entity» :Exemplaire`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void supprimerExemplaire(String titre, int id)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen supprimerExemplaire(String titre, int id)`
- **3** : `«control» :Gestion` → `«entity» :Oeuvre` : `public Oeuvre identification(String titre)`
- **4** : `«control» :Gestion` → `«entity» :Exemplaire` : `public Exemplaire identification(Oeuvre oeuvre, int id)`
- **5** : `«control» :Gestion` → `«entity» :Exemplaire` : `[exemplaire en rayon] public void supprimerExemplaire()`

### Supprimer oeuvre Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Oeuvre`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void supprimerOeuvre(String titre)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen supprimerOeuvre(String titre)`
- **3** : `«control» :Gestion` → `«entity» :Oeuvre` : `public Oeuvre identification(String titre)`
- **4** : `«control» :Gestion` → `«entity» :Oeuvre` : `[aucun exemplaire emprunté et aucune réservation] public void supprimerOeuvre()`

### Supprimer usager Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Usager`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void supprimerUsager(String nom)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen supprimerUsager(String nom)`
- **3** : `«control» :Gestion` → `«entity» :Usager` : `public Usager identification(String nom)`
- **4** : `«control» :Gestion` → `«entity» :Usager` : `[aucun emprunt en cours] public void supprimerUsager()`

### modifier exemplaire Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Oeuvre`, `«entity» :Exemplaire`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void modifierExemplaire(String titre, int id, String etat)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen modifierExemplaire(String titre, int id, String etat)`
- **3** : `«control» :Gestion` → `«entity» :Oeuvre` : `public Oeuvre identification(String titre)`
- **4** : `«control» :Gestion` → `«entity» :Exemplaire` : `public Exemplaire identification(Oeuvre oeuvre, int id)`
- **5** : `«control» :Gestion` → `«entity» :Exemplaire` : `public void modifierExemplaire(String etat)`

### rendre un exemplaire abimé Sequence Diagram

Lignes de vie : `Bibliothécaire`, `«boundary» :IHM`, `«control» :Gestion`, `«entity» :Oeuvre`, `«entity» :Exemplaire`, `«entity» :Emprunt`

- **1** : `Bibliothécaire` → `«boundary» :IHM` : `public void rendre(String titre, int id, booléen abime)`
- **2** : `«boundary» :IHM` → `«control» :Gestion` : `public booléen rendre(String titre, int id, booléen abime)`
- **3** : `«control» :Gestion` → `«entity» :Oeuvre` : `public Oeuvre identification(String titre)`
- **4** : `«control» :Gestion` → `«entity» :Exemplaire` : `public Exemplaire identification(Oeuvre oeuvre, int id)`
- **5** : `«control» :Gestion` → `«entity» :Emprunt` : `public Emprunt identification(Exemplaire exemplaire)`
- **6** : `«control» :Gestion` → `«entity» :Exemplaire` : `[abime] public void modifierExemplaire(String etat)`
- **7** : `«control» :Gestion` → `«entity» :Exemplaire` : `[abime] public void supprimerExemplaire()`
- **8** : `«control» :Gestion` → `«entity» :Emprunt` : `public void archiver()`

## 4. Diagrammes d'activité

### Ajouter exemplaire Activity Diagram

- (début) → Identifier Oeuvre
- Identifier Oeuvre → Créer Exemplaire(Oeuvre, Etat)
- Créer Exemplaire(Oeuvre, Etat) → (fin)

### Ajouter oeuvre Activity Diagram

- (début) → Créer Oeuvre(Titre, Auteur)
- Créer Oeuvre(Titre, Auteur) → (fin)

### Ajouter usager Activity Diagram

- (début) → Créer Usager (Nom, Prenom, Adresse)
- Créer Usager (Nom, Prenom, Adresse) → (fin)

### Annuler résa Activity Diagram

- (début) → (fourche)
- (fourche) → Identifier Usager
- (fourche) → Identifier Oeuvre
- Identifier Oeuvre → (jointure)
- Identifier Usager → (jointure)
- (jointure) → Identifier Réservation
- Identifier Réservation → Supprimer Réservation (Usager, Oeuvre, Réservation)
- Supprimer Réservation (Usager, Oeuvre, Réservation) → (fin)

### Emprunter exemplaire Activity Diagram

- (début) → (fourche)
- (fourche) → Identifier oeuvre
- (fourche) → Identifier l'usager
- Identifier oeuvre → Identifier exemplaire  **[[Oeuvre identifiée]]**
- Identifier l'usager → (jointure)  **[[Usager identifié]]**
- Identifier exemplaire → (jointure)  **[[Exemplaire identifié]]**
- (jointure) → Créer un emprunt (usager, oeuvre, exemplaire, dateJour)
- Créer un emprunt (usager, oeuvre, exemplaire, dateJour) → (fin)

### Emprunter un exemplaire d'une oeuvre réservée Activity Diagram

- (début) → Identifier Réservation(Usager, Oeuvre, DateJour)
- Identifier Réservation(Usager, Oeuvre, DateJour) → Supprimer Réservation
- Supprimer Réservation → (fin)

### Modifier usager Activity Diagram

- (début) → Identifier Usager
- Identifier Usager → Modifier Usager
- Modifier Usager → (fin)

### Rendre un exemplaire Activity Diagram

- (début) → Identifier un emprunt
- Identifier un emprunt → ◇ Today() > dateRetour
- ◇ Today() > dateRetour → [activité appelée] Rendre un exemplaire en retard  **[Oui]**
- ◇ Today() > dateRetour → ◇ Livre abimé  **[Non]**
- [activité appelée] Rendre un exemplaire en retard → ◇ Livre abimé
- ◇ Livre abimé → [activité appelée] Rendre un exemplaire abimé  **[Oui]**
- ◇ Livre abimé → Archiver l'emprunt (usager, oeuvre, exemplaire, dateJour)  **[Non]**
- [activité appelée] Rendre un exemplaire abimé → Archiver l'emprunt (usager, oeuvre, exemplaire, dateJour)
- Archiver l'emprunt (usager, oeuvre, exemplaire, dateJour) → (fin)

### Rendre un exemplaire abimé Activity Diagram

- (début) → Mettre à jour l'état de l'exemplaire à "mauvais état"
- Mettre à jour l'état de l'exemplaire à "mauvais état" → Suppression de l'exemplaire
- Suppression de l'exemplaire → (fin)

### Rendre un exemplaire en retard Activity Diagram

- (début) → Calculer NbJourRetard = Today() - DateRetour
- Calculer NbJourRetard = Today() - DateRetour → Enregistrer NbJourRetard dans l'emprunt
- Enregistrer NbJourRetard dans l'emprunt → (fin)

### Reserver Oeuvre Activity Diagram

- (début) → (fourche)
- (fourche) → Identifier l'usager
- (fourche) → Identifier oeuvre
- Identifier l'usager → (jointure)  **[[Usager identifié]]**
- Identifier oeuvre → (jointure)  **[[Oeuvre identifée]]**
- (jointure) → Créer réservation (usager, oeuvre, dateJour)
- Créer réservation (usager, oeuvre, dateJour) → (fin)

### Supprimer exemplaire Activity Diagram

- (début) → Identifier Oeuvre
- Identifier Oeuvre → Identifier Exemplaire
- Identifier Exemplaire → Supprimer Exemplaire(Titre,Etat)
- Supprimer Exemplaire(Titre,Etat) → (fin)

### Supprimer oeuvre Activity Diagram

- (début) → Identifier Oeuvre
- Identifier Oeuvre → Supprimer Oeuvre(Titre, Auteur)
- Supprimer Oeuvre(Titre, Auteur) → (fin)

### Supprimer usager Activity Diagram

- (début) → Identifier Usager
- Identifier Usager → Supprimer Usager
- Supprimer Usager → (fin)

### modifier exemplaire Activity Diagram

- (début) → Identifier Oeuvre
- Identifier Oeuvre → Identifier Exemplaire
- Identifier Exemplaire → Modifier Exemplaire(Etat)
- Modifier Exemplaire(Etat) → (fin)

## 5. Diagrammes d'états-transitions

### Emprunt State Machine Diagram

États : `En cours`, `En retard`, `Archivé`

- (initial) → En cours : `Emprunt(usager, oeuvre, exemplaire, dateJour)`
- En cours → En retard : `[Today() > dateRetour]`
- En cours → Archivé : `Retour / archiver()`
- En retard → Archivé : `Retour / enregistrerNbJourRetard(nbJourRetard), archiver()`
- Archivé → (final) : `Suppression de l'usager`

### Exemplaire State Machine Diagram

États : `En rayon`, `Emprunté`

- (initial) → En rayon : ``
- En rayon → Emprunté : `Emprunt`
- Emprunté → En rayon : `Retour [Non abîmé]`
- Emprunté → (final) : `Retour [Abîmé] / supprimerExemplaire()`
- En rayon → (final) : `supprimerExemplaire()`

### Oeuvre State Machine Diagram

États : `Disponible`, `Réservée`

- (initial) → Disponible : `/ nbRésa <- 0`
- Disponible → Réservée : `Réservation / nbRésa++`
- Réservée → Disponible : `Annulation, Emprunt réservé / nbRésa--` — garde : `[nbRésa=1]`
- Réservée → Réservée : `Réservation / nbRésa++`
- Réservée → Réservée : `Annulation, Emprunt réservé / nbRésa--` — garde : `[nbRésa>1]`
- Disponible → (final) : `supprimerOeuvre() [aucun exemplaire emprunté]`

### Réservation State Machine Diagram

États : `En attente`

- (initial) → En attente : `Réservation(usager, oeuvre, dateJour)`
- En attente → (final) : `Annulation / supprimerReservation()`
- En attente → (final) : `Emprunt de l'oeuvre / supprimerReservation()`
- En attente → (final) : `Suppression de l'usager / supprimerReservation()`

### Usager State Machine Diagram

États : `Sans emprunt`, `Avec emprunt(s)`

- (initial) → Sans emprunt : `/ nbEmprunts <- 0`
- Sans emprunt → Avec emprunt(s) : `Emprunt / nbEmprunts++`
- Avec emprunt(s) → Sans emprunt : `Retour [nbEmprunts = 1] / nbEmprunts--`
- Avec emprunt(s) → Avec emprunt(s) : `Emprunt / nbEmprunts++`
- Avec emprunt(s) → Avec emprunt(s) : `Retour [nbEmprunts > 1] / nbEmprunts--`
- Sans emprunt → (final) : `supprimerUsager()`

