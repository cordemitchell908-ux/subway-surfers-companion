$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "  STAZ | GTA V LEGACY INSTALLER" -ForegroundColor Magenta
Write-Host "  Installs the ScriptHookVDotNet v3 source script." -ForegroundColor Gray
Write-Host ""

$gamePath = Read-Host "Enter the GTA V Legacy folder path (the folder containing GTA5.exe)"
$gameExe = Join-Path $gamePath "GTA5.exe"
$sourceScript = Join-Path $PSScriptRoot "StazLegacyMenu.3.cs"

if (-not (Test-Path -LiteralPath $gameExe)) {
    throw "GTA5.exe was not found in the folder you entered."
}
if (-not (Test-Path -LiteralPath $sourceScript)) {
    throw "StazLegacyMenu.3.cs is missing. Extract the complete STAZ source package first."
}

$scriptFolder = Join-Path $gamePath "scripts"
New-Item -ItemType Directory -Force -Path $scriptFolder | Out-Null
Copy-Item -LiteralPath $sourceScript -Destination (Join-Path $scriptFolder "StazLegacyMenu.3.cs") -Force

Write-Host ""
Write-Host "STAZ source script copied to: $scriptFolder" -ForegroundColor Green
Write-Host "Launch GTA V Legacy Story Mode and press F5 to open the menu." -ForegroundColor Green
Write-Host "Compatible ScriptHookV and ScriptHookVDotNet v3 must already be installed." -ForegroundColor Yellow
