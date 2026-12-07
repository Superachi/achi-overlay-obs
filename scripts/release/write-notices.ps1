# Writes THIRD-PARTY-NOTICES.txt, which is released with the app.
# Usage: .\scripts\release\write-notices.ps1
[CmdletBinding()]
param(
	[switch]$Help,
	[string]$GodotPath = 'D:\Documents\Godot\GodotExe\godot-mono.exe',
	[string]$PackagesPath = "$env:USERPROFILE\.nuget\packages",
	[string]$ProjectPath
)

$ErrorActionPreference = 'Stop'

if ($Help) {
	Write-Host @'
Writes THIRD-PARTY-NOTICES.txt in the project from the licence texts of what the
app ships: Godot (asked from Godot itself), the .NET runtime, SkiaSharp and Skia
(from their NuGet packages) and Font Awesome Free. Run it after upgrading one of
them, after an export, so the packages are there.

Usage:
  .\scripts\release\write-notices.ps1 [options]

Options:
  -GodotPath     Use a different Godot executable
  -PackagesPath  The NuGet packages folder
  -ProjectPath   Write for a different checkout
  -Help          Show this text

Example:
  .\scripts\release\write-notices.ps1
'@
	return
}

if (-not (Test-Path $GodotPath)) { throw "Godot not found: $GodotPath" }
if (-not $ProjectPath) { $ProjectPath = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent }
$ProjectPath = (Resolve-Path $ProjectPath).ProviderPath

$utf8 = New-Object System.Text.UTF8Encoding $false
$text = New-Object System.Text.StringBuilder

function Add-Section([string]$title, [string[]]$files) {
	$null = $text.Append("`n$('=' * 80)`n$title`n$('=' * 80)`n`n")
	foreach ($file in $files) {
		if (-not (Test-Path $file)) { throw "Licence file not found: $file" }
		$null = $text.Append([System.IO.File]::ReadAllText($file).TrimEnd()).Append("`n`n")
	}
}

# Godot reports its own licence and those of the libraries built into it.
$temp = Join-Path ([System.IO.Path]::GetTempPath()) "notices-$PID"
New-Item -ItemType Directory -Force $temp | Out-Null
try {
	$godotText = Join-Path $temp 'godot.txt'
	[System.IO.File]::WriteAllText("$temp\project.godot", "config_version=5`n", $utf8)
	[System.IO.File]::WriteAllText("$temp\notices.gd", @'
extends SceneTree

func _init() -> void:
	var out := FileAccess.open("res://godot.txt", FileAccess.WRITE)
	out.store_line(Engine.get_license_text())
	out.store_line("Third-party components of Godot\n")
	for component in Engine.get_copyright_info():
		out.store_line(component.name)
		for part in component.parts:
			for holder in part.copyright:
				out.store_line("  (c) " + holder)
			out.store_line("  License: " + part.license)
		out.store_line("")
	var licenses := Engine.get_license_info()
	for license in licenses:
		out.store_line("--- " + license + " ---\n")
		out.store_line(licenses[license])
	quit()
'@, $utf8)
	$arguments = @('--headless', '--path', "`"$temp`"", '--script', 'res://notices.gd')
	$godot = Start-Process $GodotPath -ArgumentList $arguments -NoNewWindow -PassThru
	$null = $godot.Handle  # Without this, ExitCode is empty on Windows PowerShell 5.1.
	$godot.WaitForExit()
	# A failed run could leave a list that is only partly written.
	if ($godot.ExitCode -ne 0 -or -not (Test-Path $godotText)) {
		throw "Godot did not write its licences (exit code $($godot.ExitCode))."
	}
	Add-Section 'Godot Engine' $godotText
}
finally {
	Remove-Item $temp -Recurse -Force -ErrorAction SilentlyContinue
}

$project = Get-Content (Join-Path $ProjectPath 'AchiOverlayOBS.csproj') -Raw
if ($project -notmatch 'Include="SkiaSharp" Version="([^"]+)"') { throw 'No SkiaSharp version in the .csproj.' }
$skia = $Matches[1]

# The newest .NET 8 runtime that an export has downloaded.
$runtimes = Join-Path $PackagesPath 'microsoft.netcore.app.runtime.win-x64'
$runtime = Get-ChildItem $runtimes -Directory -Filter '8.*' |
	Sort-Object { [version]$_.Name } | Select-Object -Last 1
if (-not $runtime) { throw "No .NET 8 runtime in $runtimes. Export once first." }

Add-Section '.NET runtime' "$($runtime.FullName)\LICENSE.TXT", "$($runtime.FullName)\THIRD-PARTY-NOTICES.TXT"
Add-Section 'SkiaSharp and Skia' "$PackagesPath\skiasharp\$skia\LICENSE.txt",
	"$PackagesPath\skiasharp.nativeassets.win32\$skia\THIRD-PARTY-NOTICES.txt"
Add-Section 'Font Awesome Free (icons, recoloured and resized)' (
	Join-Path $ProjectPath 'frontend\ui\theme\icons\LICENSE.txt')

$header = "AchiOverlayOBS is built with the software and art below, under these licences.`n"
$output = Join-Path $ProjectPath 'THIRD-PARTY-NOTICES.txt'
[System.IO.File]::WriteAllText($output, ($header + $text.ToString()).Replace("`r`n", "`n"), $utf8)
Write-Host "Wrote $output ($([math]::Round((Get-Item $output).Length / 1KB)) KB)"
