# Zips an exported build the way it is released.
# Usage: .\scripts\release\pack-release.ps1
[CmdletBinding()]
param(
	[switch]$Help,
	[string]$BuildDir,
	[string]$OutputDir,
	[string]$ProjectPath
)

$ErrorActionPreference = 'Stop'

if ($Help) {
	Write-Host @'
Zips an exported build into AchiOverlayOBS-<version>-windows.zip, holding one
folder with the exe, its data folder and the licence notices. Export first with
scripts\export\export-game.ps1. Outputs the path of the zip.

Usage:
  .\scripts\release\pack-release.ps1 [options]

Options:
  -BuildDir     The exported build (default: build\ in the project)
  -OutputDir    Where the zip goes (default: build\release\)
  -ProjectPath  Use a different checkout
  -Help         Show this text

Example:
  .\scripts\release\pack-release.ps1 -OutputDir D:\Releases
'@
	return
}

Add-Type -AssemblyName System.IO.Compression.FileSystem

if (-not $ProjectPath) { $ProjectPath = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent }
if (-not $BuildDir) { $BuildDir = Join-Path $ProjectPath 'build' }
if (-not $OutputDir) { $OutputDir = Join-Path $BuildDir 'release' }
$BuildDir = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($BuildDir)
$OutputDir = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDir)

$version = & (Join-Path $PSScriptRoot 'get-version.ps1') -ProjectPath $ProjectPath
$name = "AchiOverlayOBS-$version-windows"

$exe = Join-Path $BuildDir 'AchiOverlayOBS.exe'
$data = Join-Path $BuildDir 'data_AchiOverlayOBS_windows_x86_64'
# Godot can finish an export without the C# part, which then does not start.
foreach ($needed in $exe, (Join-Path $data 'AchiOverlayOBS.dll')) {
	if (-not (Test-Path $needed)) { throw "The build is incomplete, missing: $needed" }
}

$stage = Join-Path $OutputDir $name
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force $stage | Out-Null
Copy-Item $exe $stage
Copy-Item $data $stage -Recurse
# Skia's debug symbols are 100 MB that the app never reads.
$symbols = Join-Path $stage 'data_AchiOverlayOBS_windows_x86_64\libSkiaSharp.pdb'
if (Test-Path $symbols) { Remove-Item $symbols }
# The licences require that they travel with the app.
Copy-Item (Join-Path $ProjectPath 'THIRD-PARTY-NOTICES.txt') $stage

$zip = Join-Path $OutputDir "$name.zip"
if (Test-Path $zip) { Remove-Item $zip }
# The last argument keeps the folder itself in the zip, so unzipping stays tidy.
[System.IO.Compression.ZipFile]::CreateFromDirectory($stage, $zip,
	[System.IO.Compression.CompressionLevel]::Optimal, $true)
Remove-Item $stage -Recurse -Force

Write-Host "Packed $zip ($([math]::Round((Get-Item $zip).Length / 1MB)) MB)"
$zip
