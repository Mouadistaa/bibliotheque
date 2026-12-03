---
description: Régénère SPEC.md depuis le .vpp et explique ce qui a changé
---

1. Lance `python tools/vpp_spec.py docs/conception/Bibliotheque.vpp > docs/conception/SPEC.md` (sous Windows : `py` au lieu de `python`).
2. `git diff docs/conception/SPEC.md` :
   - aucun changement : dis-le en une ligne ;
   - sinon : résume les changements de conception (classes, messages, gardes, états), puis liste les fichiers de code et les tests à adapter. Indique aussi si `docs/conception/ECARTS.md` doit être mis à jour.
3. Ne modifie pas le code dans cette commande : propose seulement.
