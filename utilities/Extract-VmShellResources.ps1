Set-Location 'D:\MyWork\SunEyeVision_V2'
$ErrorActionPreference = 'Stop'

# 从原厂 VisionMasterMain.dll 提取主窗视图层用到的图片资源（.g.resources/resources/*.png）。
# 原厂品牌标识（logo.png / logo_vm.png / guide_logo.png）按用户决定不取用，
# 本方标题栏 logo 走 TitleBar 的 LogoImage 绑定到自研资源。
$asm = 'C:\Program Files\VisionMaster4.4.0\Applications\myLibs\VisionMasterMain.dll'
$ilspy = Join-Path $env:USERPROFILE '.dotnet\tools\ilspycmd.cmd'
$dst = 'src\Plugin.Wpf\Themes\Assets\Native\Shell\resources'
if (-not (Test-Path $dst)) { New-Item -ItemType Directory -Path $dst -Force | Out-Null }

$skip = @('logo.png', 'logo_vm.png', 'guide_logo.png')
$entries = & $ilspy --list-resources $asm 2>$null
$images = $entries | Where-Object { $_ -match '/resources/.+\.png$' }
Write-Output "命中图片条目: $($images.Count)"

$written = 0
foreach ($entry in $images) {
    $leaf = $entry.Substring($entry.LastIndexOf('/') + 1)
    $name = [System.Uri]::UnescapeDataString($leaf)
    if ($skip -contains $name) { Write-Output "skip(brand): $name"; continue }
    $out = Join-Path (Get-Location) (Join-Path $dst $name)
    # 必须用 Start-Process 重定向：PowerShell 的 > 会把二进制按 UTF-16 文本写出，图片会损坏。
    $proc = Start-Process -FilePath $ilspy -ArgumentList @('--resource', "`"$entry`"", "`"$asm`"") -NoNewWindow -Wait -PassThru -RedirectStandardOutput $out
    if ($proc.ExitCode -ne 0) { throw "提取失败($($proc.ExitCode)): $entry" }
    $len = (Get-Item $out).Length
    if ($len -eq 0) { throw "提取为空: $entry" }
    $written++
}
Write-Output "已提取: $written"

