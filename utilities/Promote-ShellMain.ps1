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
$map['using VM.Controls;'] = 'using SunEyeVision.Plugin.Wpf.Controls.Foundation;'
$map['using VM.Core;'] = 'using SunEyeVision.SourceModel.Model;'
$map['using VM.PlatformSDKCS;'] = 'using SunEyeVision.SourceCommon.PlatformSDKCS;'
$map['using VM.User;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.User;'
$map['using VM.AppData;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.ApplicationData;'
$map['using VM.Utility.SingleInstance;'] = 'using SunEyeVision.SourceCommon.Utility.SingleInstance;'
$map['using VM.Utility;'] = 'using SunEyeVision.SourceCommon.Utility;'
$map['using VMControls.Data;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.ControlsData;'
$map['using VMControls.Interface;'] = 'using SunEyeVision.SourceContracts;'
$map['using VMControls.RenderInterface;'] = 'using SunEyeVision.SourceContracts;'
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
$map['using VisionMasterMain;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main;'
# 未迁移子功能（占位类型集中在本方 Unmigrated 命名空间，见 UnmigratedSeams.cs）
$map['using GlobalScriptUI;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript;'
$map['using ModuleParamTool;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Unmigrated.ModuleParamTool;'
$map['using VM.CalibGuide;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Unmigrated.CalibGuide;'
$map['using VM.WatchDog;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Unmigrated.WatchDog;'
$map['using TaskScheduler;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Unmigrated.TaskScheduler;'
# 原厂 Apps.Json 是内嵌 Json.NET 副本，本方无对应；全批仅一处只读解析，转正时改 System.Text.Json.JsonDocument
$map['using Apps.Json;'] = ''

$fullMap = [ordered]@{}
$fullMap['VM.PlatformSDKCS.'] = 'SunEyeVision.SourceCommon.PlatformSDKCS.'
$fullMap['VMControls.WPF.DataForUI.'] = 'SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.DataForUI.'
$fullMap['Apps.UIHelper.Extern.'] = 'SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern.'
$fullMap['Hik.Util.StringUtil'] = 'SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil'
$fullMap['Apps.Localization.'] = 'SunEyeVision.SourceCommon.GateWay.Localization.'
$fullMap['Apps.Log.'] = 'SunEyeVision.SourceCommon.Log.'
$fullMap['VM.User.'] = 'SunEyeVision.Plugin.Wpf.Native.Shell.User.'
$fullMap['VM.Core.'] = 'SunEyeVision.SourceModel.Model.'
$fullMap['VM.Utility.'] = 'SunEyeVision.SourceCommon.Utility.'

$nsMap = [ordered]@{}
$nsMap['namespace VisionMaster.AppMainWindow;'] = 'namespace SunEyeVision.Plugin.Wpf.Native.Shell.Data.AppMainWindow;'
$nsMap['namespace VisionMaster.Project;'] = 'namespace SunEyeVision.Plugin.Wpf.Native.Shell.Data.Project;'
$nsMap['namespace VisionMaster;'] = 'namespace SunEyeVision.Plugin.Wpf.Native.Shell.Data;'

# 同名类型消歧义别名（原厂分处两个程序集，合并到一个程序集后简单名会 CS0104）
$alias = @{
    'MainWindowData'       = @('using AppData = SunEyeVision.Plugin.Wpf.Native.Shell.ApplicationData.AppData;',
                               'using EndEventArgs = SunEyeVision.SourceContracts.EndEventArgs;')
    'AccessManagerHelper'  = @('using MainWindow = SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main.MainWindow;')
    'TitleMenueItemData'   = @('using MainWindow = SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript.MainWindow;')
}

$names = @('MainWindowData', 'TitleMenueItemData', 'SolutionItemsData', 'SolItem', 'SoftWareData',
           'AccessManagerHelper', 'AccessInfo', 'CPURelateInfo', 'ExternTitleMenueItemData',
           'GlobalToolData', 'ProcedureRunData', 'ProcedureRunPolicy',
           'ProjectManager', 'SolutionItemInfo', 'SolutionUnRedoOperation', 'UnRedo_SolutionData', 'AccessManager', 'EncryptDefine', 'SystemConfigManager')

$utf8 = New-Object System.Text.UTF8Encoding($false)
foreach ($name in $names) {
    $file = Join-Path $src "$name.cs.pending"
    if (-not (Test-Path $file)) { Write-Output "missing: $name"; continue }
    $text = [System.IO.File]::ReadAllText((Resolve-Path $file))
    foreach ($key in $map.Keys) { $text = $text.Replace($key, $map[$key]) }
    foreach ($key in $fullMap.Keys) { $text = $text.Replace($key, $fullMap[$key]) }
    foreach ($key in $nsMap.Keys) { $text = $text.Replace($key, $nsMap[$key]) }
    $text = $text.Replace('switch (loginUser - 1)', 'switch ((int)loginUser - 1)')
    $text = $text.Replace('.GetOperatorCode(ref ', '.GetOperatorCode(out ')
    $text = $text.Replace('new DelegateCommand()', 'new DelegateCommand(() => { })')
    $text = $text.Replace('App.ShowMainWindow()', 'Program.ShowMainWindow()')
    $text = $text.Replace('VM.Controls.', 'SunEyeVision.SourceCommon.Controls.')
    $text = [regex]::Replace($text, '\.(Get[A-Za-z]*Code)\(ref ([^,]+), ref ([^)]+)\)', '.$1(out $2, out $3)')
    $text = [regex]::Replace($text, '\.(Get[A-Za-z]*Code)\(out ([^,]+), ref ([^)]+)\)', '.$1(out $2, out $3)')
    $text = $text.Replace('.OpenSolution(true, ref ', '.OpenSolution(true, out ')
    $text = $text.Replace('OpenFileDialog val = new OpenFileDialog', 'SunEyeVision.SourceCommon.DirectoryBrowser.OpenFileDialog val = new SunEyeVision.SourceCommon.DirectoryBrowser.OpenFileDialog')
    if ($text.Contains('DelegateCommand')) {
        $text = 'using DelegateCommand = SunEyeVision.SourceCommon.Mvvm.Commands.DelegateCommand;' + $nl + $text
    }
    if ($alias.ContainsKey($name)) {
        $text = (($alias[$name] -join $nl) + $nl) + $text
    }
    $extra = ''
    $common = @{
        'BaseWindow' = 'using BaseWindow = SunEyeVision.Plugin.Wpf.Controls.Foundation.BaseWindow;'
        'MessageIcons' = 'using MessageIcons = SunEyeVision.SourceCommon.Controls.MessageIcons;'
        'MessageButtons' = 'using MessageButtons = SunEyeVision.SourceCommon.Controls.MessageButtons;'
        'DialogResult' = 'using DialogResult = SunEyeVision.SourceCommon.Controls.DialogResult;'
        'LogHelper' = 'using LogHelper = SunEyeVision.SourceCommon.Log.LogHelper;'
        'CodeManager' = 'using CodeManager = SunEyeVision.Plugin.Wpf.Native.Shell.User.CodeManager;'
        'AccessUser' = 'using AccessUser = SunEyeVision.Plugin.Wpf.Native.Shell.User.AccessUser;'
        'OpenFileDialog' = 'using OpenFileDialog = Microsoft.Win32.OpenFileDialog;'
        'SaveFileDialog' = 'using SaveFileDialog = SunEyeVision.SourceCommon.DirectoryBrowser.SaveFileDialog;'
        'ShowMessage' = 'using ShowMessage = SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern.ShowMessage;'
        'LocalizationResourceDictionary' = 'using LocalizationResourceDictionary = SunEyeVision.Plugin.Wpf.Native.Common.Localization.LocalizationResourceDictionary;'
    }
    foreach ($ck in $common.Keys) { if ($text.Contains($ck)) { $extra += $common[$ck] + $nl } }
    if ($text.Contains('HikMessageBox')) { $extra += 'using SunEyeVision.SourceCommon.Controls;' + $nl }
    if ($text.Contains('ConfigurationHelper')) { $extra += 'using ConfigurationHelper = SunEyeVision.SourceCommon.Utility.ConfigurationHelper;' + $nl }
    if ($text.Contains('GuideHelper') -or $text.Contains('GuideWindow') -or $text.Contains('AboutMessageBox') -or $text.Contains('BrowserHelper') -or $text.Contains('VersionInfo')) {
        $extra += 'using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide;' + $nl
    }
    if ($text.Contains('SoftwareSetDlg') -or $text.Contains('SolutionManagerDialog') -or $text.Contains('LoginWindow') -or $text.Contains('SoftwarePage') -or $text.Contains('SolPage') -or $text.Contains('CollectionPage') -or $text.Contains('ProcedureRunPage')) {
        $extra += 'using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main;' + $nl
    }
    if ($extra.Length -gt 0) { $text = $extra + $text }
    if ($name -eq 'MainWindowData') {
        # 品牌接缝：标题栏 logo 用自研品牌图形，不加载原厂 Resources\logo_VM.png。
        $logoReplacement = @'
	public ImageSource LogoImage
	{
		get
		{
			// 品牌接缝：标题栏 logo 用自研品牌图形（Themes/Branding/Logo.xaml 的 SunEyeVision.BrandLogo），
			// 不加载原厂 Resources\logo_VM.png（原厂品牌标识按用户决定不取用）。
			return Application.Current?.TryFindResource("SunEyeVision.BrandLogo") as ImageSource;
		}
	}
'@
        $text = [regex]::Replace($text, '(?s)	public ImageSource LogoImage\s*\{.*??
	\}', $logoReplacement.TrimEnd())
    }
    if ($name -eq 'SoftWareData') {
        # 开机自启依赖原厂 Interop.TaskScheduler COM，本平台归安装器/系统集成，未接入前显式失败。
        $text = $text.Replace('using SunEyeVision.Plugin.Wpf.Native.Shell.Unmigrated.TaskScheduler;' + $nl, '')
        $text = [regex]::Replace($text,
            '(?s)private void SetAutoLaunch\(bool\? bIsAutoLaunch, int nDelayTime\)\s*\{.*?
	\}',
            'private void SetAutoLaunch(bool? bIsAutoLaunch, int nDelayTime)' + $nl +
            '	{' + $nl +
            '		// 原厂用 TaskScheduler COM（Interop.TaskScheduler）写登录任务；本平台把“开机自启”归入安装器/系统集成，' + $nl +
            '		// 该 COM 互操作尚未接入，这里显式失败，避免静默不生效。' + $nl +
            '		throw new NotSupportedException("开机自启（计划任务）尚未接入：依赖 Interop.TaskScheduler COM 互操作。");' + $nl +
            '	}')
    }
    [System.IO.File]::WriteAllText((Join-Path (Get-Location) (Join-Path $dst "$name.cs")), $text, $utf8)
    Write-Output "generated: $name"
}
