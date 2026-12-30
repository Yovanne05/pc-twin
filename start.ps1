# Builds everything, opens the app, and runs the sensor service until the app is closed.
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot

function Assert-Success([string] $step) {
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Échec : $step. Le détail est au-dessus." -ForegroundColor Red
        exit 1
    }
}

# The app must never run as administrator (ADR-0002): only the service is elevated below.
$identity = [Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()
if ($identity.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Host 'Lance ce script dans un terminal normal, pas administrateur.' -ForegroundColor Red
    exit 1
}

if (Get-Process PcTwin.App, PcTwin.Service -ErrorAction SilentlyContinue) {
    Write-Host "PC Twin tourne déjà : ferme la fenêtre, puis relance. Si la version installée est sur ce PC, arrête son service : Stop-Service 'PcTwin Sensors' (en administrateur)." -ForegroundColor Red
    exit 1
}

pnpm --dir "$root/web" install --frozen-lockfile
Assert-Success 'installation des dépendances web'
pnpm --dir "$root/web" build
Assert-Success "compilation de l'interface"
dotnet build "$root/PcTwin.slnx"
Assert-Success "compilation de l'application"

$output = 'bin/Debug/net10.0-windows'
$app = Start-Process "$root/src/PcTwin.App/$output/PcTwin.App.exe" -PassThru

# A normal terminal cannot stop an elevated process, so the elevated side watches the app itself.
$service = "$root/src/PcTwin.Service/$output/PcTwin.Service.exe".Replace("'", "''")
$watch = @"
`$service = Start-Process '$service' -NoNewWindow -PassThru
Wait-Process -Id $($app.Id) -ErrorAction SilentlyContinue
Stop-Process -InputObject `$service -ErrorAction SilentlyContinue
"@
$encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($watch))
try {
    Start-Process powershell -Verb RunAs -WindowStyle Minimized -ArgumentList '-NoProfile', '-EncodedCommand', $encoded
    Write-Host 'PC Twin est lancé. Fermer sa fenêtre arrête aussi les capteurs.' -ForegroundColor Green
}
catch {
    Write-Host "Droits administrateur refusés : PC Twin s'ouvre sans les mesures." -ForegroundColor Yellow
}
