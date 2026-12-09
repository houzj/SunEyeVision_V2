# 把原厂反编译的模块控件 XAML/code-behind 机械迁移到本方：改名 + 依赖映射 + 未解析引用报告。
# 只做机械替换；不改布局、触发器、绑定路径。
# 用法：
#   powershell -NoProfile -ExecutionPolicy Bypass -File utilities\migrate\Invoke-ControlXamlMigration.ps1 `
#     -ControlDll "C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\DefectDetection\IMVSInspectModu\IMVSInspectModuControl.dll" `
#     -TargetDir "controls\SunEyeVision.DefectUI\Inspect" `
#     -RenameMapFile "utilities\migrate\control-rename-map.json" `
#     -NamespaceMapSpec "IMVSInspectModuControl=SunEyeVision.DefectUI.Inspect" `
#     -FixLocalNames -DryRun
#
# 替换顺序：namespaces → assemblies → xmlns → types → members → resources → assemblyMap/packMap → ExtraTextReplace。
# 每段内按 key 长度从长到短替换（避免 VM.ModuleControl 抢先吃掉 VM.ModuleControl.Controls.FeatureMatch）。
param(
    # 直接指原厂模块包里的 <模块>Control.dll（推荐），脚本会先 ilspycmd 反编译到临时目录再迁移
    [string]$ControlDll,
    [string]$SourceDir,
    [Parameter(Mandatory = $true)][string]$TargetDir,
    # 面板自身的命名空间映射（每个面板不同）：From=To,...  与 -RenameMapFile 的 namespaces 合并，本参数优先
    [string[]]$NamespaceMapSpec = @(),
    # 控件侧改名/资源映射表（utilities\migrate\control-rename-map.json）
    [string]$RenameMapFile,
    [string[]]$ExtraTextReplace = @(),
    # 把自定义前缀元素上的 Name="x" 改成 x:Name="x"（同程序集自定义控件必须用 x:Name，否则 MC6023）
    [switch]$FixLocalNames,
    [switch]$DryRun
)

$ErrorActionPreference = 'Stop'
if ($ControlDll) {
    if (-not (Test-Path $ControlDll)) { throw "找不到控件 DLL：$ControlDll" }
    $tmp = Join-Path (Join-Path (Join-Path (Get-Location).Path 'artifacts') 'tmp') ([System.IO.Path]::GetFileNameWithoutExtension($ControlDll) + '-ctl')
    if (Test-Path $tmp) { Remove-Item -Path $tmp -Recurse -Force }
    New-Item -ItemType Directory -Path $tmp -Force | Out-Null
    Write-Host ("反编译控件 DLL: {0} -> {1}" -f $ControlDll, $tmp)
    & ilspycmd -p -o $tmp $ControlDll | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "ilspycmd 反编译失败：$ControlDll" }
    $SourceDir = $tmp
}
if (-not $SourceDir) { throw "必须给 -ControlDll 或 -SourceDir" }
$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
if (-not (Test-Path $repoRoot)) { $repoRoot = (Get-Location).Path }

$assemblyMap = @(
    @{ From = 'assembly=VM.Controls'; To = 'assembly=SunEyeVision.Controls' },
    @{ From = 'assembly=VM.Utility'; To = 'assembly=SunEyeVision.Utility' },
    @{ From = 'assembly=Apps.Localization'; To = 'assembly=SunEyeVision.Localization' },
    @{ From = 'assembly=Apps.XmlUI'; To = 'assembly=SunEyeVision.XmlUi' },
    @{ From = 'assembly=Apps.XmlParser'; To = 'assembly=SunEyeVision.XmlParser' },
    @{ From = 'assembly=Apps.Data'; To = 'assembly=SunEyeVision.Data' }
)

$packMap = @(
    @{ From = '/Apps.XmlUI;component/'; To = '/SunEyeVision.XmlUi;component/' },
    @{ From = '/VM.Controls;component/'; To = '/SunEyeVision.Controls;component/' },
    @{ From = '/Apps.Localization;component/'; To = '/SunEyeVision.Localization;component/' }
)

