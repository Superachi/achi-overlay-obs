# Puts a zip on a new draft release, replacing an earlier draft of the same tag.
# Usage: .\scripts\release\new-draft.ps1 <tag> <zip> <notes>
[CmdletBinding(DefaultParameterSetName = 'Create')]
param(
	[Parameter(ParameterSetName = 'Create', Mandatory = $true, Position = 0)]
	[string]$Tag,

	[Parameter(ParameterSetName = 'Create', Mandatory = $true, Position = 1)]
	[string]$ZipPath,

	[Parameter(ParameterSetName = 'Create', Mandatory = $true, Position = 2)]
	[string]$NotesPath,

	[Parameter(ParameterSetName = 'Help', Mandatory = $true)]
	[switch]$Help
)

$ErrorActionPreference = 'Stop'

if ($Help) {
	Write-Host @'
Creates a draft release with the zip, using the gh CLI in the current checkout.
A draft left by an earlier run for the same tag is deleted first. A published
release is never touched: the script stops instead.

Usage:
  .\scripts\release\new-draft.ps1 <tag> <zip> <notes>

Arguments:
  tag      A version tag that is already on GitHub
  zip      The file to attach
  notes    The file holding the release page text

Options:
  -Help    Show this text

Example:
  .\scripts\release\new-draft.ps1 v0.2.0 build\release\AchiOverlayOBS-0.2.0-windows.zip build\release\notes.md
'@
	return
}

# gh reports failure through its exit code, which the error preference ignores.
function Invoke-Gh {
	$output = & gh @args
	if ($LASTEXITCODE -ne 0) {
		throw "gh $args failed (exit code $LASTEXITCODE)."
	}
	$output
}

$releases = Invoke-Gh release list --limit 100 --json 'tagName,isDraft' | ConvertFrom-Json
$existing = @($releases | Where-Object { $_.tagName -ceq $Tag })
if ($existing | Where-Object { -not $_.isDraft }) {
	throw "$Tag is already published."
}
foreach ($draft in $existing) {
	# The tag stays: only the draft is replaced.
	Invoke-Gh release delete $Tag --yes
	Write-Host "Deleted an earlier draft of $Tag"
}

$options = @('--draft', '--verify-tag', '--title', $Tag, '--notes-file', $NotesPath)
if ($Tag -like '*-*') { $options += '--prerelease' }
Invoke-Gh release create $Tag $ZipPath @options
Write-Host "Created the draft release $Tag"
