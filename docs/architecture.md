# Architecture

```mermaid
flowchart LR
  S["PcTwin.Service<br/>administrateur<br/>lit les capteurs"] -- "named pipe, sens unique" --> A["PcTwin.App<br/>utilisateur normal<br/>analyse les mesures"]
  A -- "message WebView2, sens unique" --> W["web<br/>Vue + Three.js<br/>affiche"]
  S -- "écrit" --> D[("ProgramData<br/>réglages, historique")]
```

| Dossier | Rôle | Dépend de |
|---|---|---|
| `src/PcTwin.Contracts` | modèle des mesures, format du message, contrôles à la lecture | rien |
| `src/PcTwin.Core` | règles d'analyse, état envoyé à l'interface | Contracts |
| `src/PcTwin.Storage` | fichier de réglages, historique SQLite | Contracts |
| `src/PcTwin.Service` | capteurs, pipe, enregistrement, commandes `probe` et `set` | Contracts, Storage |
| `src/PcTwin.App` | fenêtre WPF, connexion au service, page web | Core |
| `web/src/features/hardware` | lecture du message, listes et détails | `shared` |
| `web/src/features/scene` | la 3D | types de `hardware` |

`Contracts` et `Core` ne connaissent ni Windows ni aucune bibliothèque : ils se testent partout.

## Le chemin d'une mesure

1. `LibreHardwareSensorReader` lit les capteurs, une fois par seconde, et seulement si l'app est connectée.
2. `SnapshotFraming` écrit la mesure dans le pipe : longueur, puis JSON.
3. `TwinStateFeed` la lit, la contrôle, et se reconnecte seul si le service s'arrête.
4. `DiagnosticEngine` passe toutes les règles et produit un `TwinState`.
5. `useTwinState` contrôle le message avec zod et prépare l'affichage.

`tests/fixtures/twin-state.json` est lu par les tests C# **et** par les tests web. Si un côté change le message sans l'autre, un test casse.

## Ajouter…

- **une règle d'analyse** : une classe dans `Core/Diagnostics/Rules`, son test, une ligne dans `DiagnosticEngine.CreateDefault()`, son texte dans `hardware.mapper.ts`.
- **un type de composant** : `ComponentKind`, `SensorMapper`, `twinState.schema.ts`, puis une pièce dans `pcLayout.ts` et sa forme dans `partShapes.ts`.
- **une pièce 3D plus détaillée** : sa fonction dans `partShapes.ts`. Les surfaces `heat` et `heatTint` prennent la couleur de la température.
