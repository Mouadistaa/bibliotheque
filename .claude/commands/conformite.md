---
description: Audit de conformité du code au .vpp (via SPEC.md), sans rien modifier
argument-hint: [cas d'utilisation, classe, fichier, ou vide pour tout]
---

Fais un **audit de conformité en lecture seule** du code par rapport à `docs/conception/SPEC.md`. Périmètre : **$ARGUMENTS** (tout le projet si vide).

Commence par régénérer `SPEC.md` (CLAUDE.md §2). Puis vérifie, pour le périmètre demandé :

1. **Diagramme de classes → `src/Bibliotheque.Entites`**
   - Chaque classe existe : `abstract` si `{abstract}`, héritage pour les généralisations.
   - Chaque attribut a sa propriété : même nom en PascalCase sans accent, même type ; propriété calculée si l'attribut est dérivé ; statique si `{static}`.
   - Chaque opération a sa méthode : mêmes paramètres, même ordre, même type de retour. Les `identification` sont des méthodes d'extension de `Identifications.cs`.
   - Chaque association a ses deux côtés, avec la bonne multiplicité.
   - **Aucun membre métier en trop.** `EstSupprime`, `Statut` et les clés `…Id` sont admis, ainsi que les éléments listés dans `ECARTS.md`.
2. **Diagrammes de séquence → `Gestion.*.cs` et `IHM.*.cs`**
   - Pour chacun des diagrammes, trouve la méthode correspondante.
   - Vérifie chaque message 3, 4, 5… : présent, dans l'ordre, avec le bon numéro en commentaire, sa garde traduite en `if`, «create» traduit en `new`.
   - Aucun appel métier qui ne soit pas un message du diagramme, hors contrôles autorisés (`ECARTS.md` E3).
3. **Machines à états → `enum` et `Statut`**
   - Chaque état a sa valeur d'enum, sans état en trop.
   - Chaque transition correspond à un message ou à un changement d'attribut dans le code.
4. **Cas d'utilisation → pages Blazor** : chaque cas du diagramme a son bouton, dans la page de son paquetage.
5. **Tests** : au moins un test par diagramme de séquence, avec les gardes testées.

Rends un tableau `Élément du .vpp | Code (fichier:ligne) | Statut (OK / ÉCART / MANQUANT / EN TROP) | Détail`. Termine par la liste des corrections proposées. **Ne modifie aucun fichier**, sauf si l'utilisateur te le demande ensuite.
