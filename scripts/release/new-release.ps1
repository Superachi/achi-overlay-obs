# Sets the version, tags it and pushes, which makes GitHub build a draft release.
# Usage: .\scripts\release\new-release.ps1 <version>
[CmdletBinding(DefaultParameterSetName = 'Release')]
param(
	[Parameter(ParameterSetName = 'Release', Mandatory = $true, Position = 0)]
	[string]$Version,

	[Parameter(ParameterSetName = 'Release')]
	[switch]$FromBranch,

	[Parameter(ParameterSetName = 'Help', Mandatory = $true)]
	[switch]$Help,

	[string]$ProjectPath
)

$ErrorActionPreference = 'Stop'

if ($Help) {
	Write-Host @'
Sets the version in project.godot, makes the tag v<version> and pushes it.
GitHub then builds the app and puts it on a draft release. See docs/Releasing.md.

Usage:
  .\scripts\release\new-release.ps1 <version> [options]

Arguments:
  version       MAJOR.MINOR.PATCH, optionally with a suffix (1.2.0 or 1.2.0-beta1)

Options:
  -FromBranch   Test release from any branch: only the tag is pushed, and the
                branch is left as it was
  -ProjectPath  Release a different checkout
  -Help         Show this text

Example:
  .\scripts\release\new-release.ps1 0.1.0
'@
	return
}

# Git reports failure through its exit code, which the error preference ignores.
function Invoke-Git {
	$output = & git -C $ProjectPath @args
	if ($LASTEXITCODE -ne 0) {
		throw "git $args failed (exit code $LASTEXITCODE)."
	}
	$output
}

if ($Version -cnotmatch '^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)(-[0-9A-Za-z.]*[0-9A-Za-z])?$') {
	throw "Not a version: '$Version'. Use MAJOR.MINOR.PATCH, such as 0.1.0 or 0.1.0-beta1."
}

if (-not $ProjectPath) { $ProjectPath = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent }
$settings = Join-Path (Resolve-Path $ProjectPath).ProviderPath 'project.godot'
$tag = "v$Version"
# Git refuses some names that look like versions, such as 1.0.0-a..b.
& git check-ref-format "refs/tags/$tag"
if ($LASTEXITCODE -ne 0) { throw "Git cannot use '$tag' as a tag name." }

if (Invoke-Git status --porcelain) {
	throw 'There are uncommitted changes. Commit or remove them first.'
}

$branch = Invoke-Git branch --show-current
if (-not $branch) { throw 'No branch is checked out.' }

if (-not $FromBranch) {
	if ($branch -cne 'main') {
		throw "Releases are made from main, not '$branch'. For a test release add -FromBranch."
	}
	Invoke-Git fetch --quiet origin main
	if ((Invoke-Git rev-parse HEAD) -ne (Invoke-Git rev-parse origin/main)) {
		throw 'main differs from origin/main. Pull or push first.'
	}
}

if ((Invoke-Git tag --list $tag) -or (Invoke-Git ls-remote --tags origin "refs/tags/$tag")) {
	throw "The tag $tag already exists."
}

$text = [System.IO.File]::ReadAllText($settings)
$line = [regex]'(?m)^config/version="[^"\r\n]*"'
if ($line.IsMatch($text)) {
	$changed = $line.Replace($text, "config/version=`"$Version`"", 1)
}
else {
	$name = [regex]'(?m)^config/name=[^\r\n]*'
	if (-not $name.IsMatch($text)) { throw "No config/name line in $settings." }
	$changed = $name.Replace($text, "`$0`nconfig/version=`"$Version`"", 1)
}

$start = Invoke-Git rev-parse HEAD
# A test release commits on no branch, so the branch is left as it was.
if ($FromBranch) { Invoke-Git switch --quiet --detach }

$tagged = $false
try {
	if ($changed -cne $text) {
		# Written without a byte order mark.
		[System.IO.File]::WriteAllText($settings, $changed, (New-Object System.Text.UTF8Encoding $false))
		Invoke-Git commit --quiet -m "Release $Version" -- project.godot
		Write-Host "Set version $Version in $settings"
	}

	Invoke-Git tag -a $tag -m "Release $Version"
	$tagged = $true
	if ($FromBranch) { Invoke-Git push --quiet origin "refs/tags/$tag" }
	else { Invoke-Git push --quiet --atomic origin main "refs/tags/$tag" }
}
catch {
	# Leaves things as they were, so the command can simply be run again. Nothing
	# else is lost: there were no uncommitted changes when we started.
	if ($tagged) { Invoke-Git tag --delete $tag }
	Invoke-Git reset --quiet --soft $start
	Invoke-Git checkout --quiet $start -- project.godot
	Write-Host 'Nothing was released; the checkout is as it was.'
	throw
}
finally {
	if ($FromBranch) { Invoke-Git switch --quiet $branch }
}

Write-Host "Pushed $tag. GitHub is building the draft release:"
Write-Host '  https://github.com/Superachi/achi-overlay-obs/actions'
