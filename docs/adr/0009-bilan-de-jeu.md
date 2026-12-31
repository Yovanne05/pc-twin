# ADR-0009 : bilan de jeu et images par seconde

Statut : accepté · 2026-12-31 · complète l'ADR-0002 et l'ADR-0005

## Contexte

L'app doit dire comment un jeu a tourné, ce qui le limite, et quelle pièce changer. Les mesures ne suffisent pas : il manque les images par seconde.

## Options

1. **S'injecter dans le jeu**, comme RTSS : marche partout, mais les anti-triches peuvent bannir le joueur.
2. **Lancer PresentMon** : très complet, mais un programme de plus à livrer, à mettre à jour et à lancer en administrateur.
3. **Écouter le suivi de Windows (ETW)** nous-mêmes : la source de PresentMon, réduite à « une image vient d'être affichée ».

## Décision

Option 3, dans le service, car Windows demande les droits administrateur.

- Le service n'envoie que des nombres : programme, images par seconde, image la plus lente. Il ne reçoit rien de plus de l'app.
- Réglage `frame-rate`, **désactivé par défaut**, changé avec l'autorisation de Windows. L'écoute s'arrête quand l'app se ferme.
- L'app reconnaît un jeu : plein écran et carte graphique à plus de 40 % pendant 30 secondes. Une partie de moins de 5 minutes n'est pas gardée.
- **Ce qui limite** : écran déjà au maximum, sinon carte graphique à 95 %, sinon un cœur du processeur à 85 %. Sinon, l'app dit qu'elle ne sait pas.
- **Conseil d'achat** : au moins 5 parties de 10 minutes, et 60 % d'entre elles qui pointent la même pièce.
- Les 300 dernières parties sont dans `%LOCALAPPDATA%\PcTwin\games.json`. Le nom des jeux ne quitte pas le PC.

## Conséquences

- ✅ Rien n'est injecté dans le jeu, et sa mémoire n'est pas lue.
- ⚠️ DirectX seulement : pas d'images par seconde en Vulkan ou OpenGL. Le reste du bilan marche.
- ⚠️ Aucune garantie sur les anti-triches : le réglage le dit.
- ⚠️ Avec la génération d'images, les images ajoutées peuvent être comptées.
- ⚠️ Une vidéo ou un logiciel 3D en plein écran peut ressembler à un jeu.
- ⚠️ PC Twin doit être ouvert pendant la partie.
