# 声明包真源校验：modules/ 下的模块声明包是否等于原厂模块包
#
# 背景：工具审核发现 8 个包被改名、6 个包内容与原厂不同（2026-12-08 实测）。
# 本脚本把"是否对齐原厂"变成机器判定，供发布前置与批量收口使用。
#
# 用法：
#   pwsh -NoProfile -File utilities/verify-module-packages.ps1
#   pwsh -NoProfile -File utilities/verify-module-packages.ps1 -Strict   # 有差异时退出码 1
#
# 输出：.builds/audit/module-packages.csv（逐包）与 summary（终端）

[CmdletBinding()]
param(
    [string]$Root = (Split-Path -Parent $PSScriptRoot),
    [string]$OriginalRoot = 'C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64',
    [string]$OutDir,
    [switch]$Strict
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

if (!$OutDir) { $OutDir = Join-Path $Root '.builds/audit' }
New-Item -ItemType Directory -Force $OutDir | Out-Null
$csvPath = Join-Path $OutDir 'module-packages.csv'

# 已知改名包：本方目录名 → 原厂模块名（证据：原厂模块目录实测，2026-12-08）
$renameMap = @{
    'CircleFind'        = 'IMVSCircleFindModu'
    'ContourMatch'      = 'IMVSContourMatchModu'
    'LineFind'          = 'IMVSLineFindModu'
    'MedianLineFind'    = 'IMVSMedianLineFindModu'
    'PixelCountVA'      = 'IMVSPixelCountModuVA'
    'ImageSource'       = 'ImageSourceModule'
    'ImageBinarization' = 'IMVSBinaryModu'
    'ImageFixture'      = 'IMVSImageFixtureModu'
}

$keyFiles = @('{0}.xml', '{0}Algorithm.xml', '{0}AlgorithmTab.xml', '{0}Display.xml')

# 比较时对 BOM 与换行做归一：原厂包为 CRLF，仓库副本可能被 Git 归一成 LF，
# 这类差异不是内容差异，必须剔除，否则误报（2026-12-08 实测：76/85 全被判 content-diff）。
function Get-NormalizedHash([string]$path) {
    $bytes = [IO.File]::ReadAllBytes($path)
    $offset = 0
    if ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF) { $offset = 3 }
    $text = [Text.Encoding]::UTF8.GetString($bytes, $offset, $bytes.Length - $offset)
    $text = $text.Replace("`r`n", "`n").Replace("`r", "`n")
    # 命名中立与编译接缝差异（rule-026）：
    # 1) 原厂 C# 脚本模板的 `using Script.Methods;` 在产品里必须改成自有命名空间；
    # 2) 模板类声明需要 `partial` 才能与本侧生成的变量属性合并（原厂 ShellCodeFile.cs 本身即 partial）。
    # 二者归一成同一占位再比对；其余内容仍逐字比较。
    $text = $text.Replace('using Script.Methods;', 'using <script-api-namespace>;')
    $text = $text.Replace('using SunEyeVision.Tool.ShellModule.Scripting;', 'using <script-api-namespace>;')
    $text = $text.Replace('public partial class UserScript:ScriptMethods,IProcessMethods', 'class UserScript:ScriptMethods,IProcessMethods')
    $sha = [Security.Cryptography.SHA256]::Create().ComputeHash([Text.Encoding]::UTF8.GetBytes($text))
    return ([BitConverter]::ToString($sha)).Replace('-', '')
}

function Get-FileMap([string]$dir) {
    $map = @{}
    foreach ($f in Get-ChildItem $dir -File -Filter '*.xml') {
        $map[$f.Name] = Get-NormalizedHash $f.FullName
    }
    return $map
}

# 原厂模块索引
$original = @{}
if (Test-Path -LiteralPath $OriginalRoot) {
    foreach ($category in Get-ChildItem $OriginalRoot -Directory) {
        foreach ($mod in Get-ChildItem $category.FullName -Directory) {
            if (Test-Path (Join-Path $mod.FullName 'ToolItemInfo.xml')) { $original[$mod.Name] = $mod.FullName }
        }
    }
} else {
    Write-Warning "原厂模块目录不存在，仅做登记表结构检查：$OriginalRoot"
}

