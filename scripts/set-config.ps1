# Sets one value in the game's user://config.cfg.
# Usage: .\scripts\set-config.ps1 <section> <key> <value>
#        .\scripts\set-config.ps1 twitch channel somechannel
[CmdletBinding(DefaultParameterSetName = 'Set')]
param(
	[Parameter(ParameterSetName = 'Set', Mandatory = $true, Position = 0)]
	[ValidatePattern('^[A-Za-z0-9_]+$')]
	[string]$Section,

	[Parameter(ParameterSetName = 'Set', Mandatory = $true, Position = 1)]
	[ValidatePattern('^[A-Za-z0-9_/]+$')]
	[string]$Key,

	[Parameter(ParameterSetName = 'Set', Mandatory = $true, Position = 2)]
	[AllowEmptyString()]
	[string]$Value,

	[Parameter(ParameterSetName = 'Help', Mandatory = $true)]
	[switch]$Help,

	[string]$Path = "$env:APPDATA\Godot\app_userdata\AchiOverlayOBS\config.cfg"
)

$ErrorActionPreference = 'Stop'

if ($Help) {
	Write-Host @'
Sets one value in the game's user://config.cfg.

Usage:
  .\scripts\set-config.ps1 <section> <key> <value>
  .\scripts\set-config.ps1 -Help

Arguments:
  section   Config section, without brackets (e.g. twitch)
  key       Setting name (e.g. channel)
  value     New value. Numbers, true/false and Vector2(x, y) are written unquoted.

Options:
  -Help     Show this text
  -Path     Edit a different config file

Example:
  .\scripts\set-config.ps1 twitch channel somechannel
  .\scripts\set-config.ps1 chat position 'Vector2(1000, 400)' -Path <layout.cfg>

Known settings:
  [twitch] channel        Twitch account whose chat is read

Known settings in layout.cfg (use -Path):
  [chat] position, scale, layer, width, height, max_messages
'@
	return
}

$lines = New-Object System.Collections.Generic.List[string]
if (Test-Path $Path) {
	$lines.AddRange([string[]]@(Get-Content $Path -Encoding UTF8))
}
else {
	New-Item -ItemType Directory -Force (Split-Path $Path) | Out-Null
}

# Numbers, true/false and Vector2(x, y) are written as they are, everything else as a quoted string.
$number = '-?\d+(\.\d+)?'
if ($Value -cmatch "^(true|false|$number|Vector2\(\s*$number\s*,\s*$number\s*\))$") {
	$formatted = $Value
}
else {
	$formatted = '"' + $Value.Replace('\', '\').Replace('"', '\"') + '"'
}
$entry = "$Key=$formatted"

# Replace the key inside its section, leaving everything else as it is.
$current = ''
$sectionStart = -1
$action = 'Added'
for ($i = 0; $i -lt $lines.Count; $i++) {
	if ($lines[$i] -match '^\s*\[(.+)\]\s*$') {
		$current = $Matches[1]
		if ($current -ceq $Section) { $sectionStart = $i }
	}
	elseif ($current -ceq $Section -and $lines[$i] -cmatch "^\s*$Key\s*=") {
		$lines[$i] = $entry
		$action = 'Updated'
	}
}

if ($action -eq 'Added') {
	if ($sectionStart -ge 0) {
		$lines.Insert($sectionStart + 1, $entry)
	}
	else {
		$lines.Add("[$Section]")
		$lines.Add($entry)
	}
}

# Written without a byte order mark.
[System.IO.File]::WriteAllLines($Path, $lines, (New-Object System.Text.UTF8Encoding $false))

Write-Host "$action [$Section] $entry"
Write-Host "File: $Path"
