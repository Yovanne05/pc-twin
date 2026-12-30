# ADR-0002 : isolement du service administrateur

Statut : accepté · 2026-12-30 · complété par l'ADR-0005 (réglages) et l'ADR-0007 (mises à jour)

## Contexte

Lire tous les capteurs demande les droits administrateur. Une interface web n'a aucune raison de les avoir : une faille dedans donnerait accès à tout le PC.

## Options

1. **Tout en administrateur** : simple, mais l'interface a tous les droits.
2. **API HTTP locale** : n'importe quel programme, et sous conditions n'importe quel site ouvert, peut essayer de l'appeler.
3. **Service séparé + named pipe** : Windows contrôle lui-même qui se connecte.

## Décision

Option 3. Le pipe est à **sens unique** : le service écrit, l'app lit. Il n'existe aucun moyen de lui envoyer un ordre.

- Lecture réservée à l'utilisateur connecté au PC ; accès par le réseau refusé.
- Le service refuse de démarrer si un autre programme a déjà pris le nom du pipe.
- L'app contrôle chaque message (taille, version, bornes) et n'accepte pas que le service agisse en son nom.

## Conséquences

- ✅ Aujourd'hui, une app compromise ne peut rien faire faire au service.
- ⚠️ Un programme lancé avant le service peut prendre le nom du pipe et envoyer de fausses mesures. Impact limité à l'affichage ; à traiter avant les réparations.
- ⚠️ Un seul client à la fois : un autre programme de la session peut occuper la place.
- 🔧 Les réparations demanderont un **deuxième canal** et un nouvel ADR : liste fermée d'actions, jamais une commande libre, vérification de l'appelant, annulation possible.
