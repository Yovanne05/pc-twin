# PC Twin

Avant toute décision technique, appliquer les standards du coffre IA Memory (`30 Standards/Mes standards.md`).
Les ADR de ce dépôt (`docs/adr/`) priment sur ces standards.

## Contexte

- Application Windows : jumeau 3D du PC, mesures en direct, détection de problèmes. Usage personnel.
- Données sensibles : un export de diagnostic peut contenir des numéros de série et le nom d'utilisateur. Jamais dans Git, les tests ou les logs.
- Architecture et chemin d'une mesure : `docs/architecture.md`.

## Commandes

```bash
.\start.ps1                                         # compile et lance tout (PowerShell)
dotnet build PcTwin.slnx
dotnet test --solution PcTwin.slnx
dotnet format PcTwin.slnx
pnpm --dir web check                                # lint, types, tests, build
dotnet run --project src/PcTwin.Service -- probe    # rapport des capteurs
.\scripts\build-installer.ps1                       # installateur (Inno Setup 6)
```

## Conventions

- Code et commits en anglais, Conventional Commits. Docs et textes affichés en français.
- JSON : champs en camelCase, enums en UPPER_SNAKE_CASE, champs inconnus refusés.
- Changer un message (`TwinState`, `SettingsState`, `UpdateState`, `TemperatureHistory`, `HealthState`, `GamesState`, `FixState`) = changer le C#, le `*.dto.ts` et le JSON de `tests/fixtures/` ensemble.
- Une règle d'analyse renvoie un code et des valeurs ; le texte affiché vit dans `web/`. Seule exception : les notifications Windows (`HeatAlerter`).
- Une feature garde le même nom de dossier dans chaque projet, le web et les tests (ADR-0006).
- Travailler sur `dev`. `main` = versions livrées, seulement par pull request (ADR-0003, étapes dans `README.md`).

## Interdits

- Ne pas pousser ni commiter directement sur `main`.
- Ne pas donner de droits administrateur à `PcTwin.App`.
- Ne pas ajouter d'entrée au service sans suivre l'ADR-0002 et l'ADR-0005.
- Ne pas ajouter de paramètre à la commande `update`, ni utiliser le réseau dans le service (ADR-0007).
- Ne pas ajouter de réparation sans suivre l'ADR-0010 : sans droit administrateur, et annulable ou confirmée.
- Ne pas écrire dans `C:\ProgramData\PcTwin` depuis `PcTwin.App`.
- Ne pas modifier une migration SQLite déjà livrée : en ajouter une dans `HistoryDatabase`.
- Ne pas dessiner la 3D en continu : `requestRender()` seulement quand quelque chose change.
- Pas de package dans `Core`.
