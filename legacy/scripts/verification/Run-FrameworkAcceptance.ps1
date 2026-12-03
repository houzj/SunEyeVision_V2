#requires -Version 5.1
<#
    框架能力验收总入口（一次性跑完所有能力域，输出通过/失败矩阵）
    用法：
      powershell -ExecutionPolicy Bypass -File scripts\verification\Run-FrameworkAcceptance.ps1
      powershell -ExecutionPolicy Bypass -File scripts\verification\Run-FrameworkAcceptance.ps1 -Only 执行
      powershell -ExecutionPolicy Bypass -File scripts\verification\Run-FrameworkAcceptance.ps1 -SkipBuild
    约定：
      * 默认先做一次全量 Release 构建（0 错误是准入门槛），再逐域跑用例。
      * 任一域失败即整体退出码 1，并列出失败域；全部通过退出码 0。
      * 只跑已存在的能力域；用例数字以 dotnet test 的自述统计为准，不做二次推断。
#>
param(
    [string]$Only = 'All',
    [switch]$SkipBuild
)

# 外部程序（dotnet test）失败时会把诊断写到 stderr；若 Stop 会直接终止脚本，
# 因此这里用 Continue，失败与否统一由 $LASTEXITCODE 判定。
$ErrorActionPreference = 'Continue'
$root = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
Set-Location $root

$productRoot = Join-Path $root 'Release\SunEyeVision_v1.0.0\SunEyeVision'
$caseRoot = Join-Path $root '.testdata\acceptance-cases'
New-Item -ItemType Directory -Force -Path $caseRoot | Out-Null
# S2_CASE_ROOT 全局可用；S2_PRODUCT_ROOT 只对显式声明 NeedsPayload 的工程注入——
# 全局注入会让各测试工程改走 Release 载荷准入，触发哈希校验而批量失败（2026-11-29 实测）。
# 这两个变量都只对声明需要的工程注入：全局注入会改变各测试工程的用例/载荷解析，
# 导致与单独运行结果不一致（2026-11-29 实测：全局 S2_CASE_ROOT 让 UI 域 124 项失败）。
Remove-Item Env:S2_CASE_ROOT -ErrorAction SilentlyContinue
Remove-Item Env:S2_PRODUCT_ROOT -ErrorAction SilentlyContinue
# 不要通过 CLI 语言变量改变输出语言：实测会让 UI 域 124 项失败；统计一律读 trx。
# 能力域 → 用例工程（Filter 为空表示该工程全量）
$suites = @(
    @{ Domain = '契约与身份'; Suite = 'Domain';          Project = 'tests/SunEyeVision.Domain.Tests/SunEyeVision.Domain.Tests.csproj'; Filter = $null }
    @{ Domain = '契约与身份'; Suite = 'Identity';        Project = 'tests/SunEyeVision.Identity.Tests/SunEyeVision.Identity.Tests.csproj'; Filter = $null }
    @{ Domain = '方案与持久化'; Suite = 'Persistence';   Project = 'tests/SunEyeVision.Persistence.Tests/SunEyeVision.Persistence.Tests.csproj'; Filter = $null; NeedsCase = $true }
    @{ Domain = '方案与持久化'; Suite = 'CanonicalCodec';Project = 'tests/CanonicalCodec.Tests/CanonicalCodec.Tests.csproj'; Filter = $null }
    @{ Domain = '图与编辑'; Suite = 'WorkflowGraph';     Project = 'tests/SunEyeVision.WorkflowGraph.Tests/SunEyeVision.WorkflowGraph.Tests.csproj'; Filter = $null; NeedsPayload = $true; NeedsCase = $true }
    @{ Domain = '执行域'; Suite = 'Execution';           Project = 'tests/SunEyeVision.Execution.Tests/SunEyeVision.Execution.Tests.csproj'; Filter = $null }
    @{ Domain = '工具契约与算法'; Suite = 'PluginSDK';   Project = 'tests/SunEyeVision.Plugin.SDK.Tests/SunEyeVision.Plugin.SDK.Tests.csproj'; Filter = $null; NeedsPayload = $true; NeedsCase = $true }
    @{ Domain = '工具契约与算法'; Suite = 'Tools.Find';  Project = 'tests/SunEyeVision.Tools.Find.Tests/SunEyeVision.Tools.Find.Tests.csproj'; Filter = $null }
    @{ Domain = '工具契约与算法'; Suite = 'Tools.ImageProcessing'; Project = 'tests/SunEyeVision.Tools.ImageProcessing.Tests/SunEyeVision.Tools.ImageProcessing.Tests.csproj'; Filter = $null }
    @{ Domain = '工具契约与算法'; Suite = 'Tools.Inspection';      Project = 'tests/SunEyeVision.Tools.Inspection.Tests/SunEyeVision.Tools.Inspection.Tests.csproj'; Filter = $null }
    @{ Domain = '工具契约与算法'; Suite = 'Tools.Measure';         Project = 'tests/SunEyeVision.Tools.Measure.Tests/SunEyeVision.Tools.Measure.Tests.csproj'; Filter = $null }
    @{ Domain = '工具契约与算法'; Suite = 'Tools.LogicData';       Project = 'tests/SunEyeVision.Tools.LogicData.Tests/SunEyeVision.Tools.LogicData.Tests.csproj'; Filter = $null }
    @{ Domain = '工具契约与算法'; Suite = 'BlobAnalysis';          Project = 'tests/SunEyeVision.Tool.BlobAnalysis.Tests/SunEyeVision.Tool.BlobAnalysis.Tests.csproj'; Filter = $null }
    @{ Domain = '交互与界面'; Suite = 'UI.Framework';    Project = 'tests/SunEyeVision.UI.Tests/SunEyeVision.UI.Tests.csproj'; Filter = 'Scope=Framework' }
    @{ Domain = '交互与界面'; Suite = 'UI.FindTools';    Project = 'tests/SunEyeVision.UI.Tests/SunEyeVision.UI.Tests.csproj'; Filter = 'Tool=CircleFind|Tool=LineFind' }
    @{ Domain = '交互与界面'; Suite = 'CanvasProjection';Project = 'tests/SunEyeVision.CanvasProjection.Tests/SunEyeVision.CanvasProjection.Tests.csproj'; Filter = $null }
    @{ Domain = '交互与界面'; Suite = 'ShellLayout';     Project = 'tests/SunEyeVision.ShellLayout.Tests/SunEyeVision.ShellLayout.Tests.csproj'; Filter = $null; NeedsPayload = $true }
)

