# Exports the overlay for Windows.
# Usage: .\scripts\export\export-game.ps1
[CmdletBinding()]
param(
	[switch]$Help,
	[string]$OutputDir,
	[string]$GodotPath = 'D:\Documents\Godot\GodotExe\godot-mono.exe'
)

$ErrorActionPreference = 'Stop'

if ($Help) {
	Write-Host @'
Exports the overlay as a Windows release build: an exe and a data folder,
which must stay together. Needs the export templates matching Godot.

Usage:
  .\scripts\export\export-game.ps1 [options]

Options:
  -OutputDir  Where the build goes (default: build\ in the project)
  -GodotPath  Use a different Godot executable
  -Help       Show this text

Example:
  .\scripts\export\export-game.ps1 -OutputDir D:\Overlay
'@
	return
}

if (-not (Test-Path $GodotPath)) {
	throw "Godot not found: $GodotPath"
}

$project = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
if (-not $OutputDir) { $OutputDir = Join-Path $project 'build' }
# Godot would read a relative path from the project folder, not from here.
$OutputDir = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDir)

New-Item -ItemType Directory -Force $OutputDir | Out-Null
# Keeps Godot from importing the build when it is inside the project.
$ignore = Join-Path $OutputDir '.gdignore'
if (-not (Test-Path $ignore)) { New-Item -ItemType File $ignore | Out-Null }

# Removed first, so an old exe is not mistaken for a successful export.
$exe = Join-Path $OutputDir 'AchiOverlayOBS.exe'
if (Test-Path $exe) { Remove-Item $exe }

# Quoted by hand: Start-Process does not quote arguments containing spaces.
$arguments = @('--headless', '--path', "`"$project`"", '--export-release', 'Windows', "`"$exe`"")
Write-Host "Exporting $project"
$godot = Start-Process $GodotPath -ArgumentList $arguments -NoNewWindow -PassThru
$null = $godot.Handle  # Without this, ExitCode is empty on Windows PowerShell 5.1.
$godot.WaitForExit()

if ($godot.ExitCode -ne 0 -or -not (Test-Path $exe)) {
	throw "Export failed (Godot exit code $($godot.ExitCode)). See the output above."
}

Write-Host "Exported $exe"
