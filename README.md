# TP-compétences_modulaire_PAUL_VANDEVELDE

## Présentation
Dans le cadre de ce TP, l'objectif est de créer une Hotbar permettant au joueur de lancer des sorts (Spells), tout en améliorant l'utilisation des ScriptableObject afin de faciliter la création et l'ajout de nouveaux sorts.

Le projet a également pour objectif d'intégrer DOTween pour améliorer les animations et les effets visuels, ainsi que de mettre en place un système permettant de récupérer et de gérer facilement les ScriptableObject directement depuis un dossier dédié dans le projet.

Le projet met en scène deux types de personnages :
- Le joueur : il peut sélectionner et lancer différents sorts depuis sa Hotbar afin d'attaquer l'ennemi.
- L'ennemi : il ne possède aucun comportement offensif et n'attaque pas le joueur. Il subit uniquement les attaques et les dégâts infligés par les sorts lancés par le joueur.

## Organisation
Game scene : Asset > Scenes > Game
ScriptableObject Data_Spell : Asset > Resources > Spell

## Fonctionnalités
Création d'un système de lancement automatique de sorts à l'aide de ScriptableObject.

Le ScriptableObject, nommé Data_Spell, permet de définir les paramètres du sort :
- Son nom et sa description.
- Son icône.
- Ses dégâts.
- Son temps de recharge (cooldown) avant de pouvoir être relancé.
- La durée de vie du projectile.
- Le type de projectile.
- Sa vitesse de déplacement.
- Son effet lors de l'impact.

Chaque sort inflige des dégâts à l'ennemi et déclenche des effets visuels supplémentaires sur les ennemis possédant le tag Tag_Ennemi.

Lorsque l'ennemi atteint 0 PV, il meurt et une animation de mort se déclenche.

Après 5 secondes, l'ennemi revient automatiquement à la vie avec sa barre de vie réinitialisée à 100 %.

## Installation
Unity6 6000.3.18f1

## Assets externe
- DOTween : https://assetstore.unity.com/packages/tools/animation/dotween-hotween-v2-27676
- Kaykit : https://kaylousberg.itch.io/kaykit-adventurers et https://kaylousberg.itch.io/kaykit-character-animations
- Matthew Guz : https://marketplace.unity.com/packages/vfx/particles/spells/magic-effects-free-247933 et https://assetstore.unity.com/packages/vfx/particles/hit-effects-free-284613
