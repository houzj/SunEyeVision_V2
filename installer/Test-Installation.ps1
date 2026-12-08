[CmdletBinding()]
param([Parameter(Mandatory)][string]$SetupPath, [Parameter(Mandatory)][string]$EvidencePath, [string]$ExpectedVersion, [switch]$Force)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
if ($env:SUNEYEVISION_ACCEPTANCE_VM -ne '1') { throw '仅可在隔离验收 VM 使用；在 VM 设置 SUNEYEVISION_ACCEPTANCE_VM=1。' }

# 验收会安装同一个 AppId 的副本再卸载，卸载会移除该 AppId 的快捷方式与卸载登记。
# 因此本机若已有正式安装，必须先卸载或加 -Force 明确接受影响，避免把在用安装的入口清掉。
$existing = @(Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*',
    'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*' -ErrorAction SilentlyContinue |
    Where-Object { $_.DisplayName -like 'SunEyeVision*' })
if ($existing.Count -and !$Force) {
    throw ("本机已有 SunEyeVision 安装（{0}），验收卸载会移除其快捷方式与卸载登记。请先卸载，或加 -Force 明确接受。" -f ($existing[0].DisplayName))
}

# v2 安装验收：产品是多进程形态，安装后必须同时满足
#   1) 主程序目录含 SunEyeVision.exe 与双进程服务端 SunEyeVision.Server.exe、Module(sp)
#   2) 日志服务在与主程序同级的 SunEyeVision.LogService 目录（宿主按 ..\SunEyeVision.LogService 定位）
#   3) 启动主程序后，日志服务进程确实从该兄弟目录被拉起（伴随进程证据）
#   4) 文件关联指向本次安装目录，卸载后两个目录都被清理
$target = Join-Path ([IO.Path]::GetTempPath()) ('SunEyeVision-acceptance-' + [guid]::NewGuid().ToString('N'))
$uninstaller = Join-Path $target 'unins000.exe'
$logServiceDir = [IO.Path]::GetFullPath((Join-Path $target '..\SunEyeVision.LogService'))
$evidence = [ordered]@{install = $false; layout = $false; launch = $false; companion = $false; association = $false; uninstall = $false }

function Run-InstallerProcess([string]$Executable, [string[]]$Arguments, [int]$TimeoutMs = 180000) {
    $process = Start-Process -FilePath $Executable -ArgumentList $Arguments -PassThru -WindowStyle Hidden
    if (!$process.WaitForExit($TimeoutMs)) { $process.Kill(); throw "进程超时：$Executable" }
    if ($process.ExitCode -ne 0) { throw "进程退出码 $($process.ExitCode)：$Executable" }
}

try {
    # ---- 安装（静默，装到独立目录）----
    Run-InstallerProcess $SetupPath @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', '/SP-', "/DIR=`"$target`"") 480000

    $exe = Join-Path $target 'SunEyeVision.exe'
    $serverExe = Join-Path $target 'SunEyeVision.Server.exe'
    $logServiceExe = Join-Path $logServiceDir 'SunEyeVision.LogService.exe'
    $evidence.install = Test-Path $exe
    if (!$evidence.install) { throw '安装后未找到主程序。' }

    $evidence.layout = (Test-Path $serverExe) -and (Test-Path $logServiceExe) -and (Test-Path (Join-Path $target 'Module(sp)'))
    if (!$evidence.layout) {
        throw ("安装布局不完整：Server={0} LogService={1} Module(sp)={2}" -f (Test-Path $serverExe), (Test-Path $logServiceExe), (Test-Path (Join-Path $target 'Module(sp)')))
    }

    $fileVersion = (Get-Item $exe).VersionInfo.FileVersion
    $productVersion = (Get-Item $exe).VersionInfo.ProductVersion
    if ([string]::IsNullOrWhiteSpace($fileVersion) -or $fileVersion -notmatch '^\d+\.\d+\.\d+\.\d+$') { throw "安装后的文件版本异常：$fileVersion" }
    if ($ExpectedVersion -and !$productVersion.StartsWith($ExpectedVersion)) { throw "安装版本与发布版本不一致：$productVersion 期望 $ExpectedVersion" }

    # ---- 启动主程序，检查伴随日志服务是否被拉起 ----
    $app = Start-Process -FilePath $exe -WorkingDirectory $target -PassThru
    try {
        $deadline = (Get-Date).AddSeconds(60)
        while ((Get-Date) -lt $deadline) {
            Start-Sleep -Seconds 2
            if ($app.HasExited) { break }
            $companion = Get-Process -Name 'SunEyeVision.LogService' -ErrorAction SilentlyContinue |
                Where-Object { $_.Path -and ([IO.Path]::GetFullPath($_.Path)).StartsWith($logServiceDir, [StringComparison]::OrdinalIgnoreCase) }
            if ($companion) { $evidence.companion = $true; break }
        }
        $evidence.launch = -not $app.HasExited
        if (!$evidence.launch) { throw "主程序启动后立即退出，退出码 $($app.ExitCode)。" }
        if (!$evidence.companion) { throw '主程序已启动但未从兄弟目录拉起日志服务进程。' }
    } finally {
        Get-Process -Name 'SunEyeVision', 'SunEyeVision.Server', 'SunEyeVision.LogService' -ErrorAction SilentlyContinue |
            Where-Object { $_.Path -and (([IO.Path]::GetFullPath($_.Path)).StartsWith($target, [StringComparison]::OrdinalIgnoreCase) -or
                    ([IO.Path]::GetFullPath($_.Path)).StartsWith($logServiceDir, [StringComparison]::OrdinalIgnoreCase)) } |
            Stop-Process -Force -ErrorAction SilentlyContinue
        Start-Sleep -Seconds 3
    }

    # ---- 文件关联 ----
    $progId = 'SunEyeVision.SolutionFile'
    $registry = Get-Item "HKCU:/Software/Classes/$progId/shell/open/command" -ErrorAction SilentlyContinue
    $evidence.association = $null -ne $registry -and $registry.GetValue('') -eq "`"$exe`" `"%1`""
    if (!$evidence.association) { throw '安装器文件关联未指向本次安装目录。' }
} finally {
    # ---- 卸载 ----
    if (Test-Path $uninstaller) {
        try { Run-InstallerProcess $uninstaller @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART') } catch { Write-Warning "卸载失败：$($_.Exception.Message)" }
        Start-Sleep -Seconds 5
        $evidence.uninstall = !(Test-Path (Join-Path $target 'SunEyeVision.exe')) -and !(Test-Path (Join-Path $logServiceDir 'SunEyeVision.LogService.exe'))
    }
    $evidence | ConvertTo-Json | Set-Content -LiteralPath $EvidencePath -Encoding utf8
}
if ($evidence.Values -contains $false) { throw '安装验收存在失败项。' }
