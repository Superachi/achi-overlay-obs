# Waits for the game to close, then imports, builds and starts it again.
# Usage: .\scripts\run-game\restart-game.ps1 [-ProcessId <id>] [-NoBuild]
[CmdletBinding()]
param(
	[ValidateRange(0, [int]::MaxValue)]
	[int]$ProcessId = 0,
	[switch]$PauseOnFailure,
	[switch]$NoBuild,
	[switch]$Help,
	[string]$GodotPath = 'D:\Documents\Godot\GodotExe\godot-mono.exe'
)

$ErrorActionPreference = 'Stop'

if ($Help) {
	Write-Host @'
Waits for the game to close, imports new assets, builds and starts it again.
If the build fails, the previous build is started.

Usage:
  .\scripts\run-game\restart-game.ps1 [options]

Options:
  -ProcessId       Wait for this process to exit first
  -PauseOnFailure  Keep the window open if something fails
  -NoBuild         Skip import and build, start the last build
  -GodotPath       Use a different Godot executable
  -Help            Show this text

Example:
  .\scripts\run-game\restart-game.ps1 -ProcessId 1234
'@
	return
}

function Wait-BeforeClosing {
	if ($PauseOnFailure) { $null = Read-Host 'Press Enter to close' }
}

# In its own window, an error would otherwise vanish with the window.
trap {
	Write-Host $_ -ForegroundColor Red
	Wait-BeforeClosing
	exit 1
}

if (-not (Test-Path $GodotPath)) {
	throw "Godot not found: $GodotPath"
}

$project = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent

if ($ProcessId) {
	$old = Get-Process -Id $ProcessId -ErrorAction SilentlyContinue
	if ($old) {
		Write-Host "Waiting for process $ProcessId to exit"
		$old.WaitForExit()
	}
}

if (-not $NoBuild) {
	# A build alone does not pick up new assets.
	Write-Host "Importing $project"
	$arguments = @('--headless', '--import', '--path', "`"$project`"")
	$import = Start-Process $GodotPath -ArgumentList $arguments -NoNewWindow -PassThru
	$null = $import.Handle  # Without this, ExitCode is empty on Windows PowerShell 5.1.
	$import.WaitForExit()
	if ($import.ExitCode -ne 0) {
		Write-Warning "Import failed (exit code $($import.ExitCode)), building anyway."
	}

	Write-Host "Building $project"
	dotnet build (Join-Path $project 'AchiOverlayOBS.sln')
	if ($LASTEXITCODE -ne 0) {
		Write-Warning 'Build failed, starting the previous build. See the errors above.'
	}
}

# Any building was done above, so start-game.ps1 never builds here.
& (Join-Path $PSScriptRoot 'start-game.ps1') -NoBuild -GodotPath $GodotPath
$code = $LASTEXITCODE
if ($code -ne 0) { Wait-BeforeClosing }
exit $code
