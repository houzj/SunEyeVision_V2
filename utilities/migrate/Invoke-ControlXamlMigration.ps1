# 把原厂反编译的模块控件 XAML/code-behind 机械迁移到本方：改名 + 依赖映射 + 未解析引用报告。
# 只做机械替换；不改布局、触发器、绑定路径。
# 用法：
#   powershell -NoProfile -ExecutionPolicy Bypass -File utilities\migrate\Invoke-ControlXamlMigration.ps1 `
#     -SourceDir "legacy\docs\07-工具逆向\decompiled\ModuleControls\IMVSInspectModuControl\IMVSInspectModuControl" `
#     -TargetDir "controls\SunEyeVision.DefectUI\SevDefectUI\Inspect" `
#     -NamespaceMapSpec "IMVSInspectModuControl=SunEyeVision.DefectUI.Inspect","VM.Controls=SunEyeVision.Controls","Apps.Localization=SunEyeVision.Localization","Apps.XmlUI=SunEyeVision.XmlUi" `
#     -DryRun
param(
    # 直接指原厂模块包里的 <模块>Control.dll（推荐），脚本会先 ilspycmd 反编译到临时目录再迁移
    [string]$ControlDll,
    [string]$SourceDir,
    [Parameter(Mandatory = $true)][string]$TargetDir,
    [Parameter(Mandatory = $true)][string[]]$NamespaceMapSpec,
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

$NamespaceMap = @{}
foreach ($spec in $NamespaceMapSpec) {
    $parts = $spec.Split('=')
    if ($parts.Count -ne 2) { throw "NamespaceMapSpec 需为 From=To：$spec" }
    $NamespaceMap[$parts[0]] = $parts[1]
}

function Get-ReplacementText([string]$text) {
    foreach ($key in $NamespaceMap.Keys) {
        $text = $text.Replace($key, $NamespaceMap[$key])
    }
    foreach ($m in $assemblyMap) { $text = $text.Replace($m.From, $m.To) }
    foreach ($m in $packMap) { $text = $text.Replace($m.From, $m.To) }
    if ($FixLocalNames) {
        $text = [regex]::Replace($text, '(?s)<(?!x:|d:|mc:|/)([A-Za-z][\w]*):[A-Za-z][\w]*[^>]*?\sName="', {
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

function Get-UnresolvedRefs([string]$text) {
    $missing = New-Object System.Collections.Generic.List[string]
    foreach ($m in [regex]::Matches($text, 'clr-namespace:([^;"]+);assembly=([^"]+)')) {
        $ns = $m.Groups[1].Value
        $asm = $m.Groups[2].Value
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
foreach ($f in $files) {
    $text = [System.IO.File]::ReadAllText($f.FullName, [System.Text.Encoding]::UTF8)
    $new = Get-ReplacementText $text
    foreach ($u in (Get-UnresolvedRefs $new)) { $unresolved.Add(("{0}: {1}" -f $f.Name, $u)) }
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
