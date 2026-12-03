#requires -Version 5.1
<#
.SYNOPSIS
    日志服务验收脚本（E 组 5 条）。

.DESCRIPTION
    在临时目录起一个独立的日志服务控制台实例（独立端口与落盘路径），逐项验证：
      1) UDP 文本落盘
      2) 按 LogLevel 过滤（DEBUG 不落）
      3) 超 FileSize 轮转
      4) 配置缺失时明确失败（不静默用默认值）
      5) 端口被占用时明确失败
    断言失败即抛异常并以非 0 退出，便于 CI 与人工复核。
#>
[CmdletBinding()]
param(
    [string]$ServiceExe
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($ServiceExe)) {
    $ServiceExe = Join-Path $root 'artifacts\Release\SunEyeVision.LogService\SunEyeVision.LogService.exe'
}
if (-not (Test-Path $ServiceExe)) {
    throw "找不到日志服务程序：$ServiceExe"
}

$failed = 0
function Check([bool]$ok, [string]$message) {
    if ($ok) { Write-Host "PASS $message" } else { Write-Host "FAIL $message"; $script:failed++ }
}

function New-WorkDir([string]$name) {
    $dir = Join-Path $env:TEMP ("sevlog-" + $name + "-" + [Guid]::NewGuid().ToString('N').Substring(0, 8))
    New-Item -ItemType Directory -Path $dir -Force | Out-Null
    return $dir
}

function Deploy([string]$dir) {
    # 必须整目录复制：exe 依赖同目录的 .runtimeconfig.json / .deps.json 与依赖库，
    # 只拷 exe + dll 会让进程起不来（表现为“什么都没发生”）。
    Copy-Item (Join-Path (Split-Path $ServiceExe) '*') -Destination $dir -Recurse -Force
}

function Write-Config([string]$dir, [int]$port, [int]$fileSizeMb, [int]$level) {
    $config = @"
[LogConfig]
FileSize=$fileSizeMb
LogLevel=$level
SaveImageFileSize=500
SaveImageFlag=0
Path=$dir
ListenPort=$port
"@
    [System.IO.File]::WriteAllText((Join-Path $dir 'LogConfig.ini'), $config, [System.Text.UTF8Encoding]::new($false))
}

function Send-Udp([int]$port, [string]$text) {
    $client = New-Object System.Net.Sockets.UdpClient
    try {
        $bytes = [System.Text.Encoding]::UTF8.GetBytes($text)
        [void]$client.Send($bytes, $bytes.Length, '127.0.0.1', $port)
    } finally { $client.Close() }
}

# 1/2 落盘 + 级别过滤
$dir = New-WorkDir 'basic'
Deploy $dir
Write-Config $dir 5597 50 2
$proc = Start-Process -FilePath (Join-Path $dir 'SunEyeVision.LogService.exe') -ArgumentList 'console' -WorkingDirectory $dir -PassThru -WindowStyle Hidden
Start-Sleep -Seconds 2
Send-Udp 5597 '<14>Dec  4 00:00:00 host app: [INFO] info-line'
Send-Udp 5597 '<11>Dec  4 00:00:00 host app: [ERROR] error-line'
Send-Udp 5597 '<15>Dec  4 00:00:00 host app: [DEBUG] debug-line'
Start-Sleep -Milliseconds 800
Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue
$log = Join-Path $dir 'SunEyeLog.log'
$content = if (Test-Path $log) { Get-Content $log -Raw -Encoding UTF8 } else { '' }
Check ($content -match 'info-line') '1 UDP 文本落盘（INFO）'
Check ($content -match 'error-line') '1 UDP 文本落盘（ERROR）'
Check (-not ($content -match 'debug-line')) '2 级别过滤生效（DEBUG 未落盘）'

# 3 轮转：FileSize=1MB，灌 1.2MB
$dir2 = New-WorkDir 'rotate'
Deploy $dir2
Write-Config $dir2 5598 1 0
$proc2 = Start-Process -FilePath (Join-Path $dir2 'SunEyeVision.LogService.exe') -ArgumentList 'console' -WorkingDirectory $dir2 -PassThru -WindowStyle Hidden
Start-Sleep -Seconds 2
$line = '<14>' + ('x' * 1000)
for ($i = 0; $i -lt 1200; $i++) { Send-Udp 5598 $line }
Start-Sleep -Seconds 2
Stop-Process -Id $proc2.Id -Force -ErrorAction SilentlyContinue
$archives = Get-ChildItem $dir2 -Filter 'SunEyeLog_*.log' -ErrorAction SilentlyContinue
Check ($archives.Count -ge 1) "3 超过 FileSize 后轮转（归档 $($archives.Count) 个）"

# 4 配置缺失：必须明确失败，不能用默认值静默运行
$dir3 = New-WorkDir 'noconfig'
Deploy $dir3
Remove-Item (Join-Path $dir3 'LogConfig.ini') -Force -ErrorAction SilentlyContinue
$proc3 = Start-Process -FilePath (Join-Path $dir3 'SunEyeVision.LogService.exe') -ArgumentList 'console' -WorkingDirectory $dir3 -PassThru -WindowStyle Hidden
Start-Sleep -Seconds 3
$alive = -not $proc3.HasExited
if ($alive) { Stop-Process -Id $proc3.Id -Force -ErrorAction SilentlyContinue }
Check (-not $alive) '4 配置缺失时明确失败（进程退出，不用默认值）'

# 5 端口占用：同端口再起一个实例必须失败
$dir4 = New-WorkDir 'portbusy'
Deploy $dir4
Write-Config $dir4 5599 50 2
$proc4 = Start-Process -FilePath (Join-Path $dir4 'SunEyeVision.LogService.exe') -ArgumentList 'console' -WorkingDirectory $dir4 -PassThru -WindowStyle Hidden
Start-Sleep -Seconds 2
$dir5 = New-WorkDir 'portbusy2'
Deploy $dir5
Write-Config $dir5 5599 50 2
$proc5 = Start-Process -FilePath (Join-Path $dir5 'SunEyeVision.LogService.exe') -ArgumentList 'console' -WorkingDirectory $dir5 -PassThru -WindowStyle Hidden
Start-Sleep -Seconds 3
$alive5 = -not $proc5.HasExited
Stop-Process -Id $proc4.Id -Force -ErrorAction SilentlyContinue
if ($alive5) { Stop-Process -Id $proc5.Id -Force -ErrorAction SilentlyContinue }
Check (-not $alive5) '5 端口被占用时明确失败（第二实例退出）'

foreach ($d in @($dir, $dir2, $dir3, $dir4, $dir5)) {
    try { [System.IO.Directory]::Delete($d, $true) } catch { }
}

if ($failed -eq 0) { Write-Host 'ALL PASS'; exit 0 }
Write-Host "FAILED=$failed"
exit 2
