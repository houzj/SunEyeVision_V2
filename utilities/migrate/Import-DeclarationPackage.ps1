param(
    [Parameter(Mandatory = $true)][string]$SourceDir,
    [Parameter(Mandatory = $true)][string]$TargetDir,
    [Parameter(Mandatory = $true)][string]$ModuleName,
    [string]$OldModuleName = '',
    [switch]$Apply
)

# 原厂工具包声明/资源整包复制（不含 dll）。
# 依据：包内 *.xml / *.png / App.ini 是纯声明与资源，与产品中立化无关，可 1:1 迁入；
# 只有托管 dll 需要反编译重建（见 Import-ManagedPanel.ps1），原生 dll 属算法库，不迁。
# 默认 dry-run，加 -Apply 才写文件。

$ErrorActionPreference = 'Stop'
if (-not (Test-Path $SourceDir)) { throw "原厂目录不存在: $SourceDir" }

if ([string]::IsNullOrWhiteSpace($OldModuleName)) { $OldModuleName = $ModuleName }
$include = @('*.xml', '*.png', 'App.ini')
$files = Get-ChildItem $SourceDir -File -Include $include

$plan = @()
foreach ($f in $files) {
    # 参数对象资源（*Cs.xml）与 dll 同属代码侧，随 Import-ManagedPanel 处理
    if ($f.Name -match 'Cs\.xml$') { continue }
    if ($f.Name -match '\.dll$') { continue }

    $newName = $f.Name
    if ($newName -like "$OldModuleName*") { $newName = $ModuleName + $newName.Substring($OldModuleName.Length) }
    $plan += [pscustomobject]@{
        Source  = $f.FullName
        Name    = $newName
        Size    = $f.Length
        Replace = ($OldModuleName -ne $ModuleName)
    }
}

$plan | Format-Table Name, Size, Replace -AutoSize

if (-not $Apply) {
    Write-Host "dry-run：未写入。确认无误后加 -Apply。" -ForegroundColor Yellow
    return
}

if (-not (Test-Path $TargetDir)) { New-Item -ItemType Directory -Path $TargetDir -Force | Out-Null }

foreach ($p in $plan) {
    $dst = Join-Path $TargetDir $p.Name
    $isText = $p.Name -match '\.xml$|\.ini$|\.Config$'
    if ($isText -and $p.Replace) {
        # 声明文件内部的模块名/程序集名同步改名（原厂 Module(sp) 前缀 → Modules）
        $text = [System.IO.File]::ReadAllText($p.Source, [System.Text.Encoding]::UTF8)
        $text = $text.Replace($OldModuleName, $ModuleName)
        $text = $text.Replace('Module(sp)\x64\', 'Modules\')
        [System.IO.File]::WriteAllText($dst, $text, (New-Object System.Text.UTF8Encoding($false)))
    } else {
        Copy-Item $p.Source $dst -Force
    }
    Write-Host ("写入: {0}" -f $dst)
}

Write-Host ("完成：{0} 个文件 -> {1}" -f $plan.Count, $TargetDir) -ForegroundColor Green
Write-Host "提示：托管 dll 用 Import-ManagedPanel.ps1；原生算法 dll 不迁（走自有引擎）。" -ForegroundColor Cyan
