# Builds artifacts/PcTwin-Setup-<version>.exe. Needs Inno Setup 6.
param([string] $InnoSetup = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe")
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$artifacts = Join-Path $root 'artifacts'
$publish = Join-Path $artifacts 'publish'

function Assert-Success([string] $step) {
    if ($LASTEXITCODE -ne 0) { throw "Échec : $step." }
}

if (-not (Test-Path $InnoSetup)) { throw "Inno Setup 6 est introuvable : $InnoSetup" }
if (Test-Path $publish) { Remove-Item $publish -Recurse -Force }

$version = ([xml](Get-Content "$root/Directory.Build.props" -Raw)).Project.PropertyGroup.Version

pnpm --dir "$root/web" install --frozen-lockfile
Assert-Success 'installation des dépendances web'
pnpm --dir "$root/web" build
Assert-Success "compilation de l'interface"

foreach ($project in 'App', 'Service') {
    $output = Join-Path $publish $project.ToLowerInvariant()
    dotnet publish "$root/src/PcTwin.$project" --configuration Release --runtime win-x64 --self-contained --output $output
    Assert-Success "publication de PcTwin.$project"
}
if (-not (Test-Path "$publish/app/wwwroot/index.html")) { throw "L'interface manque dans l'application publiée." }

& $InnoSetup /Qp "/DAppVersion=$version" "$root/installer/pc-twin.iss"
Assert-Success "création de l'installateur"
Write-Host "Prêt : $artifacts\PcTwin-Setup-$version.exe" -ForegroundColor Green
