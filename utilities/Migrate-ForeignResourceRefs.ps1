param(
    [switch]$Apply,
    [string]$Root = ''
)

# 把 XAML 里指向原厂程序集的 pack URI（Source="/Asm;component/Path"）映射到本方文件路径。
# 规则：同名文件唯一则直接用它；多个同名则选与引用文件路径最长公共前缀的那份（就近原则）。
# 只扫描 src/Plugin.Wpf 与 src/SourceControls 下的 xaml；默认 dry-run，加 -Apply 才写回。

$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($Root)) { $Root = (Get-Location).Path }
$srcRoot = Join-Path $Root 'src'

$files = Get-ChildItem $srcRoot -Recurse -Include *.xaml,*.png,*.jpg -File -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -notmatch '\\obj\\|\\bin\\|build_temp' }

$byName = @{}
foreach ($f in $files) {
    $n = $f.Name.ToLowerInvariant()
    if (-not $byName.ContainsKey($n)) { $byName[$n] = New-Object System.Collections.ArrayList }
    [void]$byName[$n].Add($f.FullName)
}

function Get-AssemblyLabel([string]$path) {
    $p = $path.Replace('/', '\')
    if ($p -match '\\src\\Plugin\.Wpf\\') { return 'SunEyeVision.Plugin.Wpf' }
    if ($p -match '\\src\\SourceControls\\') { return 'SunEyeVision.SourceControls' }
    if ($p -match '\\src\\SourceCommon\\') { return 'SunEyeVision.SourceCommon' }
    if ($p -match '\\src\\SourceParameter\\') { return 'SunEyeVision.SourceParameter' }
    if ($p -match '\\src\\SourceModel\\') { return 'SunEyeVision.SourceModel' }
    return $null
}

function Get-RelativeComponentPath([string]$assemblyLabel, [string]$file) {
    $p = $file.Replace('\', '/')
    if ($p -match ([regex]::Escape("/src/$assemblyLabel/") + '(.*)$')) {
        return '/SunEyeVision.Plugin.Wpf;component/' + $Matches[1]
    }
    switch -Regex ($p) {
        '/src/Plugin\.Wpf/(.*)$'          { return '/SunEyeVision.Plugin.Wpf;component/' + $Matches[1] }
        '/src/SourceControls/(.*)$'       { return '/SunEyeVision.SourceControls;component/' + $Matches[1] }
        '/src/SourceCommon/(.*)$'         { return '/SunEyeVision.SourceCommon;component/' + $Matches[1] }
        '/src/SourceParameter/(.*)$'      { return '/SunEyeVision.SourceParameter;component/' + $Matches[1] }
        '/src/SourceModel/(.*)$'          { return '/SunEyeVision.SourceModel;component/' + $Matches[1] }
        '/src/SourceContracts/(.*)$'      { return '/SunEyeVision.SourceContracts;component/' + $Matches[1] }
    }
    return $null
}

function Get-CommonPrefixLength([string]$a, [string]$b) {
    $n = [Math]::Min($a.Length, $b.Length)
    for ($i = 0; $i -lt $n; $i++) { if ($a[$i] -ne $b[$i]) { return $i } }
    return $n
}

$pattern = 'Source="/([A-Za-z0-9_.]+);component([^"]*)"'
$xamlFiles = $files | Where-Object { $_.Extension -eq '.xaml' }
$mapped = 0
$missing = New-Object System.Collections.ArrayList
$ambiguous = New-Object System.Collections.ArrayList
$changedFiles = 0

foreach ($file in $xamlFiles) {
    $text = [System.IO.File]::ReadAllText($file.FullName)
    $newText = $text
    foreach ($m in [regex]::Matches($text, $pattern)) {
        $asm = $m.Groups[1].Value
        if ($asm -like 'SunEyeVision.*') { continue }
        $path = $m.Groups[2].Value
        $base = [System.IO.Path]::GetFileName($path).ToLowerInvariant()
        if (-not $byName.ContainsKey($base)) {
            [void]$missing.Add("$($file.Name) :: /$asm;component$path")
            continue
        }
        $hits = @($byName[$base])
        $pick = $null
        if ($hits.Count -eq 1) {
            $pick = $hits[0]
        } else {
            $best = -1
            foreach ($h in $hits) {
                $len = Get-CommonPrefixLength $file.FullName.Replace('/','\'), $h.Replace('/','\')
                if ($len -gt $best) { $best = $len; $pick = $h }
            }
            [void]$ambiguous.Add("$($file.Name) :: /$asm;component$path -> $($hits.Count) 份，就近选 $(Split-Path $pick -Leaf)")
        }
        $newUri = Get-RelativeComponentPath (Get-AssemblyLabel $pick) $pick
        if ([string]::IsNullOrWhiteSpace($newUri)) {
            [void]$missing.Add("$($file.Name) :: 目标不在已知程序集 $pick")
            continue
        }
        $original = $m.Value
        $replacement = 'Source="' + $newUri + '"'
        $newText = $newText.Replace($original, $replacement)
        $mapped++
    }
    if ($newText -ne $text) {
        $changedFiles++
        if ($Apply) {
            $bytes = [System.IO.File]::ReadAllBytes($file.FullName)
            $hasBom = ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)
            [System.IO.File]::WriteAllText($file.FullName, $newText, (New-Object System.Text.UTF8Encoding($hasBom)))
        }
    }
}

"模式: $(if ($Apply) { 'APPLY' } else { 'DRY-RUN' })"
"映射条数: $mapped"
"涉及文件: $changedFiles"
"缺失条数: $($missing.Count)"
"就近选择条数: $($ambiguous.Count)"
if ($missing.Count -gt 0) { "--- 缺失（需人工） ---"; $missing | Select-Object -First 20 | ForEach-Object { $_ } }
if ($ambiguous.Count -gt 0) { "--- 就近选择（前 10） ---"; $ambiguous | Select-Object -First 10 | ForEach-Object { $_ } }
