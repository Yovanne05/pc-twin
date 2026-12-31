# ADR-0008 : analyses de configuration et alertes

Statut : accepté · 2026-12-31 · complète l'ADR-0002 et l'ADR-0005

## Contexte

L'app doit repérer un PC mal réglé (écran, RAM, Resizable BAR), un refroidissement qui se dégrade, et prévenir en cas de surchauffe. Ces informations ne viennent pas des capteurs.

## Options

1. **Le service lit tout** : un seul endroit, mais plus de code avec tous les droits, et il ne voit pas l'écran de l'utilisateur.
2. **L'app lit la configuration elle-même** : aucune de ces questions ne demande les droits administrateur.

## Décision

Option 2. Le service ne change pas.

- **Écran** : fréquence actuelle et maximale à la même résolution, demandées à Windows.
- **RAM** : vitesse réelle (WMI) comparée à celle prévue. Sans XMP, la carte mère n'annonce souvent que la vitesse de base : on lit alors la vitesse dans la référence de la barrette.
- **Resizable BAR** : demandé au pilote NVIDIA, à partir des RTX 30.
- **Dégradation** : moyenne des 7 derniers jours comparée à celle d'il y a 30 à 90 jours, par tranche de 10 % de charge, au-dessus de 30 %. Il faut 2 heures communes. Seuil : 8 °C.
- **Alerte** : après 30 secondes de surchauffe, puis un rappel toutes les 10 minutes au plus. Activée par défaut, réglage dans `%LOCALAPPDATA%\PcTwin`, donc sans autorisation Windows.
- **Une information inconnue ne crée jamais de problème.** Un mauvais réglage est un « Conseil », pas une alerte.

## Conséquences

- ✅ Aucun nouveau droit et aucun nouveau canal vers le service.
- ⚠️ Pas d'alerte quand l'app est fermée : un service Windows ne peut pas afficher de notification.
- ⚠️ Windows masque souvent les notifications en plein écran. L'app joue alors un son.
- ⚠️ Une pièce plus chaude qu'avant peut ressembler à une dégradation : le conseil le dit.
- ⚠️ Resizable BAR n'est pas vérifié sur AMD et Intel. Certaines références de RAM ne donnent pas la vitesse.
