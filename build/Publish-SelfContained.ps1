[CmdletBinding()]
param(
    [string]$Configuration = 'Release'
)

<#
.SYNOPSIS
  构建后把运行时宿主写回工作目录，恢复「可直接双击启动」的自包含 Release。

.DESCRIPTION
  背景（2026-12-10 两次踩坑的防复发）：
  普通 `dotnet build -c Release` 产出的是框架依赖程序——它的 runtimeconfig.json 写 frameworks，
  需要本机安装 .NET Desktop Runtime 才能启动。而本仓库的 Directory.Build.targets 里
  QuarantineStaleRuntimeHost 目标会在每次普通构建后，把上次自包含发布残留在输出目录的
  hostfxr.dll / hostpolicy.dll / coreclr.dll / clrjit.dll 移到 .builds/runtime-host-backups 隔离保留。

  于是出现组合陷阱：目录里既有框架依赖的 runtimeconfig，又残留（或其反：刚被隔离走）自包含宿主，
  启动器据此误判运行时来源，弹「You must install or update .NET Desktop Runtime / 缺失」。
  这不是产品缺陷，而是「工作目录被当成发布目录用」的口径混用。

  修复口径：工作目录要能脱离本机运行时启动，就必须在 build 之后再做一次
  `dotnet publish -r win-x64 --self-contained true`。publish 会以 SelfContained=true 重编，
  QuarantineStaleRuntimeHost 因条件不满足而跳过，运行时宿主随产物一起写回，目录恢复自包含。

  本脚本固化这条步骤：对主程序、日志服务、服务端三个进程依次自包含发布回工作目录，
  并逐一核验 coreclr.dll / hostfxr.dll / hostpolicy.dll / clrjit.dll 存在，缺一即报错退出（不静默）。
  官方出包仍走 installer/Pack-Release.ps1（它已内置同样的 self-contained publish 到 staging/payload），
  本脚本只服务「本地 build 完要直接启动 Release」的开发/调试回路，不改版本、不出安装包。

.PARAMETER Configuration
  配置，默认 Release。

.EXAMPLE
  pwsh -NoProfile -File build/Publish-SelfContained.ps1
#>

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$app = Join-Path $root "artifacts/$Configuration/SunEyeVision"
$logServiceDir = Join-Path $app 'LogService'

$entryProject = Join-Path $root 'host/SunEyeVision/SunEyeVision.csproj'
$logServiceProject = Join-Path $root 'host/SunEyeVision.LogService/SunEyeVision.LogService.csproj'
$serverProject = Join-Path $root 'host/SunEyeVision.Server/SunEyeVision.Server.csproj'

foreach ($project in @($entryProject, $logServiceProject, $serverProject)) {
    if (!(Test-Path -LiteralPath $project)) { throw "找不到工程：$project" }
}

# 与 Pack-Release 一致：先清掉输出目录里在跑的进程，否则 pdb/dll 被占用导致 publish 失败。
Get-Process | Where-Object { $_.Path -like "*$app*" } | Stop-Process -Force -ErrorAction SilentlyContinue
Get-Process -Name 'SunEyeVision', 'SunEyeVision.Server', 'SunEyeVision.LogService' -ErrorAction SilentlyContinue |
    Where-Object { $_.Path -like "*$([IO.Path]::DirectorySeparatorChar)artifacts*" } | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 500

Write-Host "自包含发布（$Configuration / win-x64 / self-contained）："
Write-Host "  主程序   -> $app"
Write-Host "  日志服务 -> $logServiceDir"
Write-Host "  服务端   -> $app"

$runtimeNames = @('coreclr.dll', 'hostfxr.dll', 'hostpolicy.dll', 'clrjit.dll')

function Invoke-Publish([string]$project, [string]$publishDir) {
    $arguments = @('publish', $project, '-c', $Configuration, '-r', 'win-x64', '--self-contained', 'true',
        '-p:PublishSingleFile=false', "-p:PublishDir=$publishDir/")
    & dotnet @arguments
    if ($LASTEXITCODE -ne 0) { throw "自包含发布失败（$project，退出码 $LASTEXITCODE）。" }
}

Invoke-Publish $entryProject $app
Invoke-Publish $logServiceProject $logServiceDir
Invoke-Publish $serverProject $app

# 核验：三处产物都要带齐运行时宿主，缺一即报错。这里失败通常意味着漏了 --self-contained true。
New-Item -ItemType Directory -Force $logServiceDir | Out-Null
foreach ($dir in @($app, $logServiceDir)) {
    foreach ($name in $runtimeNames) {
        if (!(Test-Path -LiteralPath (Join-Path $dir $name))) {
            throw "自包含核验失败：$dir 缺少运行时宿主 $name。请确认 publish 带 -r win-x64 --self-contained true。"
        }
    }
}
foreach ($exe in @('SunEyeVision.exe', 'SunEyeVision.Server.exe')) {
    if (!(Test-Path -LiteralPath (Join-Path $app $exe))) { throw "自包含核验失败：$app 缺少 $exe" }
}
if (!(Test-Path -LiteralPath (Join-Path $logServiceDir 'SunEyeVision.LogService.exe'))) {
    throw "自包含核验失败：$logServiceDir 缺少 SunEyeVision.LogService.exe"
}

Write-Host '自包含发布完成：三个进程目录均含 coreclr.dll / hostfxr.dll / hostpolicy.dll / clrjit.dll，可直接启动。'
Write-Host '提示：之后再运行普通 dotnet build 会再次隔离这些运行时宿主，启动前请重新执行本脚本。'
