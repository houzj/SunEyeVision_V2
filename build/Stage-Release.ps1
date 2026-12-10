<#
.SYNOPSIS
  按 deploy-manifest.json 从运行目录组装一份干净的发布快照（stage）。

.DESCRIPTION
  分工：
    artifacts\Release\<程序>\   运行与调试用工作目录（允许被运行污染）
    artifacts\stage\<配置>\<程序>\  交付/出包唯一来源（每次重建，白名单）
  组装后调用 Verify-Release.ps1 校验 stage，违规即失败（rule-015 不静默）。

.PARAMETER Configuration
  Release（默认）或 Debug。

.PARAMETER Source
  运行目录，默认 artifacts\<Configuration>\SunEyeVision。

.PARAMETER Destination
  快照目录，默认 artifacts\stage\<Configuration>\SunEyeVision。
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Release',
    [string]$Source,
    [string]$Destination
)

$ErrorActionPreference = 'Stop'

$repo = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$manifestPath = Join-Path $PSScriptRoot 'deploy-manifest.json'
if (-not (Test-Path $manifestPath)) { throw "清单不存在: $manifestPath" }
$manifest = Get-Content $manifestPath -Raw -Encoding UTF8 | ConvertFrom-Json

# 出包前先守卫 artifacts 根目录整洁：散落的一次性验证文件必须归位，不得混进发布链。
$layoutGuard = Join-Path $PSScriptRoot 'Verify-ArtifactsLayout.ps1'
& $layoutGuard -Root (Join-Path $repo 'artifacts') -Quiet
if ($LASTEXITCODE -ne 0) { throw 'artifacts 根目录整洁守卫未通过，拒绝出包（先清理散落文件）。' }

if (-not $Source) { $Source = Join-Path $repo "artifacts\$Configuration\SunEyeVision" }
if (-not $Destination) { $Destination = Join-Path $repo "artifacts\stage\$Configuration\SunEyeVision" }
if (-not (Test-Path $Source)) { throw "运行目录不存在: $Source" }

Write-Output "源目录: $Source"
Write-Output "目标:   $Destination"

if (Test-Path $Destination) { Remove-Item $Destination -Recurse -Force }
New-Item -ItemType Directory -Path $Destination -Force | Out-Null

$copied = 0
$skipped = 0

# 1 根级文件（按扩展名白名单）
foreach ($pattern in $manifest.rootFiles) {
    Get-ChildItem $Source -Filter $pattern -File -ErrorAction SilentlyContinue | ForEach-Object {
        Copy-Item $_.FullName -Destination $Destination -Force
        $copied++
    }
}

# 2 根级程序集（本产品与第三方全部保留在根；.NET 10 宿主只按应用目录解析依赖，
#   拆到子目录会导致启动即 FileNotFound，详见方案文档 §T8 说明）
Get-ChildItem $Source -Filter '*.dll' -File | ForEach-Object {
    Copy-Item $_.FullName -Destination $Destination -Force
    $copied++
}

# 3 目录（白名单整目录复制）
foreach ($dir in $manifest.rootDirs) {
    $from = Join-Path $Source $dir
    if (-not (Test-Path $from)) { continue }
    $to = Join-Path $Destination $dir
    New-Item -ItemType Directory -Path $to -Force | Out-Null
    Copy-Item (Join-Path $from '*') -Destination $to -Recurse -Force -ErrorAction SilentlyContinue
}

# 4 runtimes 仅保留 win
$rt = Join-Path $Destination 'runtimes'
if (Test-Path $rt) {
    foreach ($rid in $manifest.excludeRuntimes) {
        $p = Join-Path $rt $rid
        if (Test-Path $p) { Remove-Item $p -Recurse -Force }
    }
}

# 5 禁入项清理
foreach ($pattern in $manifest.excludeFiles) {
    Get-ChildItem $Destination -Recurse -Filter $pattern -File -ErrorAction SilentlyContinue | ForEach-Object {
        Remove-Item $_.FullName -Force
        $skipped++
    }
}
foreach ($dir in $manifest.excludeDirs) {
    $p = Join-Path $Destination $dir
    if (Test-Path $p) { Remove-Item $p -Recurse -Force }
}

$files = Get-ChildItem $Destination -Recurse -File
$sizeMB = [math]::Round((($files | Measure-Object -Property Length -Sum).Sum / 1MB), 1)
Write-Output "组装完成: 复制 $copied 项 / 清理 $skipped 项 / 快照 $($files.Count) 文件 / $sizeMB MB"

$report = [ordered]@{
    configuration = $Configuration
    source = $Source
    destination = $Destination
    stagedAt = (Get-Date).ToString('yyyy-MM-dd HH:mm:ss')
    fileCount = $files.Count
    sizeMB = $sizeMB
}
$report | ConvertTo-Json | Set-Content (Join-Path $Destination 'stage-report.json') -Encoding UTF8

# 6 校验快照（子进程执行，避免 exit 终止当前会话）
$verify = Join-Path $PSScriptRoot 'Verify-Release.ps1'
$proc = Start-Process -FilePath 'powershell' -ArgumentList @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', $verify, '-Root', $Destination) -Wait -PassThru -NoNewWindow
if ($proc.ExitCode -ne 0) { throw "快照校验失败（见上方违规清单）" }
Write-Output "快照可用: $Destination"
