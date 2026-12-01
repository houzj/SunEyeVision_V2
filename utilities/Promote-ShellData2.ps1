Set-Location 'D:\MyWork\SunEyeVision_V2'
$ErrorActionPreference = 'Stop'
$nl = [Environment]::NewLine
$src = 'src\Plugin.Wpf\Controls\Native\Shell\BatchMainWindow'
$dst = 'src\Plugin.Wpf\Controls\Native\Shell\External'
if (-not (Test-Path $dst)) { New-Item -ItemType Directory -Path $dst -Force | Out-Null }

$map = [ordered]@{}
$map['using Apps.Data;'] = 'using SunEyeVision.SourceCommon.Data;'
$map['using Apps.Log;'] = 'using SunEyeVision.SourceCommon.Log;'
$map['using Apps.Localization;'] = 'using SunEyeVision.SourceCommon.GateWay.Localization;'
$map['using Apps.ErrorCode;'] = 'using SunEyeVision.SourceCommon.ErrorCodes;'
$map['using Apps.XmlUI;'] = 'using SunEyeVision.Plugin.Wpf.Native.Common.Logging;'
$map['using Apps.XmlUI.ParamTabControl;'] = 'using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation;'
$map['using Apps.UIHelper.Extern;'] = 'using SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern;'
$map['using VM.Controls;'] = 'using SunEyeVision.SourceCommon.Controls;'
$map['using VM.Utility.SingleInstance;'] = 'using SunEyeVision.SourceCommon.Utility.SingleInstance;'
$map['using VM.Utility;'] = 'using SunEyeVision.SourceCommon.Utility;'
$map['using VM.PlatformSDKCS;'] = 'using SunEyeVision.SourceCommon.PlatformSDKCS;'
$map['using VM.Core;'] = 'using SunEyeVision.SourceModel.Model;'
$map['using VMControls.Interface;'] = 'using SunEyeVision.SourceContracts;'
$map['using VMControls.Data;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.ControlsData;'
$map['using Mvvm.Commands;'] = 'using SunEyeVision.SourceCommon.Mvvm.Commands;'

$names = @('TitleMenueItemData', 'SolutionItemsData', 'SolItem', 'SoftWareData', 'AccessManagerHelper',
           'ProcedureRunData', 'ProcedureRunPolicy', 'CPURelateInfo', 'GlobalToolData',
           'ExternTitleMenueItemData', 'MainWindowData', 'App')

$utf8 = New-Object System.Text.UTF8Encoding($false)
foreach ($name in $names) {
    $file = Join-Path $src "$name.cs.pending"
    if (-not (Test-Path $file)) { Write-Output "missing: $name"; continue }
    $text = [System.IO.File]::ReadAllText((Resolve-Path $file))
    foreach ($key in $map.Keys) { $text = $text.Replace($key, $map[$key]) }
    $text = $text.Replace('namespace VisionMaster.AppMainWindow;', 'namespace SunEyeVision.Plugin.Wpf.Native.Shell.Data;')
    $text = $text.Replace('namespace VisionMaster;', 'namespace SunEyeVision.Plugin.Wpf.Native.Shell.Data;')
    [System.IO.File]::WriteAllText((Join-Path (Get-Location) (Join-Path $dst "$name.cs")), $text, $utf8)
    Write-Output "generated: $name"
}
