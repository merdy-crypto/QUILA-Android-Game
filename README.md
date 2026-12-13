# AQUILA — Projet Unity 6 / Android (Phase 3)

AQUILA est un prototype RTS 3D mobile jouable à faire évoluer. Il combine défense contre des vagues, recrutement d'unités, déploiement d'escouades et siège de la forteresse adverse.

## Contenu de cette version
- Deux bases avec cœur, segments de murailles, soldats et vagues ennemies.
- Recrutement individuel et par escouades.
- Réserve militaire et déploiement progressif avec ordre ASSAUT.
- Ordre RETRAITE.
- Formations de réserve : ligne, phalange, colonne et coin.
- Tours défensives automatiques pour les deux camps.
- Revenus passifs : 15 pièces d'or toutes les 5 secondes.
- Classes historiques et fantasy : légionnaire, archer, assassin, pyromancien, lancier, cavalier, prétorien, baliste, fauconnier, éléphant de guerre, nécromancien, gardien impérial et invocateur.
- Conditions de victoire et de défaite.

## Installation
1. Installer Unity Hub sur un ordinateur.
2. Installer Unity 6 avec **Android Build Support**, Android SDK & NDK Tools et OpenJDK.
3. Créer un projet **3D (URP)**.
4. Copier le dossier `Assets/AQUILA` de cette archive dans le dossier `Assets` du projet.
5. Dans la scène, créer un GameObject vide nommé `AQUILA_Game`.
6. Ajouter le composant `AquilaGameBootstrap`.
7. Vérifier dans Player Settings que l'orientation est Landscape et que le système d'entrée utilisé est compatible avec l'UI classique.
8. Lancer Play pour tester dans l'éditeur.

## Commandes disponibles
- Boutons de recrutement : légionnaire, assassin, pyromancien, escouades, archers, fauconnier, éléphant et gardien.
- **ASSAUT** : envoie progressivement les unités en réserve.
- **RETRAITE** : ordonne le repli des unités déployées.
- **PAUSE** : suspend les décisions de combat.
- Formations : phalange, colonne, ligne et coin.

## Générer un APK
Dans Unity : `File > Build Profiles > Android > Switch Platform > Build`.
Pour une première installation sur un téléphone, utiliser un APK de test. La publication Play Store demandera une configuration de signature et un AAB.

## Limites honnêtes
Cette archive est un projet source et non un APK compilé. Elle n'a pas été exécutée dans Unity dans cet environnement. Les unités utilisent encore des primitives 3D ; il faut encore ajouter des modèles, animations, sons, VFX, navigation de terrain robuste, sauvegardes, équilibrage, tests de performance et tests sur téléphone. Les tours utilisent une recherche de cible simple adaptée au prototype, à optimiser pour de grandes armées.
