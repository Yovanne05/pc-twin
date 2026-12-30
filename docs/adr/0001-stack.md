# ADR-0001 : choix de la stack

Statut : accepté · 2026-12-30 · interface Vue remplacée par React (ADR-0004)

## Contexte

L'app affiche un PC en 3D avec ses mesures. Un navigateur ne peut pas lire les capteurs : il faut une application de bureau, sous Windows.

## Options

1. **C# + WPF + WebView2, interface Vue** : un seul langage côté système, celui de la bibliothèque de capteurs.
2. **Tauri + programme C# à côté** : ajoute Rust sans rien apporter ici.
3. **Electron + programme C# à côté** : embarque un navigateur complet, plus lourd en mémoire, gênant pour un outil de mesure.

## Décision

Option 1, avec .NET 10 (LTS), LibreHardwareMonitorLib pour les capteurs, Vue 3 et Three.js pour l'interface.

## Conséquences

- ✅ L'interface se développe seule dans un navigateur, avec des données de démonstration.
- ⚠️ Windows seulement.
- ⚠️ LibreHardwareMonitorLib est sous licence MPL-2.0 : si on modifie ses fichiers et qu'on distribue l'app, ces fichiers modifiés doivent être publiés.
- ⚠️ Le pilote PawnIO est à installer à part. Sa cohabitation avec l'anti-triche de Valorant reste à tester.
- 🔧 Écart aux standards du coffre : pas de PostgreSQL. L'historique, quand il arrivera, ira dans SQLite.
