# 校验 XAML 资源字典合并是否形成包含环（环会导致运行时无限递归 → 栈溢出 0xc00000fd）。
# 用法：powershell -NoProfile -ExecutionPolicy Bypass -File utilities\verify-xaml-resource-cycles.ps1 [-Root <仓库根>]
# 说明：只读校验，不修改文件；注释内的合并声明不计入。
param(
    [string]$Root = (Split-Path -Parent $PSScriptRoot)
)

$ErrorActionPreference = 'Stop'
$scanDirs = @('host', 'controls', 'framework', 'tools')

function Get-XamlFiles([string]$base) {
    $list = @()
    foreach ($d in $scanDirs) {
        $p = Join-Path $base $d
        if (-not (Test-Path $p)) { continue }
        $list += Get-ChildItem -Path $p -Recurse -Filter *.xaml -File |
            Where-Object { $_.FullName -notmatch '\\(obj|bin)\\' }
    }
    return $list
}

function Get-Key([string]$path) { return (Resolve-Path -LiteralPath $path).Path.ToLowerInvariant() }

$files = Get-XamlFiles $Root
$index = @{}
foreach ($f in $files) { $index[(Get-Key $f.FullName)] = $f.FullName }

function Resolve-Target([string]$fromFile, [string]$src) {
    $s = $src.Trim().Replace('\', '/')
    if ($s.StartsWith('pack://')) { $s = $s.Substring($s.IndexOf('component') + 9) }
    if ($s.Contains(';component')) {
        $rest = $s.Substring($s.IndexOf(';component') + 11).TrimStart('/')
        $suffix = ($rest -replace '/', '\')
        $hits = $files | Where-Object { $_.FullName.ToLowerInvariant().EndsWith($suffix.ToLowerInvariant()) }
        return @($hits | ForEach-Object { Get-Key $_.FullName })
    }
    $cand = [System.IO.Path]::GetFullPath((Join-Path (Split-Path -Parent $fromFile) $s))
    if ($index.ContainsKey($cand.ToLowerInvariant())) { return @($cand.ToLowerInvariant()) }
    return @()
}

$edges = @{}
foreach ($f in $files) {
    $text = Get-Content -LiteralPath $f.FullName -Raw -Encoding UTF8
    $text = [System.Text.RegularExpressions.Regex]::Replace($text, '(?s)<!--.*?-->', '')
    $targets = @()
    foreach ($m in [System.Text.RegularExpressions.Regex]::Matches($text, 'ResourceDictionary[^>]*Source="([^"]+)"', 'IgnoreCase')) {
        $targets += Resolve-Target $f.FullName $m.Groups[1].Value
    }
    $edges[(Get-Key $f.FullName)] = @($targets | Sort-Object -Unique)
}

$state = @{}
$stack = New-Object System.Collections.Stack
$cycles = @()

function Visit([string]$node) {
    $state[$node] = 1
    $stack.Push($node)
    foreach ($n in $edges[$node]) {
        if (-not $edges.ContainsKey($n)) { continue }
        if ($state[$n] -eq 1) {
            $seq = @()
            foreach ($x in $stack.ToArray()) { $seq += $x }
            [array]::Reverse($seq)
            $i = [array]::IndexOf($seq, $n)
            if ($i -ge 0) { $cycles += ,@($seq[$i..($seq.Length - 1)] + $n) }
        }
        elseif (-not $state.ContainsKey($n)) { Visit $n }
    }
    [void]$stack.Pop()
    $state[$node] = 2
}

foreach ($k in $edges.Keys) { if (-not $state.ContainsKey($k)) { Visit $k } }

Write-Host ("XAML 文件数: {0}；发现包含环: {1}" -f $files.Count, $cycles.Count)
if ($cycles.Count -gt 0) {
    foreach ($c in $cycles) {
        Write-Host ("环: " + (($c | ForEach-Object { $_ }) -join ' -> ')) -ForegroundColor Red
    }
    exit 1
}
exit 0
