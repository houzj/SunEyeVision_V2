<#
.SYNOPSIS
  Artifacts root cleanliness guard: reject one-off verification files dropped in artifacts\ root.

.DESCRIPTION
  Rule: artifacts root holds only build output directories (Release/Debug/obj/...) plus the
  whitelisted files below. One-off verification screenshots, commit-message drafts and temp
  scripts must go to .tmp\ instead. Any violation exits non-zero and lists the files (rule-015:
  no silent pass).

  History: on 2026-12-10 the root had 191 stray files (127 png + 41 commit-msg + temp scripts),
  all one-off verification output with no owner, accumulated over time. This guard prevents recurrence.

  NOTE: messages are intentionally ASCII-only so the script parses under both Windows PowerShell 5.1
  (GBK codepage) and PowerShell 7 regardless of file encoding.

.PARAMETER Root
  artifacts directory, default <repo>\artifacts.

.PARAMETER Quiet
  Suppress the success message.
#>
[CmdletBinding()]
param(
    [string]$Root = '',
    [switch]$Quiet
)

$ErrorActionPreference = 'Stop'

# Derive script dir from the script path: $PSScriptRoot is empty under Windows PowerShell 5.1 -File.
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
if ([string]::IsNullOrEmpty($Root)) {
    $Root = Join-Path $scriptDir '..\artifacts'
}

if (-not (Test-Path -LiteralPath $Root)) {
    throw "artifacts directory not found: $Root"
}
$artifacts = (Resolve-Path -LiteralPath $Root).Path

# artifacts root holds ONLY Release\ and Debug\ directories, and NO files.
# Everything else has a defined home: compile cache -> .builds\, evidence -> docs/07-工具逆向\,
# one-off verification output -> .tmp\. Adding a whitelist entry requires a concrete reason.
# pack-release.lock: concurrency lock created by installer/Pack-Release.ps1:49 in artifacts\ root
# before the layout guard runs; it is build tooling state, not a stray verification artifact.
$allowedFiles = @('pack-release.lock')
$allowedDirs = @('Release', 'Debug')

$violations = New-Object System.Collections.Generic.List[string]
Get-ChildItem -LiteralPath $artifacts -File | ForEach-Object {
    if ($allowedFiles -notcontains $_.Name) {
        $violations.Add("file: $($_.Name)")
    }
}
Get-ChildItem -LiteralPath $artifacts -Directory | ForEach-Object {
    if ($allowedDirs -notcontains $_.Name) {
        $violations.Add("dir:  $($_.Name)")
    }
}

if ($violations.Count -gt 0) {
    $list = $violations -join "`n  "
    Write-Error "artifacts root must contain only Release\ and Debug\ directories. Found $($violations.Count) violation(s):`n  $list"
    exit 1
}

if (-not $Quiet) {
    Write-Host "[ArtifactsLayout] OK: artifacts root has only Release\ and Debug\."
}
exit 0
