# PC Twin

Le jumeau 3D de ton PC : chaque pièce, ses mesures en direct, et les problèmes détectés.

## Prérequis

Windows 11, [.NET SDK 10](https://dotnet.microsoft.com/download), Node 24, pnpm, et le pilote [PawnIO](https://pawnio.eu) pour lire tous les capteurs.

## Vérifier les capteurs (à faire en premier)

Dans un terminal **administrateur** :

```powershell
dotnet run --project src/PcTwin.Service -- probe
```

Les trois dernières lignes disent si les températures CPU/GPU et les ventilateurs sont lus.

## Lancer l'application

```powershell
pnpm --dir web install; pnpm --dir web build     # l'interface
dotnet run --project src/PcTwin.Service          # terminal administrateur : les capteurs
dotnet run --project src/PcTwin.App              # terminal normal : la fenêtre
```

## Travailler sur l'interface seule

```powershell
pnpm --dir web dev      # http://localhost:5173, avec des données de démonstration
```

Pour voir cette version dans la vraie fenêtre, avec les vraies mesures :

```powershell
$env:PCTWIN_DEV_SERVER = "http://localhost:5173"; dotnet run --project src/PcTwin.App
```

## Tester

```powershell
dotnet test PcTwin.slnx
pnpm --dir web check    # lint, types, tests, build
```

## Comprendre le code

- [Architecture](docs/architecture.md)
- [ADR-0001 : choix de la stack](docs/adr/0001-stack.md)
- [ADR-0002 : isolement du service administrateur](docs/adr/0002-service-administrateur.md)
