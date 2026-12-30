# ADR-0003 : branches et releases

Statut : accepté · 2026-12-30

## Contexte

Un seul développeur. Il faut une branche où travailler librement, et une autre qui correspond toujours à une version livrée.

## Options

1. **Trunk-based** (standard du coffre) : tout va dans `main`, un tag marque les versions. `main` contient alors du travail pas encore livré.
2. **`dev` + `main`** : on développe sur `dev`, `main` ne reçoit que les versions livrées.
3. **Git Flow complet** : ajoute des branches `release/…`, inutiles avec une seule version en service.

## Décision

Option 2.

- `dev` : travail quotidien, push direct autorisé. Branche courte `feat/…` seulement pour un essai risqué.
- `main` : seulement par pull request, depuis `dev` ou `fix/…` (correctif urgent). Fusion par **merge commit**.
- Chaque fusion dans `main` publie une release : contrôles, tag `vX.Y.Z`, installateur, notes tirées des commits.
- La version (SemVer) est écrite à un seul endroit : `Directory.Build.props`. La CI refuse une pull request vers `main` si cette version est déjà livrée.

## Conséquences

- ✅ `main` et la dernière release contiennent le même code.
- ⚠️ Après un correctif urgent, il faut ramener `main` dans `dev`, sinon il disparaît de la version suivante ou crée un conflit.
- ⚠️ GitHub ne protège pas les branches d'un dépôt privé gratuit. Seul un hook local bloque le push depuis `main`, et il se contourne.
- ⚠️ Les fichiers livrés ne sont pas signés : Windows SmartScreen peut afficher un avertissement.
- 🔧 Écart aux standards du coffre : ni trunk-based, ni squash merge vers `main`.
