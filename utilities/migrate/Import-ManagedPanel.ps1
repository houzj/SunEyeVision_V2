param(
    [Parameter(Mandatory = $true)][string]$AssemblyPath,
    [Parameter(Mandatory = $true)][string]$OutDir,
    [string]$TablePath = (Join-Path $PSScriptRoot 'rename-table.json'),
    [string]$IlspyCmd = (Join-Path $env:USERPROFILE '.dotnet\tools\ilspycmd.cmd'),
    [switch]$KeepTemp
)

# 把原厂托管程序集整包反编译，按中央改名表机械替换后落到目标目录。
# 目的：不再逐文件手工挑拣/改命名空间（那是整链不齐的根源），一次拿到完整文件集，
# 剩下的只处理「脚本报出的可疑残留」与「v2 控件行为差异」。
#
# 用法：
#   .\Import-ManagedPanel.ps1 -AssemblyPath "C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\Location\IMVSContourMatchModu\IMVSContourMatchModuControl.dll" -OutDir .\build_temp\cm-control

$ErrorActionPreference = 'Stop'
if (-not (Test-Path $AssemblyPath)) { throw "程序集不存在: $AssemblyPath" }
if (-not (Test-Path $IlspyCmd)) { throw "找不到 ilspycmd: $IlspyCmd（dotnet tool install -g ilspycmd）" }
if (-not (Test-Path $TablePath)) { throw "找不到改名表: $TablePath" }

$table = Get-Content $TablePath -Raw -Encoding UTF8 | ConvertFrom-Json
$temp = Join-Path ([System.IO.Path]::GetTempPath()) ("sev-migrate-" + [Guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory -Path $temp -Force | Out-Null

try {
    Write-Host "[1/4] 反编译: $AssemblyPath"
    & $IlspyCmd -p -o $temp $AssemblyPath | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "ilspycmd 失败（exit=$LASTEXITCODE）" }

    $files = Get-ChildItem $temp -Recurse -Include *.cs, *.xaml -File |
        Where-Object { $_.Name -notmatch 'AssemblyInfo\.cs$' -and $_.FullName -notmatch '\\obj\\' }
    Write-Host ("[2/4] 待处理文件: {0} 个" -f $files.Count)

    $hitTotal = 0
    foreach ($f in $files) {
        $text = [System.IO.File]::ReadAllText($f.FullName, [System.Text.Encoding]::UTF8)
        $orig = $text
        foreach ($r in $table.replacements) {
            if ($text.Contains($r.from)) { $text = $text.Replace($r.from, $r.to) }
        }
        # 令牌级：按正则替换整段命名空间/程序集令牌，顺序敏感（长令牌在前），由 rename-table.json 维护
        if ($table.tokenReplacements) {
            foreach ($t in $table.tokenReplacements) {
                $text = [regex]::Replace($text, $t.pattern, $t.to)
            }
        }
        if ($text -ne $orig) {
            [System.IO.File]::WriteAllText($f.FullName, $text, (New-Object System.Text.UTF8Encoding($false)))
            $hitTotal++
        }
    }
    Write-Host ("[3/4] 发生替换的文件: {0} 个" -f $hitTotal)

    if (Test-Path $OutDir) { Remove-Item $OutDir -Recurse -Force }
    New-Item -ItemType Directory -Path $OutDir -Force | Out-Null
    foreach ($f in $files) {
        $rel = $f.FullName.Substring($temp.Length).TrimStart('\')
        $dst = Join-Path $OutDir $rel
        $dstDir = Split-Path $dst -Parent
        if (-not (Test-Path $dstDir)) { New-Item -ItemType Directory -Path $dstDir -Force | Out-Null }
        Copy-Item $f.FullName $dst -Force
    }
    Write-Host ("[4/4] 输出目录: $OutDir")

    # 残留检查：改名表覆盖不到的原厂令牌，必须人工确认（多半是仍需补映射或需替换实现）
    $suspect = @()
    foreach ($f in (Get-ChildItem $OutDir -Recurse -Include *.cs, *.xaml -File)) {
        $text = [System.IO.File]::ReadAllText($f.FullName, [System.Text.Encoding]::UTF8)
        foreach ($t in $table.suspectTokens) {
            if ($text.Contains($t)) {
                $suspect += [pscustomobject]@{ File = $f.Name; Token = $t }
            }
        }
    }
    if ($suspect.Count -eq 0) {
        Write-Host "残留检查: 无原厂令牌" -ForegroundColor Green
    } else {
        Write-Host ("残留检查: {0} 处需人工确认" -f $suspect.Count) -ForegroundColor Yellow
        $suspect | Sort-Object Token, File | Format-Table -AutoSize
    }
}
finally {
    if (-not $KeepTemp -and (Test-Path $temp)) { Remove-Item $temp -Recurse -Force -ErrorAction SilentlyContinue }
}
