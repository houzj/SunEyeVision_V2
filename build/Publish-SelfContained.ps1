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
    # 本仓 Directory.Build.props 把 OutDir 固定成不含 RID 的路径（artifacts/Release/<项目名>/）。
    # 后果：MSBuild 的 GenerateDepsFile 在增量判断下复用无 RID 的 deps.json（targets 只有
    # ".NETCoreApp,Version=v10.0"，没有 "/win-x64"），自包含产物启动即报
    # "Could not resolve CoreCLR path"（退出码 0x80008087）。
    # 解法：给每个工程指定独立 OutDir，让 build 在带 win-x64 的上下文重新生成 deps.json。
    # DebugType=none 同时避免跨工程 pdb 复制（MSB3030）。
    $ridOutDir = Join-Path $root ".builds/ridpublish/$([IO.Path]::GetFileNameWithoutExtension($project))/"
    $arguments = @('publish', $project, '-c', $Configuration, '-r', 'win-x64', '--self-contained', 'true',
        '-p:DebugType=none', '-p:DebugSymbols=false',
        "-p:OutDir=$ridOutDir", '-p:PublishSingleFile=false', '-o', $publishDir)
    & dotnet @arguments
    if ($LASTEXITCODE -ne 0) { throw "自包含发布失败（$project，退出码 $LASTEXITCODE）。" }
}

Invoke-Publish $entryProject $app
Invoke-Publish $logServiceProject $logServiceDir
Invoke-Publish $serverProject $app

# 核验：runtimeconfig 必须声明 includedFrameworks（自包含）。只查 coreclr.dll 是否存在是不够的
# ——上一版产物里 coreclr.dll 是旧残留、runtimeconfig 却是 "frameworks"，启动照样弹「必须安装 .NET」。
New-Item -ItemType Directory -Force $logServiceDir | Out-Null
foreach ($dir in @($app, $logServiceDir)) {
    foreach ($name in $runtimeNames) {
        if (!(Test-Path -LiteralPath (Join-Path $dir $name))) {
            throw "自包含核验失败：$dir 缺少运行时宿主 $name。请确认 publish 带 -r win-x64 --self-contained true。"
        }
    }
    $cfg = Get-ChildItem -LiteralPath $dir -Filter '*.runtimeconfig.json' -ErrorAction SilentlyContinue
    if (!$cfg) { throw "自包含核验失败：$dir 无 runtimeconfig.json" }
    foreach ($f in $cfg) {
        $text = Get-Content -LiteralPath $f.FullName -Raw
        if ($text -notmatch 'includedFrameworks') {
            throw "自包含核验失败：$($f.Name) 仍是框架依赖（只有 frameworks，无 includedFrameworks）。发布未真正 self-contained。"
        }
    }
    # deps.json 必须带 RID 目标。缺 "/win-x64" 时 hostpolicy 解析不到 CoreCLR，
    # 启动退出码 0x80008087（Could not resolve CoreCLR path），且 runtimeconfig 看着是自包含的。
    $deps = Get-ChildItem -LiteralPath $dir -Filter '*.deps.json' -ErrorAction SilentlyContinue
    foreach ($d in $deps) {
        $dtext = Get-Content -LiteralPath $d.FullName -Raw
        if ($dtext -notmatch '/win-x64') {
            throw "自包含核验失败：$($d.Name) 的 targets 缺 win-x64（RID 丢失）。请确认 Invoke-Publish 用独立 OutDir 让 deps 重新生成。"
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
