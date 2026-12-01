Set-Location 'D:\MyWork\SunEyeVision_V2'
$ErrorActionPreference = 'Stop'
$nl = [Environment]::NewLine
$src = 'src\Plugin.Wpf\Controls\Native\Shell\BatchMainWindow'
$dst = 'src\Plugin.Wpf\Controls\Native\Shell\Data'
if (-not (Test-Path $dst)) { New-Item -ItemType Directory -Path $dst -Force | Out-Null }

# 命名空间映射：原厂 using -> 本方 using（顺序敏感，长串在前）
$map = [ordered]@{}
$map['using Apps.UIHelper.Extern;'] = 'using SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern;'
$map['using Apps.XmlUI.ParamTabControl;'] = 'using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTabControl;'
$map['using Apps.XmlUI.ParamTab;'] = 'using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTab;'
$map['using Apps.XmlUI;'] = 'using SunEyeVision.Plugin.Wpf.Native.Common.Logging;'
$map['using Apps.XmlParser.ParamTab;'] = 'using SunEyeVision.SourceParameter.ParamTab;'
$map['using Apps.PcUI.Controls;'] = 'using SunEyeVision.SourceCommon.PcUI.Controls;'
$map['using Apps.PcUI;'] = 'using SunEyeVision.SourceCommon.PcUI;'
$map['using Apps.ColorFun;'] = 'using SunEyeVision.SourceCommon.ColorFun;'
$map['using Apps.Data;'] = 'using SunEyeVision.SourceCommon.Data;'
$map['using Apps.Log;'] = 'using SunEyeVision.SourceCommon.Log;'
$map['using Apps.Localization;'] = 'using SunEyeVision.SourceCommon.GateWay.Localization;'
$map['using Apps.ErrorCode;'] = 'using SunEyeVision.SourceCommon.ErrorCodes;'
$map['using VM.Controls.Core.Utilities;'] = 'using SunEyeVision.Plugin.Wpf.Native.Display.PresentationControls.Core.Utilities;'
$map['using VM.Controls;'] = 'using SunEyeVision.SourceCommon.Controls;'
$map['using VM.Core;'] = 'using SunEyeVision.SourceModel.Model;'
$map['using VM.PlatformSDKCS;'] = 'using SunEyeVision.SourceCommon.PlatformSDKCS;'
$map['using VM.User;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.User;'
$map['using VM.AppData;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.AppData;'
$map['using VM.Utility.SingleInstance;'] = 'using SunEyeVision.SourceCommon.Utility.SingleInstance;'
$map['using VM.Utility;'] = 'using SunEyeVision.SourceCommon.Utility;'
$map['using VMControls.Data;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.ControlsData;'
$map['using VMControls.Interface;'] = 'using SunEyeVision.SourceContracts;'
$map['using VMControls.WPF.GlobalUI;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.GlobalUI;'
$map['using VMControls.WPF.DataForUI;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.DataForUI;'
$map['using VMControls.WPF.Base;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.Base;'
$map['using VMControls.WPF;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls;'
$map['using Mvvm.Commands;'] = 'using SunEyeVision.SourceCommon.Mvvm.Commands;'
$map['using Hik.Xml;'] = 'using SunEyeVision.SourceCommon.Xml;'
$map['using Hik.Util;'] = 'using SunEyeVision.SourceCommon.Utility;'
$map['using DirectoryBrowser;'] = 'using SunEyeVision.SourceCommon.DirectoryBrowser;'
$map['using PasswordWindowUI;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.PasswordWindowUI;'
$map['using starshipxac.Shell;'] = 'using SunEyeVision.SourceCommon.Shell.Shell;'
$map['using starshipxac.Windows.Shell.Dialogs.Controls;'] = 'using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;'
$map['using starshipxac.Windows.Shell.Dialogs;'] = 'using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs;'
$map['using UIVersionControlManager;'] = 'using SunEyeVision.SourceCommon.VersionControl;'
$map['using Frontend.Base.Interface;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.FrontendDesign;'
$map['using Frontend.Base;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.FrontendDesign;'
$map['using FrontendUI.Design.Helper;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.FrontendDesign;'
$map['using FrontendUI.Design;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.FrontendDesign;'
$map['using VisionMaster.AppMainWindow;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Data.AppMainWindow;'
$map['using VisionMaster.Project;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Data.Project;'
$map['using VisionMasterMain.AppMainWindow;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Views.AppMainWindow;'
$map['using VisionMasterMain;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Views;'
# 未迁移子功能（占位类型集中在本方 Unmigrated 命名空间，见 UnmigratedSeams.cs）
$map['using GlobalScriptUI;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript;'
$map['using ModuleParamTool;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Unmigrated.ModuleParamTool;'
$map['using VM.CalibGuide;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Unmigrated.CalibGuide;'
$map['using VM.WatchDog;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Unmigrated.WatchDog;'
$map['using TaskScheduler;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Unmigrated.TaskScheduler;'
# 原厂 Apps.Json 是内嵌 Json.NET 副本，本方无对应；全批仅一处只读解析，转正时改 System.Text.Json.JsonDocument
$map['using Apps.Json;'] = ''

$nsMap = [ordered]@{}
$nsMap['namespace VisionMaster.AppMainWindow;'] = 'namespace SunEyeVision.Plugin.Wpf.Native.Shell.Data.AppMainWindow;'
$nsMap['namespace VisionMaster.Project;'] = 'namespace SunEyeVision.Plugin.Wpf.Native.Shell.Data.Project;'
$nsMap['namespace VisionMaster;'] = 'namespace SunEyeVision.Plugin.Wpf.Native.Shell.Data;'

# 同名类型消歧义别名（原厂分处两个程序集，合并到一个程序集后简单名会 CS0104）
$alias = @{
    'MainWindowData'       = @('using AppData = SunEyeVision.Plugin.Wpf.Native.Shell.AppData.AppData;',
                               'using EndEventArgs = SunEyeVision.SourceContracts.EndEventArgs;')
    'AccessManagerHelper'  = @('using MainWindow = SunEyeVision.Plugin.Wpf.Native.Shell.Views.MainWindow;')
    'TitleMenueItemData'   = @('using MainWindow = SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript.MainWindow;')
}

$names = @('MainWindowData', 'TitleMenueItemData', 'SolutionItemsData', 'SolItem', 'SoftWareData',
           'AccessManagerHelper', 'AccessInfo', 'CPURelateInfo', 'ExternTitleMenueItemData',
           'GlobalToolData', 'ProcedureRunData', 'ProcedureRunPolicy',
           'ProjectManager', 'SolutionItemInfo', 'SolutionUnRedoOperation', 'UnRedo_SolutionData')

$utf8 = New-Object System.Text.UTF8Encoding($false)
foreach ($name in $names) {
    $file = Join-Path $src "$name.cs.pending"
    if (-not (Test-Path $file)) { Write-Output "missing: $name"; continue }
    $text = [System.IO.File]::ReadAllText((Resolve-Path $file))
    foreach ($key in $map.Keys) { $text = $text.Replace($key, $map[$key]) }
    foreach ($key in $nsMap.Keys) { $text = $text.Replace($key, $nsMap[$key]) }
    if ($text.Contains('DelegateCommand')) {
        $text = 'using DelegateCommand = SunEyeVision.SourceCommon.Mvvm.Commands.DelegateCommand;' + $nl + $text
    }
    if ($alias.ContainsKey($name)) {
        $text = (($alias[$name] -join $nl) + $nl) + $text
    }
    [System.IO.File]::WriteAllText((Join-Path (Get-Location) (Join-Path $dst "$name.cs")), $text, $utf8)
    Write-Output "generated: $name"
}
