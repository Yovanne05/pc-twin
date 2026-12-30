# Architecture

```mermaid
flowchart LR
  S["PcTwin.Service<br/>administrateur<br/>lit les capteurs"] -- "named pipe, sens unique" --> A["PcTwin.App<br/>utilisateur normal<br/>analyse les mesures"]
  A -- "messages WebView2" --> W["web<br/>React + Three.js<br/>affiche"]
  W -. "SET_SETTING, INSTALL_UPDATE" .-> A
  G[("GitHub<br/>releases")] -- "dernière version" --> A
  G -- "installateur, commande update" --> S
  S -- "écrit" --> D[("ProgramData<br/>réglages, historique")]
  D -- "lecture seule" --> A
  A -. "set history on/off<br/>après autorisation Windows" .-> D
```

| Dossier | Rôle | Dépend de |
|---|---|---|
| `src/PcTwin.Core` | modèles et règles : mesures, analyse, résumé par minute, réglages, versions | rien |
| `src/PcTwin.Infrastructure` | fichiers, SQLite, format du pipe, releases GitHub | Core |
| `src/PcTwin.Service` | programme administrateur : capteurs, pipe, enregistrement, commandes `probe`, `set` et `update` | Core, Infrastructure |
| `src/PcTwin.App` | programme utilisateur : fenêtre, connexion au service, réglages, mises à jour, page web | Core, Infrastructure |
| `web` | l'interface | |
| `installer`, `scripts` | création et test de l'installateur | |
| `tests` | `Unit` : règles pures. `Integration` : vrais fichiers, pipe et base | |

`Core` ne connaît ni Windows ni aucune bibliothèque. Une feature porte le **même nom** dans chaque projet : tout ce qui concerne l'historique est dans un dossier `History`.

### Dans `web/src`

| Dossier | Rôle |
|---|---|
| `app` | assemble les features : seul endroit où elles se rencontrent |
| `features/hardware` | mesures et problèmes détectés |
| `features/scene` | la 3D : `engine` (Three.js) et `components` (React) |
| `features/settings` | écran des réglages |
| `features/updates` | annonce d'une nouvelle version |
| `shared` | lien avec l'app, boutons, icônes, couleurs |
| `demo` | fausses données pour `pnpm dev` |

Dans une feature : `dtos` (messages reçus) → `mappers` → `models` (ce que l'écran affiche) → `hooks` → `components`. Les composants ne voient jamais un DTO : ESLint le vérifie.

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

## Le chemin d'une mise à jour

1. `UpdateController` demande la dernière version à GitHub (`ReleaseFeed`), et la page affiche **Mettre à jour**.
2. Au clic, `ElevatedServiceProgram` lance le programme du service avec `update`. Windows demande l'autorisation.
3. `UpdateInstaller` télécharge l'installateur, contrôle son empreinte et le lance.
4. L'app se ferme, l'installateur remplace les fichiers, puis la rouvre.

## Ajouter…

- **un réglage** : une valeur dans `ServiceSetting`, son nom dans `SetSettingCommand`, sa propriété dans `ServiceSettings`, puis un `SettingSwitch` dans `SettingsPanel.tsx`.
- **une règle d'analyse** : une classe dans `Core/Diagnostics/Rules`, son test, une ligne dans `DiagnosticEngine.CreateDefault()`, son texte dans `hardwareTexts.ts` et `hardware.mapper.ts`.
- **un type de composant** : `ComponentKind`, `SensorMapper`, `twinState.dto.ts`, `hardware.model.ts`, puis une pièce dans `pcLayout.ts` et sa forme dans `partShapes.ts`.
- **une pièce 3D plus détaillée** : sa fonction dans `partShapes.ts`. Les surfaces `heat` et `heatTint` prennent la couleur de la température.
