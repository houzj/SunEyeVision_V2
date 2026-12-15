<#
.SYNOPSIS
  Clear .build builds obj cache (regenerable).
.DESCRIPTION
  Full build regenerates 13GB+ of inter-project dll copies in .builds\obj.
  Safe to delete: source and artifacts/Release untouched, next build recreates it.
  NOT hooked to build chain: projects reference each other, clearing mid-build breaks them.
  Run manually / periodically. Large dirs may need multiple runs on Windows.
.PARAMETER WhatIfOnly
  Report size only, do not delete.
#>
[CmdletBinding()]
param([switch]$WhatIfOnly)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$obj = Join-Path $root '.builds\obj'

if (-not (Test-Path -LiteralPath $obj)) {
  Write-Host "obj not found: $obj"
  exit 0
}

$files = @([System.IO.Directory]::EnumerateFiles($obj, '*', [System.IO.SearchOption]::AllDirectories))
$mb = 0.0
foreach ($f in $files) { $mb += (Get-Item -LiteralPath $f -ErrorAction SilentlyContinue).Length }
$mb = $mb / 1MB

if ($WhatIfOnly) {
  Write-Host ("[dry-run] {0:N0} MB / {1} files: {2}" -f $mb, $files.Count, $obj)
  exit 0
}

Write-Host ("Before: {0:N0} MB / {1} files" -f $mb, $files.Count)
try { [System.IO.Directory]::Delete($obj, $true) } catch { }

if (Test-Path -LiteralPath $obj) {
  $left = @([System.IO.Directory]::EnumerateFiles($obj, '*', [System.IO.SearchOption]::AllDirectories)).Count
  Write-Host ("Partial: {0} files left, run again until empty (Windows large-dir behavior)." -f $left)
  exit 0
}
Write-Host "Cleared. Next full build regenerates in ~2 min."