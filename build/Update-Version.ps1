<#
.SYNOPSIS
  Setzt VersionPrefix in den Directory.Build.props auf <Base>.<Jahr>.<Monat>.<Tag>.
  Entspricht "AssemblyBuildInfoUpdater.exe -date:<Base> <Datei>" fuer *.props.
.PARAMETER Base
  Hauptversion. Ohne Angabe wird die erste Stelle der vorhandenen Version beibehalten.
.PARAMETER Path
  Zu bearbeitende Dateien. Standard: alle Directory.Build.props unterhalb des Repo-Roots.
#>
param(
    [int]$Base = 0,
    [string[]]$Path
)

$ErrorActionPreference = 'Stop'

if (-not $Path) {
    $root = Split-Path -Parent $PSScriptRoot
    $Path = Get-ChildItem -Path $root -Filter Directory.Build.props -Recurse |
        Where-Object { $_.FullName -notmatch '\\(bin|obj|Libs80)\\' } |
        ForEach-Object FullName
}

$now = Get-Date
$pattern = '(<VersionPrefix>)([^<]*)(</VersionPrefix>)'

foreach ($file in $Path) {
    $bytes = [IO.File]::ReadAllBytes($file)
    $hasBom = $bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
    $text = [IO.File]::ReadAllText($file)
    $m = [regex]::Match($text, $pattern)
    if (-not $m.Success) { continue }

    $b = $Base
    if ($b -le 0) { $b = [int]($m.Groups[2].Value.Split('.')[0]) }

    $version = '{0}.{1}.{2}.{3}' -f $b, $now.Year, $now.Month, $now.Day
    $new = [regex]::Replace($text, $pattern, ('${1}' + $version + '${3}'))

    if ($new -ne $text) {
        [IO.File]::WriteAllText($file, $new, (New-Object System.Text.UTF8Encoding($hasBom)))
    }
    Write-Host "$file -> $version"
}
