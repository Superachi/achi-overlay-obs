# Writes the text of a release page: what's new and how to install.
# Usage: .\scripts\release\write-notes.ps1 <tag>
[CmdletBinding(DefaultParameterSetName = 'Write')]
param(
	[Parameter(ParameterSetName = 'Write', Mandatory = $true, Position = 0)]
	[string]$Tag,

	[Parameter(ParameterSetName = 'Help', Mandatory = $true)]
	[switch]$Help,

	[string]$OutputPath,
	[string]$ProjectPath
)

$ErrorActionPreference = 'Stop'

if ($Help) {
	Write-Host @'
Writes the notes of a release. "What's new" lists the branches merged since the
previous release; a full release skips over pre-releases (tags with a "-").

Usage:
  .\scripts\release\write-notes.ps1 <tag> [options]

Arguments:
  tag           An existing version tag, such as v0.2.0

Options:
  -OutputPath   Where the notes go (default: build\release\notes.md)
  -ProjectPath  Read a different checkout
  -Help         Show this text

Example:
  .\scripts\release\write-notes.ps1 v0.2.0
'@
	return
}

if (-not $ProjectPath) { $ProjectPath = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent }
if (-not $OutputPath) { $OutputPath = Join-Path $ProjectPath 'build\release\notes.md' }
$OutputPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputPath)
# Commit subjects may hold characters outside the console's own code page.
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

function Invoke-Git {
	$output = & git -C $ProjectPath @args
	if ($LASTEXITCODE -ne 0) {
		throw "git $args failed (exit code $LASTEXITCODE)."
	}
	$output
}

$earlier = @(Invoke-Git tag --list 'v*' --merged "$Tag^" --sort=-creatordate)
if ($Tag -notlike '*-*') { $earlier = @($earlier | Where-Object { $_ -notlike '*-*' }) }
$previous = $earlier | Select-Object -First 1

$changes = @()
if ($previous) {
	$subjects = Invoke-Git log --first-parent --merges --format=%s "$previous..$Tag"
	foreach ($subject in $subjects) {
		# Merging main into a branch is not a change.
		if ($subject -match "^Merge (?:remote-tracking )?(?:branch )?'?(?:origin/)?main(?![\w/-])") { continue }
		$what = $subject -replace '^Merge ', '' -replace ' into [\w./-]+$', ''
		# "feature/some-name: what it does (#1)". Other messages are listed as they are.
		if ($what -match "^(?:branch )?'?(?:[\w.-]+/)?([\w./-]+)'?(?::\s*(.*)|\s*(\(#\d+\))?)$") {
			$name = $Matches[1] -replace '-', ' '
			$what = "$($Matches[2])$($Matches[3])"
			# Without a description, the branch name has to do.
			if ($what -eq '' -or $what.StartsWith('(')) { $what = "$name $what".Trim() }
		}
		$changes +="- $($what.Substring(0, 1).ToUpper())$($what.Substring(1))"
	}
	if (-not $changes) { $changes = @('- Small changes and fixes.') }
}
else {
	$changes = @('The first release.')
}

$zip = "AchiOverlayOBS-$($Tag.Substring(1))-windows.zip"
$notes = @(
	"## What's new"
	''
	$changes
	''
	'## Install'
	''
	"1. Download ``$zip`` below and unzip it anywhere."
	'2. Start `AchiOverlayOBS.exe`. Keep it next to the folder that comes with it.'
	'3. Windows may warn about an unsigned app: choose `More info`, then `Run anyway`.'
	''
	'Upgrading: unzip the new version into a new folder. Your layouts and settings are kept.'
)

New-Item -ItemType Directory -Force (Split-Path $OutputPath) | Out-Null
[System.IO.File]::WriteAllLines($OutputPath, [string[]]$notes, (New-Object System.Text.UTF8Encoding $false))
Write-Host "Wrote $OutputPath (changes since $(if ($previous) { $previous } else { 'the start' }))"
$OutputPath
