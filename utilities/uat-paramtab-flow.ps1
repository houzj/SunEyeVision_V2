# SunEyeVision param-tab UAT flow (ASCII-only source; refs/tool passed as params)
# Usage: powershell -NoProfile -ExecutionPolicy Bypass -File utilities\uat-paramtab-flow.ps1 `
#          -GeneralBtnRef '@sXXXX:eN' -ToolX 247 -ToolY 232 -Tool "CircleCircleMeasure"
# Flow: close -> launch -> click general solution (by ref) -> expand toolbox -> drag node -> verify -> screenshot -> log
param(
    [string]$GeneralBtnRef = "",
    [int]$ToolX = 247,
    [int]$ToolY = 245,
    [string]$Tool = "CircleCircleMeasure",
    [switch]$SkipClose
)

[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$ErrorActionPreference = 'Continue'
$bin = '"E:\SunEyeVision_V2\.tools\agent-desktop\agent-desktop.cmd"'
$exe = "D:\MyWork\SunEyeVision_V2\artifacts\Release\SunEyeVision\SunEyeVision.exe"
$shots = "D:\MyWork\SunEyeVision_V2\.tmp\uat"

function Step([string]$name) { Write-Host "`n=== $name ===" -ForegroundColor Cyan }
function AD([string]$cmdline) { Invoke-Expression ("& " + $bin + " " + $cmdline) 2>&1 }

if (-not $SkipClose) {
    Step "0. Close old SunEyeVision"
    AD "close-app SunEyeVision.exe" | Select-Object -First 2
    Start-Sleep -Seconds 2
}

Step "1. Launch + activate"
AD ("launch " + $exe + " --activate") | Select-Object -First 3
Start-Sleep -Seconds 7
AD "list-windows" | Select-String "SunEyeVision" | Select-Object -First 3

Step "2. Find + click general solution button"
# find --role button returns e1=general solution, e2=locating, e3=defect, e4=recognition (verified)
$findOut = (AD "find --app SunEyeVision.exe --role button" | Out-String)
$refMatch = [regex]::Match($findOut, '@s[a-z0-9]+:e(\d+)')
if ($refMatch.Success) {
    $btnRef = '@s' + ([regex]::Match($findOut, '@s([a-z0-9]+):').Groups[1].Value) + ':e1'
    Write-Host "General solution button ref=$btnRef"
    AD ("click '" + $btnRef + "' -w list --wait-timeout 15000") | Select-Object -First 3
} else {
    Write-Host "ERROR: could not find button ref"
}
Start-Sleep -Seconds 5
AD "list-windows" | Select-String "SunEyeVision" | Select-Object -First 3

Step "3. Expand toolbox group (headed click at 305,359)"
# Screen coords verified 2026-12-12: main window at (277,136) 1366x768;
# Measurement group UIA bounds (279,334) 52x50; clicking (305,359) opens popup menu.
# Popup tool items (SCREEN coords): line-circle(210,245) circle-circle(247,245) point-point(283,245)
#   point-line(210,285) line-line(247,285) point-circle(283,285)
#   angle(210,325) line-angle(247,325) reference(283,325)
# IMPORTANT: popup menu closes on focus loss; UIA find/screenshot calls steal focus.
# NOTE: drag/double-click at these coords has NOT yet successfully added a node
#       (WPF self-drawn popup, focus-sensitive). This step is UNRESOLVED.
AD "mouse-click --headed --xy 305,359" | Select-Object -First 3
Start-Sleep -Milliseconds 600

Step ("4. Drag tool to canvas from $ToolX,$ToolY to 480,380 (drop-delay 900)")
$drag = "drag --headed --from-xy $ToolX,$ToolY --to-xy 480,380 --duration 700 --drop-delay 900"
AD $drag | Select-Object -First 4
Start-Sleep -Seconds 3

Step "5. Verify node / screenshot"
AD ("screenshot --app SunEyeVision.exe " + $shots + "-after-drag.png") | Select-Object -First 2
AD "find --app SunEyeVision.exe --role textfield" | Select-Object -First 3

Step "6. Log errors"
$log = "D:\MyWork\SunEyeVision_V2\artifacts\Release\SunEyeVision\log\UI\Ui.log"
Get-Content $log -Tail 50 | Select-String -Pattern "ERROR","FirstChance" | Select-Object -Last 8
