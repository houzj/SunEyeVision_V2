#requires -Version 5.1
<#
.SYNOPSIS
    进程看护验收脚本（F 组）。

.DESCRIPTION
    可自动化部分（本脚本断言）：
      1) 单实例：同时启动两个，进程只保留一个
      2) 启动日志：写出“看护已启动”并带上主程序名与服务名
    需桌面/人工确认部分（脚本只打印清单，不计入通过）：
      3) 托盘文案随主程序运行状态变化
      4) 托盘文案显示服务状态（未安装/已停止/运行中）
      5) “退出”菜单会先停主程序
      6) “接管”菜单能拉起主程序
#>
[CmdletBinding()]
param(
    [string]$WatchdogExe
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($WatchdogExe)) {
    $WatchdogExe = Join-Path $root 'artifacts\Release\SunEyeVision.Watchdog\SunEyeVision.Watchdog.exe'
}
if (-not (Test-Path $WatchdogExe)) {
    throw "找不到看护程序：$WatchdogExe"
}

$failed = 0
function Check([bool]$ok, [string]$message) {
    if ($ok) { Write-Host "PASS $message" } else { Write-Host "FAIL $message"; $script:failed++ }
}

# 整目录部署：缺 .runtimeconfig.json/.deps.json 进程起不来
$dir = Join-Path $env:TEMP ("sevwd-" + [Guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory -Path $dir -Force | Out-Null
Copy-Item (Join-Path (Split-Path $WatchdogExe) '*') -Destination $dir -Recurse -Force
Remove-Item (Join-Path $dir 'Watchdog.log') -Force -ErrorAction SilentlyContinue

$exe = Join-Path $dir 'SunEyeVision.Watchdog.exe'
$p1 = Start-Process -FilePath $exe -WorkingDirectory $dir -PassThru
Start-Sleep -Seconds 3
$p2 = Start-Process -FilePath $exe -WorkingDirectory $dir -PassThru
Start-Sleep -Seconds 3

$count = (Get-Process SunEyeVision.Watchdog -ErrorAction SilentlyContinue | Measure-Object).Count
Check ($count -eq 1) "1 单实例：同时启动两个后进程数=$count（期望 1）"

$log = Join-Path $dir 'Watchdog.log'
$content = if (Test-Path $log) { Get-Content $log -Raw -Encoding UTF8 } else { '' }
Check ($content -match '看护已启动') '2 启动日志写出“看护已启动”'
Check ($content -match 'SunEyeVision.Host' -and $content -match 'SunEyeVisionServer') '2 启动日志带上主程序名与服务名'

Stop-Process -Name SunEyeVision.Watchdog -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 500
try { [System.IO.Directory]::Delete($dir, $true) } catch { }

Write-Host ''
Write-Host '需人工/桌面确认（不计入本脚本通过项）：'
Write-Host '  [ ] 3 托盘文案随主程序运行状态变化'
Write-Host '  [ ] 4 托盘文案显示服务状态（未安装/已停止/运行中）'
Write-Host '  [ ] 5 “退出”菜单先停主程序再退出'
Write-Host '  [ ] 6 “接管”菜单拉起主程序'
Write-Host ''

if ($failed -eq 0) { Write-Host 'ALL PASS（可自动化部分）'; exit 0 }
Write-Host "FAILED=$failed"
exit 2
