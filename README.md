# Larron

Jeu mobile fait avec Unity par une équipe d'une dizaine de personnes, en troisième année à GTech (février à avril 2026).

On joue Larron, un raton laveur qui sème la pagaille dans un village médiéval. Plus on fait de bêtises, plus la barre de chaos monte. Si on se fait attraper, on finit en prison et il faut s'échapper.

## Ma partie

J'ai travaillé sur l'IA des civils et des gardes.

Les civils se promènent, s'arrêtent pour discuter entre eux et font la queue chez les marchands. Quand Larron se fait repérer, certains se mettent à le poursuivre. Les gardes patrouillent, regardent autour d'eux et essaient de l'attraper.

Tout repose sur une machine à états hiérarchique (HFSM) commune à l'équipe. J'ai écrit les comportements des civils et des gardes par-dessus, puis Diego en a repris une partie pour les relier au reste du jeu.

J'ai aussi fait un petit script qui change le matériau d'un personnage selon son état.

Le code est dans `Assets/_Scripts/_Entity/_IA/HFSM`, surtout `CivilBrain.cs`, `GardeBrain.cs` et `CivilBuyQueueZone.cs`.

## À propos de ce dépôt

Il contient seulement le code. Les modèles, les textures, les sons et les scènes ont été enlevés, parce qu'une partie vient de packs externes que je ne peux pas republier. Le jeu ne peut donc pas être lancé depuis ce dépôt.

Il a été fait avec Unity 6000.1.17f1, pour téléphone.
