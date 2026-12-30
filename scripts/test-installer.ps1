# Installs PC Twin for real, checks it, then removes it. Only for a disposable machine such as the CI.
$ErrorActionPreference = 'Stop'
if (-not $env:CI) { throw 'Ce test installe un service : il est réservé à la CI.' }

$root = Split-Path $PSScriptRoot
$service = 'PcTwin Sensors'
$program = "$env:ProgramFiles\PC Twin\service\PcTwin.Service.exe"
$data = "$env:ProgramData\PcTwin"
$setup = (Get-ChildItem "$root/artifacts/PcTwin-Setup-*.exe" | Select-Object -First 1).FullName

function Invoke-Program([string] $path, [string[]] $arguments) {
    $process = Start-Process $path -ArgumentList $arguments -Wait -PassThru
    if ($process.ExitCode -ne 0) { throw "$path $arguments : code $($process.ExitCode)" }
}

function Assert-True([bool] $condition, [string] $message) {
    if (-not $condition) { throw $message }
    Write-Host "OK : $message"
}

$silent = '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART'
Invoke-Program $setup $silent
Assert-True ((Get-Service $service).Status -eq 'Running') 'le service tourne'
Assert-True ((Get-Service $service).StartType -eq 'Automatic') 'le service démarre avec le PC'
Assert-True (-not (Test-Path "$data/history.db")) "rien n'est enregistré par défaut"

Invoke-Program $program 'set', 'history', 'on'
$deadline = (Get-Date).AddSeconds(30)
while (-not (Test-Path "$data/history.db") -and (Get-Date) -lt $deadline) { Start-Sleep -Milliseconds 500 }
Assert-True (Test-Path "$data/history.db") "l'historique démarre sans relancer le service"

Invoke-Program $setup $silent
Assert-True ((Get-Service $service).Status -eq 'Running') 'le service tourne après une mise à jour'
Assert-True ((Get-Content "$data/settings.json" -Raw) -match 'true') 'la mise à jour garde les réglages'

Invoke-Program "$env:ProgramFiles\PC Twin\unins000.exe" $silent
Assert-True (-not (Get-Service $service -ErrorAction SilentlyContinue)) 'le service est retiré'
Assert-True (-not (Test-Path $program)) 'le programme est retiré'
Assert-True (Test-Path "$data/history.db") "l'historique est gardé"
