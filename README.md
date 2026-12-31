# PC Twin

Le jumeau 3D de ton PC : chaque pièce, ses mesures en direct, et les problèmes détectés.

## Prérequis

**Pour utiliser l'app** : Windows 11, l'installateur `PcTwin-Setup` de la dernière release, et le pilote [PawnIO](https://pawnio.eu) pour lire tous les capteurs.

**Pour développer** : Windows 11, [.NET SDK 10](https://dotnet.microsoft.com/download), Node 24, pnpm, et le pilote [PawnIO](https://pawnio.eu) pour lire tous les capteurs.

## Vérifier les capteurs (à faire en premier)

Dans un terminal **administrateur** :

```powershell
dotnet run --project src/PcTwin.Service -- probe
```

Les trois dernières lignes disent si les températures CPU/GPU et les ventilateurs sont lus.

## Lancer l'application

Dans un terminal **normal** :

```powershell
.\start.ps1
```

Le script compile tout, ouvre la fenêtre et demande les droits administrateur pour les capteurs seulement. Fermer la fenêtre arrête aussi les capteurs.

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
dotnet test --solution PcTwin.slnx
pnpm --dir web check    # lint, types, tests, build
```

## Activer l'historique

Dans l'app : **Réglages**, puis **Historique des mesures**. Windows demande une autorisation, et le service enregistre ensuite dès l'allumage du PC. Les données restent dans `C:\ProgramData\PcTwin\history.db`.

## Mettre à jour

Quand une version plus récente est publiée, l'app installée affiche **Mettre à jour**. Windows demande une autorisation, puis PC Twin se ferme, se met à jour et se rouvre. Les réglages et l'historique sont gardés.

## Créer l'installateur

Avec [Inno Setup 6](https://jrsoftware.org/isinfo.php) :

```powershell
.\scripts\build-installer.ps1     # artifacts\PcTwin-Setup-<version>.exe
```

## Livrer une version

On développe sur `dev`. `main` contient ce qui est livré : chaque fusion dans `main` publie une release GitHub.

1. Sur `dev`, monter `<Version>` dans `Directory.Build.props`, puis pousser.
2. Ouvrir la pull request et attendre que la CI soit verte :

```powershell
gh pr create --base main --head dev --title "chore: release v0.2.0" --body ""
gh pr checks --watch
gh pr merge --merge     # jamais --squash : dev et main divergeraient
```

La release contient l'installateur, testé sur une machine GitHub avant d'être publié. Rien d'autre à installer que PawnIO.

**Correctif urgent** : créer `fix/…` depuis `main`, monter la version, pull request vers `main`, puis ramener le correctif dans `dev` :

```powershell
git switch dev; git pull; git fetch; git merge origin/main; git push
```

**Revenir en arrière** : désinstaller, puis réinstaller la release précédente. L'historique est gardé si on répond « Non » à la question de la désinstallation.

## Comprendre le code

- [Architecture](docs/architecture.md)
- [ADR-0001 : choix de la stack](docs/adr/0001-stack.md)
- [ADR-0002 : isolement du service administrateur](docs/adr/0002-service-administrateur.md)
- [ADR-0003 : branches et releases](docs/adr/0003-branches-et-releases.md)
- [ADR-0004 : interface en React](docs/adr/0004-interface-react.md)
- [ADR-0005 : historique, réglages et installateur](docs/adr/0005-historique-et-reglages.md)
- [ADR-0006 : organisation du code](docs/adr/0006-organisation-du-code.md)
- [ADR-0007 : mises à jour depuis l'app](docs/adr/0007-mises-a-jour.md)
