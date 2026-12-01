# 把 VisionMaster 运行期依赖（模块声明 + 模块 Runtime + 基础托管库 + 语言包）部署到本方发布目录。
# 这些是原厂二进制，不入库（.gitignore 忽略 libs/visionmaster/runtime/ 与发布产物），
# 与 libs/halcon/runtime 同一模式：开发机一次性准备，发布时随安装包提供。
#
# 用法：
#   powershell -ExecutionPolicy Bypass -File utilities/Prepare-VisionMasterRuntime.ps1
#   powershell -ExecutionPolicy Bypass -File utilities/Prepare-VisionMasterRuntime.ps1 -Target 'D:\...\SunEyeVision_v1.0.0\SunEyeVision'
param(
    [string]$VmRoot = 'C:\Program Files\VisionMaster4.4.0',
    [string]$Target = 'D:\MyWork\SunEyeVision_V2\Release\SunEyeVision_v1.0.0\SunEyeVision',
    [switch]$IncludeMyLibs = $true,
    [switch]$IncludeResources = $false
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path $VmRoot)) { throw "找不到原厂安装目录：$VmRoot" }
if (-not (Test-Path $Target)) { throw "找不到目标发布目录：$Target" }

function Copy-Tree([string]$source, [string]$dest, [string]$label) {
    if (-not (Test-Path $source)) {
        Write-Warning "[$label] 源不存在，跳过：$source"
        return
    }
    $start = Get-Date
    Copy-Item -Path (Join-Path $source '*') -Destination $dest -Recurse -Force
    $elapsed = (Get-Date) - $start
    Write-Output "[$label] 完成，用时 $([int]$elapsed.TotalSeconds)s：$source -> $dest"
}

# 1) 模块声明 + 模块 Runtime（VmSolution 静态初始化就要求该目录存在）
$moduleSource = Join-Path $VmRoot 'Development\V4.x\ComControls\Assembly\Module(sp)\x64'
$moduleDest = Join-Path $Target 'Module(sp)\x64'
New-Item -ItemType Directory -Path $moduleDest -Force | Out-Null
Copy-Tree $moduleSource $moduleDest 'Module(sp)'

# 2) 基础托管库（VM.Core / VM.PlatformSDKCS / VM.Controls 等）
if ($IncludeMyLibs) {
    $myLibsSource = Join-Path $VmRoot 'Applications\myLibs'
    $myLibsDest = Join-Path $Target 'myLibs'
    New-Item -ItemType Directory -Path $myLibsDest -Force | Out-Null
    Copy-Tree $myLibsSource $myLibsDest 'myLibs'
}

# 3) 语言包（AppLocalizationService 按 <exe>/Lang/<culture>.xaml 读取）
$langSource = Join-Path $VmRoot 'Applications\Lang'
if (Test-Path $langSource) {
    $langDest = Join-Path $Target 'Lang'
    New-Item -ItemType Directory -Path $langDest -Force | Out-Null
    Copy-Tree $langSource $langDest 'Lang'
}

# 4) Resources：默认不整目录覆盖（本方已有 ToolBar/MenuItems，且不得引入原厂品牌图）。
#    需要时按子目录显式补齐，例如 -IncludeResources 后再手工挑选。
if ($IncludeResources) {
    $resSource = Join-Path $VmRoot 'Applications\Resources'
    $resDest = Join-Path $Target 'Resources'
    New-Item -ItemType Directory -Path $resDest -Force | Out-Null
    Get-ChildItem -Path $resSource -Directory | Where-Object { $_.Name -notin @('ToolBar') } | ForEach-Object {
        Copy-Tree $_.FullName (Join-Path $resDest $_.Name) "Resources\$($_.Name)"
    }
}

Write-Output '完成。提示：SourceModel.VmSolution 静态初始化要求 <exe>\Module(sp)\x64 存在，缺则该进程无法启动。'
