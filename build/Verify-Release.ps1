<#
.SYNOPSIS
  发布目录白名单校验：拦截可再生成物、非目标平台文件与不完整模块包。

.DESCRIPTION
  规则来源：原厂 Applications 布局（根 34 文件 / 8 dll / 0 pdb，脚本产物归 GlobalUserScript\）。
  违规一律以非 0 退出码结束，不静默放过（rule-015）。

.PARAMETER Root
  发布目录，默认 artifacts\Release\SunEyeVision。
#>
[CmdletBinding()]
param(
    [string]$Root = (Join-Path $PSScriptRoot '..\artifacts\Release\SunEyeVision')
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path $Root)) {
    throw "发布目录不存在: $Root"
}

$root = (Resolve-Path $Root).Path
$violations = New-Object System.Collections.Generic.List[string]

# 1 根目录不得出现脚本编译产物与调试符号
Get-ChildItem $root -Filter 'GlobalUserScript_*.dll' -File | ForEach-Object {
    $violations.Add("根目录存在脚本编译产物（应归 GlobalUserScript\）: $($_.Name)")
}
Get-ChildItem $root -Filter '*.pdb' -File | ForEach-Object {
    $violations.Add("根目录存在调试符号: $($_.Name)")
}
# 根目录只允许产品资源图 WelcomePage.GIF；验证截图（shot-*/vm-* 等）不得混进发布包。
Get-ChildItem $root -File | Where-Object { $_.Extension -in '.png', '.jpg', '.bmp', '.gif' -and $_.Name -ne 'WelcomePage.GIF' } | ForEach-Object {
    $violations.Add("根目录存在非产品图片（验证截图应写 .tmp\）: $($_.Name)")
}

# 2 不得出现 NuGet 语言资源目录
$langDirs = 'cs', 'de', 'es', 'fr', 'it', 'ja', 'ko', 'pl', 'pt-BR', 'ru', 'tr', 'zh-Hans', 'zh-Hant'
foreach ($lang in $langDirs) {
    if (Test-Path (Join-Path $root $lang)) {
        $violations.Add("存在 NuGet 语言资源目录: $lang")
    }
}

# 3 runtimes 只允许 win 目标
$runtimes = Join-Path $root 'runtimes'
if (Test-Path $runtimes) {
    Get-ChildItem $runtimes -Directory | Where-Object { $_.Name -ne 'win' } | ForEach-Object {
        $violations.Add("runtimes 含非 Windows 平台目录: $($_.Name)")
    }
}

# 4 模块包自包含：<模块>Cs.dll + ToolItemInfo.xml 必须同目录
$moduleRoot = Join-Path $root 'Module(sp)\x64'
$moduleCount = 0
if (Test-Path $moduleRoot) {
    $packages = Get-ChildItem $moduleRoot -Directory | ForEach-Object { Get-ChildItem $_.FullName -Directory }
    foreach ($pkg in $packages) {
        $name = $pkg.Name
        $hasShellDll = Test-Path (Join-Path $pkg.FullName ($name + 'Cs.dll'))
        $hasShellXml = Test-Path (Join-Path $pkg.FullName ($name + 'Cs.xml'))
        $hasInfo = Test-Path (Join-Path $pkg.FullName 'ToolItemInfo.xml')
        if (-not ($hasShellDll -or $hasShellXml -or $hasInfo)) { continue }
        $moduleCount++
        if (-not $hasShellDll -and -not $hasShellXml) { $violations.Add("模块包缺实现与声明（$name Cs.dll / Cs.xml 均无）: $($pkg.Parent.Name)\$name") }
        if (-not $hasInfo) { $violations.Add("模块包缺 ToolItemInfo.xml: $($pkg.Parent.Name)\$name") }
    }
}

# 5 摘要
$files = Get-ChildItem $root -Recurse -File
$totalMB = [math]::Round((($files | Measure-Object -Property Length -Sum).Sum / 1MB), 1)
$rootDll = (Get-ChildItem $root -Filter '*.dll' -File).Count
$rootPdb = (Get-ChildItem $root -Filter '*.pdb' -File).Count

Write-Output "发布目录: $root"
Write-Output "文件数: $($files.Count)  体积: $totalMB MB  根 dll: $rootDll  根 pdb: $rootPdb  模块包: $moduleCount"

if ($violations.Count -eq 0) {
    Write-Output "校验通过：0 违规"
    exit 0
}

Write-Output "校验失败：$($violations.Count) 项违规"
$violations | ForEach-Object { Write-Output ("  - " + $_) }
exit 1
