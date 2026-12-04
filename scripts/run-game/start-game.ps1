# Builds the C# project and runs the overlay.
# Usage: .\scripts\run-game\start-game.ps1 [-Detailed] [-DebugCollisions] [-NoBuild]
[CmdletBinding()]
param(
	[switch]$Detailed,
	[switch]$DebugCollisions,
	[switch]$NoBuild,
	[switch]$Help,
	[string]$GodotPath = 'D:\Documents\Godot\GodotExe\godot-mono.exe'
)

$ErrorActionPreference = 'Stop'

if ($Help) {
	Write-Host @'
Builds the C# project and runs the overlay. Stays attached until the game closes.

Usage:
  .\scripts\run-game\start-game.ps1 [options]

Options:
  -Detailed         Run Godot with --verbose
  -DebugCollisions  Run Godot with --debug-collisions
  -NoBuild          Skip dotnet build
  -GodotPath        Use a different Godot executable
  -Help             Show this text

Example:
  .\scripts\run-game\start-game.ps1 -Detailed -DebugCollisions
'@
	return
}

if (-not (Test-Path $GodotPath)) {
	throw "Godot not found: $GodotPath"
}

$project = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$pidFile = Join-Path $project '.godot\game.pid'

# Only one instance at a time, so stop-game.ps1 knows which one to close.
if (Test-Path $pidFile) {
	$id, $started = @(Get-Content $pidFile)
	$running = Get-Process -Id $id -ErrorAction SilentlyContinue
	if ($running -and "$($running.StartTime.Ticks)" -eq $started) {
		throw "Game already running (process $id). Close it with .\scripts\run-game\stop-game.ps1"
	}
}

if (-not $NoBuild) {
	Write-Host "Building $project"
	dotnet build (Join-Path $project 'AchiOverlayOBS.sln')
	if ($LASTEXITCODE -ne 0) {
		Write-Host 'Build failed, Godot not started.'
		exit $LASTEXITCODE
	}
}

# Quoted by hand: Start-Process does not quote arguments containing spaces.
$arguments = @('--path', "`"$project`"")
if ($Detailed) { $arguments += '--verbose' }
if ($DebugCollisions) { $arguments += '--debug-collisions' }

Write-Host "Starting $GodotPath $arguments"
$game = Start-Process $GodotPath -ArgumentList $arguments -NoNewWindow -PassThru
$null = $game.Handle  # Without this, ExitCode is empty on Windows PowerShell 5.1.
New-Item -ItemType Directory -Force (Split-Path $pidFile) | Out-Null
Set-Content $pidFile $game.Id, $game.StartTime.Ticks
Write-Host "Process $($game.Id) recorded in $pidFile"

# Waiting keeps the script attached even though Godot is a windowed program.
try { $game.WaitForExit() }
finally {
	if ($game.HasExited) { Remove-Item $pidFile -ErrorAction SilentlyContinue }
}
exit $game.ExitCode
