#requires -Version 5.1
<#
    证据随码门禁：不允许在代码里写「按原厂 / 与原件一致 / 原厂就是这样」这类断言却没有出处。
    判定口径：
      * 只扫代码（src/**、tools/**、tests/** 下的 .cs/.xaml），不扫文档；
      * 文件里出现断言词时，同一文件必须出现至少一处 `文件:行号` 形式的引用
        （例如 IMVSCircleFindModuDisplay.xml:34、DiagramItem.xaml.cs:471-484）；
      * 没有引用即判该文件不合格，退出码 1。
    用法：
      powershell -ExecutionPolicy Bypass -File scripts\verification\Assert-EvidenceCitations.ps1            # 只看本次改动
      powershell -ExecutionPolicy Bypass -File scripts\verification\Assert-EvidenceCitations.ps1 -All       # 全仓扫描（存量清理用）
      powershell -ExecutionPolicy Bypass -File scripts\verification\Assert-EvidenceCitations.ps1 -Files a.cs,b.xaml
#>
param(
    [switch]$All,
    [string[]]$Files
)

$ErrorActionPreference = 'Stop'
$root = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
Set-Location $root

# 断言词：写代码时最容易被当成"已对齐"的口头结论
$assertion = '按原厂|与原厂一致|与原件一致|原厂就是这样|和\s*VM\s*一样|与原厂同构|原厂同义'
# 出处形式：文件 + 行号（允许行号区间）
$citation = '[A-Za-z0-9_\-./\\]+\.(cs|xaml|xml|json|md)\s*:\s*\d+'

$targets = @()
if ($Files) {
    $targets = $Files
}
elseif ($All) {
    $targets = Get-ChildItem -Recurse -File -Include *.cs,*.xaml -Path src,tools,tests -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -notmatch '\\(obj|bin|build_temp|_wpftmp)\\' } |
        ForEach-Object { $_.FullName.Substring($root.Length + 1) }
}
else {
    $changed = & git diff --name-only; $staged = & git diff --cached --name-only
    $targets = @($changed + $staged) | Sort-Object -Unique |
        Where-Object { $_ -match '^(src|tools|tests)[\\/]' -and $_ -match '\.(cs|xaml)$' }
}

$violations = @()
foreach ($file in $targets) {
    if (-not (Test-Path $file)) { continue }
    $text = [System.IO.File]::ReadAllText((Resolve-Path $file), [System.Text.UTF8Encoding]::new($false))
    if ($text -notmatch $assertion) { continue }
    if ($text -match $citation) { continue }
    $hits = @()
    $line = 0
    foreach ($row in ($text -split "`r?`n")) {
        $line++
        if ($row -match $assertion) { $hits += ("{0}:{1}" -f $file, $line) }
    }
    $violations += [pscustomobject]@{ File = $file; Lines = ($hits -join ', ') }
}

if ($violations.Count -eq 0) {
    Write-Host ("证据随码门禁通过：扫描 {0} 个文件，无缺少出处的原厂断言。" -f @($targets).Count) -ForegroundColor Green
    exit 0
}

Write-Host ("证据随码门禁未通过：{0} 个文件写了原厂断言但没有 `文件:行号` 出处。" -f $violations.Count) -ForegroundColor Red
$violations | ForEach-Object { Write-Host ("  {0}`n    {1}" -f $_.File, $_.Lines) -ForegroundColor Yellow }
Write-Host '处置：补上原厂出处行号，或把结论改成"待取证"并删除断言措辞。' -ForegroundColor Yellow
exit 1
