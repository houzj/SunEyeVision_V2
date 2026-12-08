# 结果端口覆盖校验：工具代码里实际引用的端口 ↔ 声明包 XML 声明的端口
#
# 背景：审核发现 20 个工具结果发布 ≤3 次、2 个工具完全不发布；本脚本把"声明了却没接线"
# 变成机器判定，避免结果语义再靠肉眼验收。
#
# 用法：
#   pwsh -NoProfile -File utilities/verify-tool-ports.ps1
#   pwsh -NoProfile -File utilities/verify-tool-ports.ps1 -Strict
#
# 输出：artifacts/audit/tool-ports.csv

[CmdletBinding()]
param(
    [string]$Root = (Split-Path -Parent $PSScriptRoot),
    [string]$OutDir,
    [switch]$Strict
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

if (!$OutDir) { $OutDir = Join-Path $Root 'artifacts/audit' }
New-Item -ItemType Directory -Force $OutDir | Out-Null
$csvPath = Join-Path $OutDir 'tool-ports.csv'

function Get-DeclaredPorts([string]$xmlPath, [string]$categoryName) {
    $result = @{}
    if (!(Test-Path -LiteralPath $xmlPath)) { return $result }
    [xml]$doc = Get-Content -LiteralPath $xmlPath -Raw
    $category = @($doc.SelectNodes("//Category[@Name='$categoryName']")) | Select-Object -First 1
    if ($null -eq $category) { return $result }
    $items = @($category.SelectNodes("./Items/*"))
    foreach ($item in $items) {
        $name = $item.GetAttribute('Name')
        if ([string]::IsNullOrWhiteSpace($name)) { continue }
        $result[$name] = @($item.SelectNodes("./Filters/*") | ForEach-Object { $_.GetAttribute('Name') } | Where-Object { $_ })
    }
    return $result
}

$rows = @()
foreach ($csproj in Get-ChildItem (Join-Path $Root 'tools') -Recurse -Filter '*.csproj') {
    $tool = $csproj.BaseName
    $text = Get-Content -LiteralPath $csproj.FullName -Raw
    $m = [regex]::Match($text, '<PackageDir>(.*?)</PackageDir>')
    if (!$m.Success) {
        $rows += [pscustomobject]@{ Tool=$tool; Port=''; Direction=''; Issue='no-package-dir'; Detail='' }
        continue
    }
    $pkg = ($m.Groups[1].Value.TrimEnd('\', '/') -split '[\\/]')[-1]
    $xmlPath = Get-ChildItem (Join-Path $Root 'modules') -Recurse -Filter "$pkg.xml" -File | Select-Object -First 1
    if ($null -eq $xmlPath) {
        $rows += [pscustomobject]@{ Tool=$tool; Port=''; Direction=''; Issue='no-module-xml'; Detail=$pkg }
        continue
    }

    $declaredOut = Get-DeclaredPorts $xmlPath.FullName 'Output'
    $declaredIn = Get-DeclaredPorts $xmlPath.FullName 'Input'

    $code = ''
    foreach ($cs in Get-ChildItem $csproj.DirectoryName -Filter '*.cs') { $code += (Get-Content -LiteralPath $cs.FullName -Raw) }

    $usedOut = @([regex]::Matches($code, 'Outputs\["([^"]+)"\]') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique)
    $usedIn = @([regex]::Matches($code, 'Inputs\["([^"]+)"\]') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique)

    foreach ($p in ($declaredOut.Keys | Sort-Object)) {
        if ($usedOut -notcontains $p) { $rows += [pscustomobject]@{ Tool=$tool; Port=$p; Direction='Output'; Issue='declared-not-used'; Detail=$pkg } }
    }
    foreach ($p in $usedOut) {
        if (!$declaredOut.ContainsKey($p)) { $rows += [pscustomobject]@{ Tool=$tool; Port=$p; Direction='Output'; Issue='used-not-declared'; Detail=$pkg } }
    }
    foreach ($p in ($declaredIn.Keys | Sort-Object)) {
        if ($usedIn -notcontains $p) { $rows += [pscustomobject]@{ Tool=$tool; Port=$p; Direction='Input'; Issue='declared-not-used'; Detail=$pkg } }
    }
    foreach ($p in $usedIn) {
        if (!$declaredIn.ContainsKey($p)) { $rows += [pscustomobject]@{ Tool=$tool; Port=$p; Direction='Input'; Issue='used-not-declared'; Detail=$pkg } }
    }
    if ($declaredOut.Count -eq 0 -and $declaredIn.Count -eq 0) {
        $rows += [pscustomobject]@{ Tool=$tool; Port=''; Direction=''; Issue='no-ports-declared'; Detail=$pkg }
    }
}

$rows | Sort-Object Tool, Issue, Port | Export-Csv -LiteralPath $csvPath -NoTypeInformation -Encoding UTF8

$group = $rows | Group-Object Issue | Sort-Object Name
Write-Host '== 结果端口覆盖校验 =='
foreach ($g in $group) { Write-Host ("  {0,-20} {1}" -f $g.Name, $g.Count) }
Write-Host ("  合计 {0} 条；明细：{1}" -f $rows.Count, $csvPath)

$byTool = $rows | Group-Object Tool | Sort-Object { $_.Count } -Descending
if ($byTool.Count) {
    Write-Host '== 差异最多的工具（前 15）=='
    $byTool | Select-Object -First 15 | ForEach-Object { Write-Host ("  {0,-42} {1}" -f $_.Name, $_.Count) }
}

$bad = @($rows | Where-Object { $_.Issue -in 'used-not-declared', 'no-module-xml', 'no-package-dir' })
if ($Strict -and $bad.Count) { exit 1 }