# ---------------------------------------------------------------- 改名映射表
$nsPairs = @{}
$asmPairs = @{}
$xmlnsPairs = @{}
$typePairs = @{}
$memberPairs = @{}
$resPairs = @{}
$elementMoves = @{}
$extraPrefixes = @{}
$warnPairs = @{}
if ($RenameMapFile) {
    if (-not (Test-Path $RenameMapFile)) { throw "找不到改名映射表：$RenameMapFile" }
    $map = Get-Content -Path $RenameMapFile -Raw -Encoding UTF8 | ConvertFrom-Json
    foreach ($section in @('namespaces', 'assemblies', 'xmlns', 'types', 'members', 'resources', 'elementMoves', 'prefixes', '_warnings')) {
        $bag = $map.$section
        if ($null -eq $bag) { continue }
        $target = switch ($section) {
            'namespaces' { $nsPairs }
            'assemblies' { $asmPairs }
            'xmlns' { $xmlnsPairs }
            'types' { $typePairs }
            'members' { $memberPairs }
            'resources' { $resPairs }
            'elementMoves' { $elementMoves }
            'prefixes' { $extraPrefixes }
            '_warnings' { $warnPairs }
        }
        foreach ($p in $bag.PSObject.Properties) { $target[$p.Name] = [string]$p.Value }
    }
    Write-Host ("改名映射表: {0}（ns {1} / asm {2} / xmlns {3} / type {4} / member {5} / res {6} / 元素 {7} / 警示 {8}）" -f `
        $RenameMapFile, $nsPairs.Count, $asmPairs.Count, $xmlnsPairs.Count, $typePairs.Count, $memberPairs.Count, $resPairs.Count, $elementMoves.Count, $warnPairs.Count)
}

# 面板自身命名空间映射覆盖表内同名项
foreach ($spec in $NamespaceMapSpec) {
    $parts = $spec.Split('=')
    if ($parts.Count -ne 2) { throw "NamespaceMapSpec 需为 From=To：$spec" }
    $nsPairs[$parts[0]] = $parts[1]
}

# 面板自身命名空间（用于把 "assembly=<面板自己的新命名空间>" 判为自引用，不算未解析）
$selfNamespaces = New-Object System.Collections.Generic.HashSet[string]
foreach ($spec in $NamespaceMapSpec) { [void]$selfNamespaces.Add($spec.Split('=')[1]) }

function Invoke-Pairs([string]$text, $pairs, [switch]$WordBoundary) {
    if ($null -eq $pairs -or $pairs.Count -eq 0) { return $text }
    foreach ($key in ($pairs.Keys | Sort-Object -Property Length -Descending)) {
        $value = $pairs[$key]
        if ($WordBoundary) {
            # 只按标识符边界匹配：允许前面是 "."（限定名 RoiUIType.HikCoverRoi / NS.Type 也要改），
            # 不允许后面还连着标识符字符（HikCoverRoi 不能吃掉 HikCoverRoiParameter）。
            $text = [regex]::Replace($text, ('(?<![\w])' + [regex]::Escape($key) + '(?!\w)'), $value.Replace('$', '$$'))
        }
        else {
            $text = $text.Replace($key, $value)
        }
    }
    return $text
}

function Get-ReplacementText([string]$text) {
    # 程序集名先于命名空间：VM.ModuleControl 既是命名空间也是程序集名，
    # 若先替换命名空间，assembly=VM.ModuleControl 会被改成 assembly=SunEyeVision.ModuleControl（错）。
    foreach ($m in $assemblyMap) { $text = $text.Replace($m.From, $m.To) }
    foreach ($key in ($asmPairs.Keys | Sort-Object -Property Length -Descending)) {
        $text = $text.Replace(('assembly=' + $key), ('assembly=' + $asmPairs[$key]))
        # pack URI 里的程序集段：/Apps.XmlUI;component/ → /SunEyeVision.XmlUi;component/
        $text = $text.Replace(('/' + $key + ';component/'), ('/' + $asmPairs[$key] + ';component/'))
    }
    $text = Invoke-Pairs $text $nsPairs
    $text = Invoke-Pairs $text $xmlnsPairs
    $text = Invoke-Pairs $text $typePairs -WordBoundary
    $text = Invoke-Pairs $text $memberPairs -WordBoundary
    $text = Invoke-Pairs $text $resPairs
    # 元素级前缀改绑：原厂同属 VM.ModuleControl 的元素，本仓有的落在别的程序集（如 PxSlider 在 PcUi）。
    # 用法见 FeatureMatchUI 既有写法：xmlns:moduleLayoutPx="clr-namespace:SunEyeVision.ModuleControl;assembly=SunEyeVision.PcUi"
    foreach ($key in ($elementMoves.Keys | Sort-Object -Property Length -Descending)) {
        $text = $text.Replace($key, ($elementMoves[$key] + $key.Substring($key.IndexOf(':'))))
    }
    foreach ($prefix in $extraPrefixes.Keys) {
        if ($text -notmatch ('xmlns:' + [regex]::Escape($prefix) + '=') -and $text -match ('<' + [regex]::Escape($prefix) + ':')) {
            $anchor = $text.IndexOf('xmlns:')
            if ($anchor -ge 0) {
                $text = $text.Insert($anchor, ('xmlns:{0}="{1}" ' -f $prefix, $extraPrefixes[$prefix]))
            }
        }
    }
    foreach ($m in $packMap) { $text = $text.Replace($m.From, $m.To) }
    if ($FixLocalNames) {
        $text = [regex]::Replace($text, '(?s)<(?!x:|d:|mc:|/)([A-Za-z][\w]*):[A-Za-z][\w]*[^>]*?\sName="', {
            param($m)
            return $m.Value -replace '\sName="$', ' x:Name="'
        })
    }
    foreach ($pair in $ExtraTextReplace) {
        $parts = $pair.Split('=>')
        if ($parts.Count -eq 2) { $text = $text.Replace($parts[0], $parts[1]) }
    }
    return $text
}

# 框架/平台程序集不参与"本仓是否有同名工程"的判定（它们是 WPF 或 NuGet 提供的）
$frameworkAsm = '^(mscorlib|System|System\..*|PresentationFramework.*|PresentationCore|WindowsBase|Microsoft\.Win32.*|Microsoft\.Windows\.Themes.*|Microsoft\.Xaml\.Behaviors.*|Mvvm|OpenCvSharp.*|HalconDotNet)$'

# 本仓类型索引（"程序集|命名空间|类型名"），只在给了 -RenameMapFile 时构建：
# 用于发现「xmlns 指向的程序集/命名空间对了，但里面没有这个元素类型」这类错误
# （典型：PxSlider 在原厂属 VM.ModuleControl.dll，本仓落在 PcUi 程序集里）。
$typeIndex = $null
if ($RenameMapFile) {
    $typeIndex = New-Object System.Collections.Generic.HashSet[string]
    $decl = [regex]'(?m)^\s*(?:public|internal|protected|private|partial|sealed|abstract|static|readonly|ref|unsafe|\s)*\b(class|interface|enum|struct|record)\s+([A-Za-z_]\w*)'
    $nsLine = [regex]'^\s*namespace\s+([\w\.]+)'
    $asmCache = @{}
    foreach ($dir in @('framework', 'controls', 'contracts')) {
        $path = Join-Path $repoRoot $dir
        if (-not (Test-Path $path)) { continue }
        Get-ChildItem -Path $path -Recurse -Include *.cs -File -ErrorAction SilentlyContinue |
            Where-Object { $_.FullName -notmatch '\\(obj|bin)\\' } |
            ForEach-Object {
                $fileDir = $_.DirectoryName
                if (-not $asmCache.ContainsKey($fileDir)) {
                    $asmName = ''
                    $probe = $fileDir
                    while ($probe -and -not $asmName) {
                        $proj = Get-ChildItem -Path $probe -Filter *.csproj -File -ErrorAction SilentlyContinue | Select-Object -First 1
                        if ($proj) {
                            $m = Select-String -Path $proj.FullName -Pattern '<AssemblyName>([^<]+)</AssemblyName>' | Select-Object -First 1
                            $asmName = if ($m) { $m.Matches[0].Groups[1].Value } else { $proj.BaseName }
                        }
                        $probe = Split-Path -Parent $probe
                    }
                    $asmCache[$fileDir] = $asmName
                }
                $asm = $asmCache[$fileDir]
                $ns = ''
                foreach ($line in [System.IO.File]::ReadAllLines($_.FullName)) {
                    if ($line -match $nsLine) { $ns = $Matches[1]; continue }
                    foreach ($m in $decl.Matches($line)) {
                        [void]$typeIndex.Add(('{0}|{1}|{2}' -f $asm, $ns, $m.Groups[2].Value))
                    }
                }
            }
    }
    Write-Host ("本仓类型索引: {0} 条（按 程序集|命名空间|类型 计）" -f $typeIndex.Count)
}

function Get-UnresolvedTypes([string]$text, [string]$fileName) {
    if ($null -eq $typeIndex) { return @() }
    $missing = New-Object System.Collections.Generic.List[string]
    $prefixes = @{}
    foreach ($m in [regex]::Matches($text, 'xmlns:([A-Za-z_]\w*)="clr-namespace:([^;"]+);assembly=([^"]+)"')) {
        $prefixes[$m.Groups[1].Value] = @{ Ns = $m.Groups[2].Value; Asm = $m.Groups[3].Value }
    }
    foreach ($m in [regex]::Matches($text, '<([A-Za-z_]\w*):([A-Za-z_]\w*)')) {
        $prefix = $m.Groups[1].Value
        $name = $m.Groups[2].Value
        if (-not $prefixes.ContainsKey($prefix)) { continue }
        $ns = $prefixes[$prefix].Ns
        $asm = $prefixes[$prefix].Asm
        if ($selfNamespaces.Contains($asm) -or $selfNamespaces.Contains($ns)) { continue }
        if ($asm -match $frameworkAsm) { continue }
        if (-not $typeIndex.Contains(('{0}|{1}|{2}' -f $asm, $ns, $name))) {
            $missing.Add(("type:{0}.{1}（{2} 前缀，程序集 {3}）" -f $ns, $name, $prefix, $asm))
        }
    }
    return $missing | Sort-Object -Unique
}

function Get-UnresolvedRefs([string]$text) {
    $missing = New-Object System.Collections.Generic.List[string]
    foreach ($m in [regex]::Matches($text, 'clr-namespace:([^;"]+);assembly=([^"]+)')) {
        $ns = $m.Groups[1].Value
        $asm = $m.Groups[2].Value
        # 面板自身的 xmlns（改名后 assembly 可能写成自己的新命名空间）不算外部引用
        if ($selfNamespaces.Contains($asm) -or $selfNamespaces.Contains($ns)) { continue }
        if ($asm -match $frameworkAsm) { continue }
        $hit = Get-ChildItem -Path (Join-Path $repoRoot 'framework'), (Join-Path $repoRoot 'controls'), (Join-Path $repoRoot 'contracts') -Recurse -Filter *.csproj -File -ErrorAction SilentlyContinue |
            Where-Object { (Select-String -Path $_.FullName -Pattern "<AssemblyName>$([regex]::Escape($asm))</AssemblyName>" -SimpleMatch:$false -Quiet) }
        if (-not $hit) { $missing.Add("assembly:$asm (ns:$ns)") }
    }
    foreach ($m in [regex]::Matches($text, 'Source="/([^;"]+);component/([^"]+)"')) {
        $asm = $m.Groups[1].Value
        $path = $m.Groups[2].Value
        $file = Get-ChildItem -Path $repoRoot -Recurse -Filter (Split-Path $path -Leaf) -File -ErrorAction SilentlyContinue | Select-Object -First 1
        if (-not $file) { $missing.Add("resource:$asm/$path") }
    }
    return $missing | Sort-Object -Unique
}

$src = Resolve-Path $SourceDir
$files = Get-ChildItem -Path $src -Recurse -Include *.xaml, *.cs -File | Where-Object { $_.Name -notmatch '\.g\.(cs|i\.cs)$' }
if ($files.Count -eq 0) { throw "没有找到 XAML/cs：$SourceDir" }

Write-Host ("源目录: {0}" -f $src)
Write-Host ("文件数: {0}" -f $files.Count)
if (-not $DryRun -and -not (Test-Path $TargetDir)) { New-Item -ItemType Directory -Path $TargetDir -Force | Out-Null }

$unresolved = New-Object System.Collections.Generic.List[string]
$warnings = New-Object System.Collections.Generic.List[string]
foreach ($f in $files) {
    $text = [System.IO.File]::ReadAllText($f.FullName, [System.Text.Encoding]::UTF8)
    $new = Get-ReplacementText $text
    foreach ($u in (Get-UnresolvedRefs $new)) { $unresolved.Add(("{0}: {1}" -f $f.Name, $u)) }
    if ($f.Extension -eq '.xaml') {
        foreach ($u in (Get-UnresolvedTypes $new $f.Name)) { $unresolved.Add(("{0}: {1}" -f $f.Name, $u)) }
    }
    foreach ($key in $warnPairs.Keys) {
        if ($new.Contains($key)) { $warnings.Add(("{0}: {1} —— {2}" -f $f.Name, $key, $warnPairs[$key])) }
    }
    $dest = Join-Path $TargetDir $f.Name
    if ($DryRun) {
        Write-Host ("[dry-run] {0} -> {1}" -f $f.Name, $dest)
    }
    else {
        [System.IO.File]::WriteAllText($dest, $new, [System.Text.UTF8Encoding]::new($false))
        Write-Host ("[copy] {0}" -f $dest)
    }
}

if ($unresolved.Count -gt 0) {
    Write-Host ""
    Write-Host ("未解析引用 {0} 条（需补同名类型/资源，或在映射表里加规则）：" -f $unresolved.Count) -ForegroundColor Yellow
    $unresolved | Sort-Object -Unique | ForEach-Object { Write-Host ("  " + $_) }
}
else {
    Write-Host "未发现未解析的程序集/资源引用。" -ForegroundColor Green
}

if ($warnings.Count -gt 0) {
    Write-Host ""
    Write-Host ("改名警示 {0} 条（能编过但运行时行为不对，必须人工处理）：" -f $warnings.Count) -ForegroundColor Yellow
    $warnings | Sort-Object -Unique | ForEach-Object { Write-Host ("  " + $_) }
}
