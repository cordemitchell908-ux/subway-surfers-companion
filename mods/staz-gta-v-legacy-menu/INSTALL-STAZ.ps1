$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "  STAZ | GTA V LEGACY INSTALLER" -ForegroundColor Magenta
Write-Host "  This installs the STAZ script only. It does not install third-party loaders." -ForegroundColor Gray
Write-Host ""

$gamePath = Read-Host "Enter the GTA V Legacy folder path (the folder containing GTA5.exe)"
$gameExe = Join-Path $gamePath "GTA5.exe"
$sourceDll = Join-Path $PSScriptRoot "scripts\StazLegacyMenu.dll"

if (-not (Test-Path -LiteralPath $gameExe)) {
    throw "GTA5.exe was not found in the folder you entered."
}
if (-not (Test-Path -LiteralPath $sourceDll)) {
    throw "scripts\StazLegacyMenu.dll is missing. Download and extract the STAZ build package first."
}

$scriptFolder = Join-Path $gamePath "scripts"
New-Item -ItemType Directory -Force -Path $scriptFolder | Out-Null
Copy-Item -LiteralPath $sourceDll -Destination (Join-Path $scriptFolder "StazLegacyMenu.dll") -Force

Write-Host ""
Write-Host "STAZ was copied to: $scriptFolder" -ForegroundColor Green
Write-Host "Launch GTA V Legacy Story Mode and press F5 to open the menu." -ForegroundColor Green
Write-Host "You must already have compatible ScriptHookV and ScriptHookVDotNet v3 installed." -ForegroundColor Yellow
