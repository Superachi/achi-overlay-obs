# Downloads the Godot that the project uses, with its Windows export templates.
# Usage: .\scripts\release\install-godot.ps1 <folder>
[CmdletBinding(DefaultParameterSetName = 'Install')]
param(
	[Parameter(ParameterSetName = 'Install', Mandatory = $true, Position = 0)]
	[string]$Destination,

	[Parameter(ParameterSetName = 'Help', Mandatory = $true)]
	[switch]$Help,

	[string]$TemplatesPath = "$env:APPDATA\Godot\export_templates",
	[string]$ProjectPath
)

$ErrorActionPreference = 'Stop'

if ($Help) {
	Write-Host @'
Downloads the official .NET build of Godot, in the version named in the .csproj,
with the export templates for 64-bit Windows. Downloads are checked against
Godot's SHA512-SUMS.txt. Outputs the path of the console executable.

Usage:
  .\scripts\release\install-godot.ps1 <folder> [options]

Arguments:
  folder          Where Godot goes

Options:
  -TemplatesPath  Where export templates go (default: where Godot looks)
  -ProjectPath    Read the version from a different checkout
  -Help           Show this text

Example:
  .\scripts\release\install-godot.ps1 D:\Temp\godot
'@
	return
}

Add-Type -AssemblyName System.IO.Compression.FileSystem

if (-not $ProjectPath) { $ProjectPath = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent }
$projectFile = Join-Path $ProjectPath 'AchiOverlayOBS.csproj'
if ((Get-Content $projectFile -Raw) -notmatch 'Godot\.NET\.Sdk/(\d+\.\d+\.\d+)"') {
	throw "No Godot.NET.Sdk version in $projectFile."
}
# Godot calls 4.6.0 just 4.6.
$version = $Matches[1] -replace '\.0$', ''

$Destination = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destination)
New-Item -ItemType Directory -Force $Destination | Out-Null

$base = "https://github.com/godotengine/godot-builds/releases/download/$version-stable"
$editor = "Godot_v$version-stable_mono_win64"
$templates = "Godot_v$version-stable_mono_export_templates.tpz"

# Downloads one file of the release and checks it.
function Save-Download([string]$name) {
	$file = Join-Path $Destination $name
	Write-Host "Downloading $name"
	& curl.exe --fail --silent --show-error --location --retry 3 --output $file "$base/$name"
	if ($LASTEXITCODE -ne 0) { throw "Could not download $base/$name" }

	if ($name -ne 'SHA512-SUMS.txt') {
		$sums = Get-Content (Join-Path $Destination 'SHA512-SUMS.txt')
		$line = $sums | Where-Object { ($_ -split '\s+')[1] -ceq $name }
		if (-not $line) { throw "No checksum for $name." }
		if ((Get-FileHash $file -Algorithm SHA512).Hash -ne ($line -split '\s+')[0]) {
			throw "Checksum mismatch: $name"
		}
	}
	$file
}

Save-Download 'SHA512-SUMS.txt' | Out-Null

$exe = Join-Path $Destination "$editor\${editor}_console.exe"
if (-not (Test-Path $exe)) {
	$zip = Save-Download "$editor.zip"
	[System.IO.Compression.ZipFile]::ExtractToDirectory($zip, $Destination)
	Remove-Item $zip
}

$target = Join-Path $TemplatesPath "$version.stable.mono"
if (-not (Test-Path (Join-Path $target 'windows_release_x86_64.exe'))) {
	$tpz = Save-Download $templates
	New-Item -ItemType Directory -Force $target | Out-Null
	# Only what a 64-bit Windows export needs: all of them take several gigabytes.
	$archive = [System.IO.Compression.ZipFile]::OpenRead($tpz)
	try {
		$wanted = $archive.Entries | Where-Object {
			$_.Name -eq 'version.txt' -or $_.Name -eq 'icudt_godot.dat' -or $_.Name -like 'windows_*_x86_64*'
		}
		foreach ($entry in $wanted) {
			[System.IO.Compression.ZipFileExtensions]::ExtractToFile($entry, (Join-Path $target $entry.Name), $true)
		}
	}
	finally { $archive.Dispose() }
	Remove-Item $tpz
	Write-Host "Installed export templates in $target"
}

if (-not (Test-Path $exe)) { throw "Godot not found after installing: $exe" }
Write-Host "Godot $version is ready"
$exe
