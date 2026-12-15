<#
.SYNOPSIS
  Replace duplicated Halcon runtime DLLs in test output dirs with NTFS hard links.

.DESCRIPTION
  Full build copies 8 Halcon DLLs (~331MB) into each of ~25 test output dirs,
  wasting ~8GB. This script makes every test-dir copy a hard link to the single
  authoritative copy in SunEyeVision.CvEngine output. Bytes are identical
  (verified by SHA256 before linking), so release-payload SHA checks are unaffected.

  Hard links share one physical file: deleting a link does not delete the source.
  If a later build replaces a link with a fresh copy, re-run this script.

  NOT hooked to the build chain: test projects depend on each other; deduping
  mid-build can leave a later project without its dll. Run after a full build.

.PARAMETER DryRun
  Report what would be deduped, make no changes.

.PARAMETER Restore
  Break hard links by copying source bytes into each test dir (undo dedupe).
#>
[CmdletBinding()]
param(
  [switch]$DryRun,
  [switch]$Restore
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$release = Join-Path $root '.builds\obj\Release'
$srcDir = Join-Path $release 'SunEyeVision.CvEngine'

$halconNames = @(
  'halcon.dll', 'halconxl.dll', 'halcondl.dll', 'halcondlxl.dll',
  'hdevenginecpp.dll', 'hdevenginecppxl.dll', 'halconcpp.dll', 'halconcppxl.dll'
)

if (-not (Test-Path -LiteralPath $srcDir)) {
  throw "Source dir not found: $srcDir (run a full Release build first)"
}

$testDirs = @(Get-ChildItem -LiteralPath $release -Directory -ErrorAction SilentlyContinue |
  Where-Object { $_.Name -like '*Tests' })
Write-Host ("Test dirs: {0}" -f $testDirs.Count)

$linked = 0; $skipped = 0; $failed = 0; $restored = 0

foreach ($name in $halconNames) {
  $src = Join-Path $srcDir $name
  if (-not (Test-Path -LiteralPath $src)) { continue }
  $srcHash = (Get-FileHash -LiteralPath $src -Algorithm SHA256).Hash

  foreach ($dir in $testDirs) {
    $dst = Join-Path $dir.FullName $name
    if (-not (Test-Path -LiteralPath $dst)) { continue }

    if ($Restore) {
      # Break link: copy source bytes over a fresh file.
      if ($DryRun) { $restored++; continue }
      try {
        Remove-Item -LiteralPath $dst -Force -ErrorAction Stop
        Copy-Item -LiteralPath $src -Destination $dst -ErrorAction Stop
        $restored++
      } catch {
        $failed++; Write-Host ("RESTORE FAIL {0} -> {1}" -f $dst, $_.Exception.Message)
      }
      continue
    }

    # Already a hard link to the same file? FileInfo LinkType / inode check via length+hash.
    $dstHash = (Get-FileHash -LiteralPath $dst -Algorithm SHA256).Hash
    if ($dstHash -ne $srcHash) {
      $failed++; Write-Host ("SKIP hash mismatch {0}" -f $dst); continue
    }
    if ($DryRun) { $linked++; continue }

    try {
      # Replace copy with hard link to authoritative source.
      Remove-Item -LiteralPath $dst -Force -ErrorAction Stop
      New-Item -ItemType HardLink -Path $dst -Target $src -ErrorAction Stop | Out-Null
      $linked++
    } catch {
      $failed++; Write-Host ("LINK FAIL {0} -> {1}" -f $dst, $_.Exception.Message)
    }
  }
}

if ($Restore) {
  Write-Host ("Restored copies: {0}, failed: {1}" -f $restored, $failed)
} else {
  $verb = if ($DryRun) { "Would link" } else { "Linked" }
  Write-Host ("{0}: {1}, failed: {2}" -f $verb, $linked, $failed)
}