if ($Only -ne 'All') {
    $suites = @($suites | Where-Object { $_.Domain -like "*$Only*" -or $_.Suite -like "*$Only*" })
    if ($suites.Count -eq 0) { throw "没有匹配 -Only '$Only' 的能力域或工程。" }
}

if (-not $SkipBuild) {
    # 提交后程序集内的 commit 戳会与 HEAD 不一致，导致载荷准入报 Payload SHA mismatch；
    # 先重建 Foundation 再全量构建，避免这类假红（2026-11-29 实测）。
    Write-Host '[0/2] 重建 Foundation（消除提交戳不一致导致的载荷假红）' -ForegroundColor Cyan
    dotnet build src/Foundation/SunEyeVision.Foundation.csproj -c Release -t:Rebuild --no-restore | Out-Host
    if ($LASTEXITCODE -ne 0) { throw 'Foundation 重建失败，验收中止。' }
    Write-Host '[1/2] 全量 Release 构建（准入门槛：0 错误）' -ForegroundColor Cyan
    dotnet build SunEyeVision.slnx -c Release --no-restore | Out-Host
    if ($LASTEXITCODE -ne 0) { throw '全量 Release 构建失败，验收中止。' }
}
else {
    Write-Host '[1/2] 跳过构建（-SkipBuild）' -ForegroundColor Yellow
}

Write-Host '[2/2] 逐域运行用例' -ForegroundColor Cyan
$results = New-Object System.Collections.Generic.List[object]
foreach ($s in $suites) {
    if (-not (Test-Path $s.Project)) {
        $results.Add([pscustomobject]@{ Domain = $s.Domain; Suite = $s.Suite; Result = 'SKIP(工程不存在)'; Detail = $s.Project; Seconds = 0 })
        continue
    }
    if ($s.NeedsCase) { $env:S2_CASE_ROOT = $caseRoot } else { Remove-Item Env:S2_CASE_ROOT -ErrorAction SilentlyContinue }
    if ($s.NeedsPayload) {
        # 三个用例工程各自读不同的变量名：S2_* 给 WorkflowGraph，SUNEYE_ROOT_TEST_PAYLOAD 给
        # Plugin.SDK 的 WorkflowRunRequestTests，SUNEYE_INFRA_PRODUCT_ROOT 给 ShellLayout 的工具箱目录。
        $env:S2_PRODUCT_ROOT = $productRoot
        $env:SUNEYE_ROOT_TEST_PAYLOAD = $productRoot
        $env:SUNEYE_INFRA_PRODUCT_ROOT = $productRoot
    } else {
        Remove-Item Env:S2_PRODUCT_ROOT -ErrorAction SilentlyContinue
        Remove-Item Env:SUNEYE_ROOT_TEST_PAYLOAD -ErrorAction SilentlyContinue
        Remove-Item Env:SUNEYE_INFRA_PRODUCT_ROOT -ErrorAction SilentlyContinue
    }
    $testArgs = @('test', $s.Project, '-c', 'Release', '--no-build')
    if ($s.Filter) { $testArgs += @('--filter', $s.Filter) }
    $clock = [System.Diagnostics.Stopwatch]::StartNew()
    # 统计读 trx：与显示语言无关，也不必改动输出语言（改了会让 UI 域 124 项失败）。
    $runDir = Join-Path ([System.IO.Path]::GetTempPath()) ('accept-' + [guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $runDir -Force | Out-Null
    $testArgs += @('--results-directory', $runDir, '--logger', 'trx')
    & dotnet @testArgs *> (Join-Path $runDir 'out.log')
    $clock.Stop()
    $code = $LASTEXITCODE
    $trx = Get-ChildItem $runDir -Filter *.trx -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1
    $line = 'no-summary'
    if ($trx) {
        [xml]$doc = Get-Content $trx.FullName -Raw
        $c = $doc.TestRun.ResultSummary.Counters
        $line = "total=$($c.total) passed=$($c.passed) failed=$($c.failed) skipped=$($c.notExecuted)"
    }
    Remove-Item $runDir -Recurse -Force -ErrorAction SilentlyContinue
    $results.Add([pscustomobject]@{
        Domain = $s.Domain; Suite = $s.Suite
        Result = if ($code -eq 0) { 'PASS' } else { 'FAIL' }
        Detail = $line
        Seconds = [math]::Round($clock.Elapsed.TotalSeconds, 1)
    })
}

Write-Host ''
$results | Format-Table -AutoSize Domain, Suite, Result, Seconds
Write-Host '通过/失败统计行：'
$results | Where-Object Result -ne 'SKIP(工程不存在)' | ForEach-Object { "  {0,-22} {1}" -f $_.Suite, $_.Detail }

$failed = @($results | Where-Object Result -eq 'FAIL')
if ($failed.Count -gt 0) {
    Write-Host ("验收未通过：" + ($failed.Suite -join ', ')) -ForegroundColor Red
    exit 1
}
Write-Host '验收通过：全部能力域 0 失败。' -ForegroundColor Green
exit 0
