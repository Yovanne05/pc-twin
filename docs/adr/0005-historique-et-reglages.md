# ADR-0005 : historique, réglages et installateur

Statut : accepté · 2026-12-30 · complète l'ADR-0002

## Contexte

On veut enregistrer les mesures dès l'allumage du PC, pouvoir activer ou couper cette fonction depuis l'app, et installer le tout avec un exe. Or l'app n'a volontairement aucun moyen de donner un ordre au service administrateur (ADR-0002).

## Options pour changer un réglage

1. **Commande administrateur ponctuelle** : l'app lance `PcTwin.Service.exe set history on`, et Windows demande l'autorisation.
2. **Deuxième canal vers le service** : pas d'autorisation à valider, mais une app compromise pourrait s'en servir, et la porte reste ouverte en permanence.

## Décision

Option 1.

- **Réglages** : `C:\ProgramData\PcTwin\settings.json`. Seul un administrateur peut écrire dans ce dossier. Le service refuse un dossier créé par quelqu'un d'autre, et relit le fichier toutes les 5 secondes.
- **Commande** : liste fermée (`SetSettingCommand`), écrite et relue par le même code.
- **Page web** : une seule demande possible, `SET_SETTING`, vérifiée par l'app avant tout.
- **Historique** : SQLite, une ligne par minute et par mesure utile (min, moyenne, max), 12 mois. L'app le lit sans droit d'écriture.
- **Installateur** : Inno Setup. Le service va dans `Program Files`, pour qu'aucun programme normal ne puisse remplacer un fichier lancé avec tous les droits.
- Toute fonction est **coupée par défaut**. Sans app ouverte ni historique actif, le service n'ouvre pas les capteurs.

## Conséquences

- ✅ Le service ne reçoit toujours rien de l'app : le pipe reste à sens unique.
- ⚠️ Une autorisation Windows à chaque changement de réglage. À revoir si une fonction agit souvent.
- ⚠️ Pas de WAL pour SQLite : l'app ne pourrait plus lire sans droit d'écriture sur le dossier.
- ⚠️ L'installateur n'est pas signé : Windows peut afficher un avertissement.
- 🔧 Les réparations demandent toujours leur propre ADR.
