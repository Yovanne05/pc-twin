# ADR-0007 : mises à jour depuis l'app

Statut : accepté · 2026-12-30 · complète l'ADR-0002 et l'ADR-0005

## Contexte

Réinstaller à la main à chaque version est pénible. Mais une mise à jour remplace un service qui a tous les droits : c'est le meilleur endroit pour glisser un programme piégé. Le dépôt est public, donc les releases se téléchargent sans mot de passe.

## Options

1. **L'app télécharge, puis lance l'installateur en administrateur** : simple, mais un autre programme peut remplacer le fichier entre les deux.
2. **Le service se met à jour seul** : aucun clic, mais un programme avec tous les droits utiliserait le réseau en permanence.
3. **Commande administrateur ponctuelle** : l'app lance `PcTwin.Service.exe update`, qui fait tout lui-même.
4. **Velopack** : outil tout fait, mais sa documentation se contredit sur `Program Files`, et rien n'est dit sur la mise à jour d'un service.

## Décision

Option 3.

- L'app demande à GitHub la dernière version, à l'ouverture puis une fois par jour. Elle n'envoie rien sur le PC ni sur l'utilisateur.
- Au clic, Windows demande l'autorisation. La commande `update` ne prend **aucun paramètre** : l'adresse du dépôt est écrite dans le code.
- Elle télécharge l'installateur dans un dossier réservé aux administrateurs, compare son empreinte SHA-256 à celle publiée par GitHub, et refuse une version égale ou plus ancienne.
- L'installateur attend que l'app se ferme, remplace les fichiers, puis rouvre l'app **sans** droits administrateur, en passant par l'Explorateur.

## Conséquences

- ✅ Le service qui tourne en permanence n'utilise toujours pas le réseau.
- ⚠️ La confiance repose sur le compte GitHub : quelqu'un qui peut publier une release peut installer un programme sur le PC. D'où la double authentification et la protection de `main`.
- ⚠️ Le dernier installateur (environ 75 Mo) reste dans `C:\ProgramData\PcTwin\updates` jusqu'à la mise à jour suivante.
- 🔧 Un certificat de signature, payant, supprimerait l'avertissement de Windows et permettrait un contrôle indépendant de GitHub.
