# ADR-0006 : organisation du code

Statut : accepté · 2026-12-30 · précise l'ADR-0001

## Contexte

Le code était éparpillé. Les règles métier se trouvaient dans trois projets (`Contracts`, `Core`, `Storage`), l'historique changeait de nom d'un projet à l'autre, et les fichiers web étaient à plat dans chaque feature.

## Options

1. **Clean Architecture complète** (Domain, Application, Infrastructure, Web) : la référence du coffre pour les gros projets, mais la couche Application serait presque vide ici.
2. **Un cœur, une infrastructure, deux programmes**, rangés par feature.

## Décision

Option 2.

- `Core` : modèles et règles, sans package ni accès au disque ou au réseau.
- `Infrastructure` : fichiers, SQLite et format du pipe, partagés par les deux programmes.
- `Service` et `App` : les deux programmes. Ils assemblent les dépendances dans `Program.cs` et `App.xaml.cs`.
- **Un même nom partout** : `History`, `Settings`, `Hardware` désignent la même feature dans chaque projet et dans les tests.
- **Web** : `dtos → mappers → models → hooks → components` dans chaque feature. Un dossier n'existe que s'il sert.
- Pas d'interface pour une classe qui n'a qu'une version, sauf pour la remplacer en test (capteurs, demande d'autorisation Windows).

## Conséquences

- ✅ Le compilateur empêche `Core` de dépendre du reste, et ESLint bloque les imports interdits entre dossiers web.
- ⚠️ Le service charge aussi les règles d'analyse, dont il ne se sert pas encore.
- 🔧 Écart au coffre : les tests web restent à côté du fichier testé, pas dans un dossier `test/` miroir.
