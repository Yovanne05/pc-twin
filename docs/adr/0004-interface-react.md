# ADR-0004 : interface en React

Statut : accepté · 2026-12-30 · remplace le choix de Vue dans l'ADR-0001

## Contexte

L'interface était en Vue 3. L'app va recevoir plusieurs écrans (réglages, bilan du mois), et le développeur préfère continuer en React, qui est aussi la référence front de son coffre.

## Options

1. **Garder Vue** : rien à réécrire, mais tous les futurs écrans dans un framework moins souhaité.
2. **React** : à migrer maintenant, tant que l'interface est petite.

## Décision

Option 2 : React 19, TypeScript strict, Vite, CSS Modules.

- Ce qui ne dépend pas du framework n'a pas changé : moteur 3D (`twinScene.ts`), schémas zod, mise en forme des mesures.
- Pas de routeur, de store global ni de bibliothèque de composants : deux écrans et un état ne le demandent pas. À revoir si le besoin arrive.

## Conséquences

- ✅ Une seule façon d'écrire l'interface, sans période mixte Vue et React.
- ⚠️ La scène 3D vit hors de React : `TwinSceneView` est le seul composant qui la touche.
- 🔧 Écarts aux standards du coffre : pas de TanStack Query (les données arrivent par messages, pas par requêtes), pas de shadcn/ui, et pas de `eslint-plugin-jsx-a11y`, qui ne gère pas encore ESLint 10.
