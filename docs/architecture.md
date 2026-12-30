# Architecture

```mermaid
flowchart LR
  S["PcTwin.Service<br/>administrateur<br/>lit les capteurs"] -- "named pipe, sens unique" --> A["PcTwin.App<br/>utilisateur normal<br/>analyse les mesures"]
  A -- "messages WebView2" --> W["web<br/>React + Three.js<br/>affiche"]
  W -. "SET_SETTING, seule demande possible" .-> A
  S -- "écrit" --> D[("ProgramData<br/>réglages, historique")]
  D -- "lecture seule" --> A
  A -. "set history on/off<br/>après autorisation Windows" .-> D
```

| Dossier | Rôle | Dépend de |
|---|---|---|
| `src/PcTwin.Contracts` | modèle des mesures, format du message, contrôles à la lecture | rien |
| `src/PcTwin.Core` | règles d'analyse, état envoyé à l'interface | Contracts |
| `src/PcTwin.Storage` | fichier de réglages, historique SQLite | Contracts |
| `src/PcTwin.Service` | capteurs, pipe, enregistrement, commandes `probe` et `set` | Contracts, Storage |
| `src/PcTwin.App` | fenêtre WPF, connexion au service, réglages, page web | Core, Storage |
| `web/src/features/hardware` | lecture du message, listes et détails | `shared` |
| `web/src/features/scene` | la 3D | types de `hardware` |
| `web/src/features/settings` | écran des réglages | `shared` |
| `installer`, `scripts` | création et test de l'installateur | |

`Contracts` et `Core` ne connaissent ni Windows ni aucune bibliothèque : ils se testent partout.

## Le chemin d'une mesure

1. `LibreHardwareSensorReader` lit les capteurs, une fois par seconde, et seulement si l'app est connectée.
2. `SnapshotFraming` écrit la mesure dans le pipe : longueur, puis JSON.
3. `TwinStateFeed` la lit, la contrôle, et se reconnecte seul si le service s'arrête.
4. `DiagnosticEngine` passe toutes les règles et produit un `TwinState`.
5. `useTwinState` contrôle le message avec zod et prépare l'affichage.

`tests/fixtures/twin-state.json` est lu par les tests C# **et** par les tests web. Si un côté change le message sans l'autre, un test casse.

## Le chemin d'un réglage

1. L'interrupteur envoie `SET_SETTING` à l'app, qui n'accepte que les réglages connus (`PageRequest`).
2. `ElevatedServiceProgram` lance le programme du service avec `set history on`. Windows demande l'autorisation.
3. `SettingsCommandLine` écrit `settings.json`, dans un dossier réservé aux administrateurs.
4. `HistoryRecorder` relit ce fichier toutes les 5 secondes et commence ou arrête l'enregistrement.
5. L'app relit l'état et l'envoie à la page : l'interrupteur ne bouge qu'à ce moment-là.

## Ajouter…

- **un réglage** : une valeur dans `ServiceSetting`, son nom dans `SetSettingCommand`, sa propriété dans `ServiceSettings`, puis un `SettingSwitch` dans `SettingsPanel.tsx`.
- **une règle d'analyse** : une classe dans `Core/Diagnostics/Rules`, son test, une ligne dans `DiagnosticEngine.CreateDefault()`, son texte dans `hardware.mapper.ts`.
- **un type de composant** : `ComponentKind`, `SensorMapper`, `twinState.schema.ts`, puis une pièce dans `pcLayout.ts` et sa forme dans `partShapes.ts`.
- **une pièce 3D plus détaillée** : sa fonction dans `partShapes.ts`. Les surfaces `heat` et `heatTint` prennent la couleur de la température.
