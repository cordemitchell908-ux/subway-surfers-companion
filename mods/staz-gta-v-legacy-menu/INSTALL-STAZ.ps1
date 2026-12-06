$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "  STAZ | GTA V LEGACY INSTALLER" -ForegroundColor Magenta
Write-Host "  Installs the compiled STAZ script, with a source fallback." -ForegroundColor Gray
Write-Host ""

$gamePath = Read-Host "Enter the GTA V Legacy folder path (the folder containing GTA5.exe)"
$gameExe = Join-Path $gamePath "GTA5.exe"
$sourceDll = Join-Path $PSScriptRoot "scripts\StazLegacyMenu.dll"
$sourceScript = Join-Path $PSScriptRoot "StazLegacyMenu.3.cs"

if (-not (Test-Path -LiteralPath $gameExe)) {
    throw "GTA5.exe was not found in the folder you entered."
}

$scriptFolder = Join-Path $gamePath "scripts"
New-Item -ItemType Directory -Force -Path $scriptFolder | Out-Null

if (Test-Path -LiteralPath $sourceDll) {
    Copy-Item -LiteralPath $sourceDll -Destination (Join-Path $scriptFolder "StazLegacyMenu.dll") -Force
    Write-Host "Compiled STAZ DLL installed." -ForegroundColor Green
}
elseif (Test-Path -LiteralPath $sourceScript) {
    Copy-Item -LiteralPath $sourceScript -Destination (Join-Path $scriptFolder "StazLegacyMenu.3.cs") -Force
    Write-Host "STAZ source script installed." -ForegroundColor Green
}
else {
    throw "Neither scripts\StazLegacyMenu.dll nor StazLegacyMenu.3.cs was found. Extract the complete STAZ package first."
}

Write-Host ""
Write-Host "STAZ was copied to: $scriptFolder" -ForegroundColor Green
Write-Host "Launch GTA V Legacy Story Mode and press F5 to open the menu." -ForegroundColor Green
Write-Host "Compatible Script Hook V and ScriptHookVDotNet v3 must already be installed." -ForegroundColor Yellow
