# Closes the game instance opened by start-game.ps1.
# Usage: .\scripts\run-game\stop-game.ps1
[CmdletBinding()]
param(
	[switch]$Help,
	[string]$PidFile,
	[ValidateRange(0, 60)]
	[int]$TimeoutSeconds = 5
)

$ErrorActionPreference = 'Stop'

if ($Help) {
	Write-Host @'
Closes the game instance opened by start-game.ps1. Other Godot processes are left alone.

Usage:
  .\scripts\run-game\stop-game.ps1 [options]

Options:
  -PidFile         Use a different process file
  -TimeoutSeconds  Wait before force killing (default 5)
  -Help            Show this text

Example:
  .\scripts\run-game\stop-game.ps1 -TimeoutSeconds 10
'@
	return
}

if (-not $PidFile) {
	$PidFile = Join-Path (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent) '.godot\game.pid'
}

if (-not (Test-Path $PidFile)) {
	Write-Host 'Game not running.'
	return
}

# The file holds the process ID and start time, so a reused ID is not mistaken for the game.
$id, $started = @(Get-Content $PidFile)
$game = Get-Process -Id $id -ErrorAction SilentlyContinue

if (-not $game -or "$($game.StartTime.Ticks)" -ne $started) {
	Remove-Item $PidFile
	Write-Host "Game not running. Removed stale $PidFile"
	return
}

$closing = $game.CloseMainWindow()
if (-not ($closing -and $game.WaitForExit($TimeoutSeconds * 1000))) {
	$game.Kill()
	$game.WaitForExit()
	Write-Host "Force killed the game (process $id)."
}
else {
	Write-Host "Closed the game (process $id)."
}

# start-game.ps1 may have removed it already.
Remove-Item $PidFile -ErrorAction SilentlyContinue
