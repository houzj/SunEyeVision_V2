Set-Location 'D:\MyWork\SunEyeVision_V2'
$ErrorActionPreference = 'Stop'
$nl = [Environment]::NewLine

$dstRoot = 'src\Plugin.Wpf\Controls\Native\Shell\External'
if (-not (Test-Path $dstRoot)) { New-Item -ItemType Directory -Path $dstRoot -Force | Out-Null }

$map = [ordered]@{}
$map['using Apps.Data;'] = 'using SunEyeVision.SourceCommon.Data;'
$map['using Apps.Log;'] = 'using SunEyeVision.SourceCommon.Log;'
$map['using Apps.Localization;'] = 'using SunEyeVision.SourceCommon.GateWay.Localization;'
$map['using VM.Controls;'] = 'using SunEyeVision.SourceCommon.Controls;'
$map['using VM.Utility.SingleInstance;'] = 'using SunEyeVision.SourceCommon.Utility.SingleInstance;'
$map['using VM.Utility;'] = 'using SunEyeVision.SourceCommon.Utility;'
$map['using VM.PlatformSDKCS;'] = 'using SunEyeVision.SourceCommon.PlatformSDKCS;'
$map['using VM.Core;'] = 'using SunEyeVision.SourceModel.Model;'
$map['using VMControls.Interface;'] = 'using SunEyeVision.SourceContracts;'
$map['using Hik.Util;'] = 'using SunEyeVision.SourceCommon.Utility;'
$map['using Hik.Xml;'] = 'using SunEyeVision.SourceCommon.Xml;'
$map['using HikPcUI.ImageView;'] = 'using SunEyeVision.SourceCommon.Controls.HikPcUI.ImageView;'
$map['using Mvvm.Commands;'] = ''
$map['using VM.User;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.User;'
$map['using VM.AppData;'] = ''

$jobs = @(
    @{ Asm = 'VM.User'; Ns = 'SunEyeVision.Plugin.Wpf.Native.Shell.User'; Names = @('CodeManager', 'AccessUser', 'AccessUserInfo') },
    @{ Asm = 'VM.AppData'; Ns = 'SunEyeVision.Plugin.Wpf.Native.Shell.AppData'; Names = @('AppData', 'AppDataFactory') },
    @{ Asm = 'VMControls.Data'; Ns = 'SunEyeVision.Plugin.Wpf.Native.Shell.ControlsData'; Names = @('VmGlobalToolData', 'ToolBoxData', 'ToolBoxItemData', 'MainViewData', 'ModuleResultViewData', 'GlobalToolDataItem', 'ToolItemTypeEnum') }
)

$utf8 = New-Object System.Text.UTF8Encoding($false)

foreach ($job in $jobs) {
    foreach ($name in $job.Names) {
        $src = "src\Plugin.Wpf\Controls\Native\Shell\BatchMainWindow\External\$($job.Asm)\$($job.Asm)\$name.cs.pending"
        if (-not (Test-Path $src)) { Write-Output "missing: $name"; continue }
        $text = [System.IO.File]::ReadAllText((Resolve-Path $src))
        foreach ($key in $map.Keys) { $text = $text.Replace($key, $map[$key]) }
        $text = $text.Replace("namespace $($job.Asm);", "namespace $($job.Ns);")

        if ($text.Contains('ConfigurationHelper')) {
            $text = 'using ConfigurationHelper = SunEyeVision.SourceCommon.Utility.ConfigurationHelper;' + $nl + $text
        }
        if ($name -eq 'ToolBoxData') {
            $text = $text.Replace('AppData.ModulesDir', 'SunEyeVision.Plugin.Wpf.Native.Shell.AppData.AppData.ModulesDir')
        }
        if ($name -eq 'ToolBoxItemData') {
            $text = $text.Replace('"VM.Core.VmModule"', '"SunEyeVision.SourceModel.Model.VmModule"')
            $text = 'using SunEyeVision.SourceCommon.UtilSpace;' + $nl + $text
        }
        if ($text.Contains('DelegateCommand')) {
            $text = $text.Replace('DelegateCommand<', 'SunEyeVision.SourceCommon.Mvvm.Commands.DelegateCommand<')
            $text = $text.Replace('new DelegateCommand(', 'new SunEyeVision.SourceCommon.Mvvm.Commands.DelegateCommand(')
            $text = $text.Replace(' DelegateCommand ', ' SunEyeVision.SourceCommon.Mvvm.Commands.DelegateCommand ')
        }

        [System.IO.File]::WriteAllText((Join-Path (Get-Location) (Join-Path $dstRoot "$name.cs")), $text, $utf8)
        Write-Output "promoted: $name"
    }
}