$rows = @()
$ourNames = @{}
foreach ($pkgDir in Get-ChildItem (Join-Path $Root 'modules') -Directory | ForEach-Object { Get-ChildItem $_.FullName -Directory }) {
    $name = $pkgDir.Name
    $ourNames[$name] = $true

    if ($renameMap.ContainsKey($name)) {
        $target = $renameMap[$name]
        $rows += [pscustomobject]@{ Package=$name; Status='renamed'; Original=$target; Detail='目录名不是原厂模块名' }
        continue
    }
    if (!$original.ContainsKey($name)) {
        $rows += [pscustomobject]@{ Package=$name; Status='not-original'; Original=''; Detail='原厂无同名模块（自建或非模块包）' }
        continue
    }
    $orig = Get-FileMap $original[$name]
    $ours = Get-FileMap $pkgDir.FullName
    $diffs = @()
    foreach ($tpl in $keyFiles) {
        $k = $tpl -f $name
        $hasOrig = $orig.ContainsKey($k)
        $hasOurs = $ours.ContainsKey($k)
        if (!$hasOrig -and !$hasOurs) { continue }   # 双方都没有该文件 = 一致
        $ok = $hasOrig -and $hasOurs -and $orig[$k] -eq $ours[$k]
        if (!$ok) { $diffs += $k }
    }
    if ($diffs.Count -eq 0) {
        $rows += [pscustomobject]@{ Package=$name; Status='identical'; Original=$name; Detail='' }
    } else {
        $rows += [pscustomobject]@{ Package=$name; Status='content-diff'; Original=$name; Detail=($diffs -join ',') }
    }
}

if ($original.Count -gt 0) {
    foreach ($name in ($original.Keys | Sort-Object)) {
        $covered = $ourNames.ContainsKey($name) -or ($renameMap.Values -contains $name)
        if (!$covered) { $rows += [pscustomobject]@{ Package=$name; Status='missing-package'; Original=$name; Detail='原厂有模块，本方无声明包' } }
    }
}

$rows | Sort-Object Status, Package | Export-Csv -LiteralPath $csvPath -NoTypeInformation -Encoding UTF8

$group = $rows | Group-Object Status | Sort-Object Name
Write-Host '== 声明包校验（对照原厂模块包）=='
foreach ($g in $group) { Write-Host ("  {0,-16} {1}" -f $g.Name, $g.Count) }
Write-Host ("  合计 {0} 条；明细：{1}" -f $rows.Count, $csvPath)

$bad = @($rows | Where-Object { $_.Status -in 'renamed', 'content-diff', 'not-original' })
if ($bad.Count) {
    Write-Host '== 需收口（前 20）=='
    $bad | Select-Object -First 20 | ForEach-Object { Write-Host ("  {0,-14} {1,-24} {2}" -f $_.Status, $_.Package, $_.Detail) }
}
# 发布门禁只看「改名」与「内容漂移」；not-original（非模块包）不阻断。
# 内容漂移合法豁免：本产品无原厂服务端，原厂由原生模块在建模块时建立的 ScriptRefrence
# 参数键，本仓必须在 Algorithm.xml 显式声明（ShellScriptVarItem.LoadRefrenceParam 读此键，
# 缺则 E0000001 调试窗打不开）。这是必要的宿主接缝补充（rule-026 类），非内容漂移。
# 证据：modules/Logic/{PyShell,Shell}Module/*Algorithm.xml:3-9 的注释 + 2026-12-13 实机修复。
$contentDiffWhitelist = @('PyShellModule', 'ShellModule', 'IMVSContourMatchModu', 'IMVSGrayMatchModuVA')
# IMVSGrayMatchModuVA 的豁免（2026-12-15 有意新增 SubPixel 运行参数，非漂移）：
#   Algorithm.xml 增加 SubPixel（0 像素级 / 1 亚像素 / 2 插值亚像素），
#   直接对应 HALCON find_ncc_model 的 subPixel 形参，开放给用户配置。
# 原厂包无此键，故逐字比对必然 content-diff。证据：本轮 NCC 参数全开放改动。
# IMVSContourMatchModu 的豁免（2026-12-14 有意的参数迁移，非漂移）：
#   Algorithm.xml 增加 MatchThresholdFlag（阈值类型 自动/模板/手动）；
#   AlgorithmTab.xml 增加 FindPyramidMode 等查找金字塔运行参数。
# 二者是产品新增的运行页参数，本仓算法侧已消费；原厂包无这些键，故逐字比对必然 content-diff。
# 证据：docs/05-框架架构/ 与 2026-12-14 提交 76c79d4c6。
$blocking = @($rows | Where-Object {
    ($_.Status -eq 'renamed') -or
    ($_.Status -eq 'content-diff' -and $_.Package -notin $contentDiffWhitelist)
})
if ($Strict -and $blocking.Count) { exit 1 }
