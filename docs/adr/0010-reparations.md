# ADR-0010 : réparations depuis l'app

Statut : accepté · 2026-12-31 · complète l'ADR-0002

## Contexte

L'app sait dire ce qui ne va pas. Certains réglages se corrigent en un clic, mais une réparation ratée est pire que le problème.

## Options

1. **Réparer depuis le service** : tout est possible, mais le programme qui a tous les droits recevrait de nouveaux ordres.
2. **Réparer depuis l'app** : seulement ce qu'un utilisateur normal a le droit de faire.

## Décision

Option 2. **Aucun droit administrateur, aucun nouvel ordre pour le service.** La page envoie le nom d'une réparation connue, jamais un chemin ni une valeur.

| Réparation | Retour en arrière |
|---|---|
| Fréquence maximale de l'écran | automatique après 15 secondes sans réponse, ou si l'app se ferme. Le réglage n'est enregistré qu'après confirmation |
| Mode équilibré à la place d'économie d'énergie | bouton, remet le mode d'avant |
| Fichiers temporaires de plus de 7 jours | **impossible** : l'app demande avant |
| Programme au démarrage | l'interrupteur, avec la même marque que le Gestionnaire des tâches |

- Le nettoyage ne touche que le dossier temporaire de l'utilisateur, ne suit aucun lien et laisse les fichiers ouverts.
- Un programme au démarrage installé pour tout le PC se change dans Windows : l'app ouvre la bonne page.
- Le reste (BIOS, pilotes, câbles) reste un conseil.

## Conséquences

- ✅ Une faille dans la page ne donne accès à rien de plus que ces actions.
- ⚠️ Le retour en arrière est oublié quand l'app se ferme.
- ⚠️ Les tâches planifiées et les applications du Microsoft Store n'apparaissent pas dans la liste de démarrage.
