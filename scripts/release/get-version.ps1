# Outputs the version set in project.godot.
# Usage: .\scripts\release\get-version.ps1
[CmdletBinding()]
param(
	[switch]$Help,
	[string]$ProjectPath
)

$ErrorActionPreference = 'Stop'

if ($Help) {
	Write-Host @'
Outputs the version set in project.godot.

Usage:
  .\scripts\release\get-version.ps1 [options]

Options:
  -ProjectPath  Read a different checkout
  -Help         Show this text

Example:
  .\scripts\release\get-version.ps1
'@
	return
}

if (-not $ProjectPath) { $ProjectPath = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent }
$settings = Join-Path $ProjectPath 'project.godot'
if ((Get-Content $settings -Raw) -notmatch '(?m)^config/version="([^"\r\n]+)"') {
	throw "No version set in $settings."
}
$Matches[1]
