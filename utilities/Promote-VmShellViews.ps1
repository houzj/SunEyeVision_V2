Set-Location 'D:\MyWork\SunEyeVision_V2'
$ErrorActionPreference = 'Stop'
$nl = [Environment]::NewLine

# 把原厂 VisionMasterMain.dll（含少量 VisionMaster.exe 视图）整批映射到
# src/Plugin.Wpf/Controls/Native/Shell/Views/<分组>/，一次生成、一次转正、集中排错。
$root = 'build_temp\ilspy\main'
$dstRoot = 'src\Plugin.Wpf\Controls\Native\Shell\Views'
if (Test-Path $dstRoot) { Get-ChildItem -Path $dstRoot -Recurse -File | Remove-Item -Force }
if (-not (Test-Path $dstRoot)) { New-Item -ItemType Directory -Path $dstRoot -Force | Out-Null }

# 本轮不带相机 SDK 依赖与品牌启动流程，单独记缺口（见清单 6.x）
$skipFiles = @('AssemblyInfo.cs', 'Resources.cs', 'Settings.cs',
               'DeviceInfo.cs', 'DeviceUtil.cs', 'ModifyIpWindow.xaml', 'ModifyIpWindow.xaml.cs',
               'RemoteServerVerification.xaml', 'RemoteServerVerification.xaml.cs', 'IpAssignmentEnumCvt.cs',
               'ModeSelectionWindow.xaml', 'ModeSelectionWindow.xaml.cs')

# 原厂文件 -> 我方分组目录
$groupOf = @{
    'VisionMasterMain'                             = 'Main'
    'VisionMasterMain.AppMainWindow'               = 'AppMainWindow'
    'VisionMasterMain.AppMainWindow.SoftwareSet'   = 'SoftwareSet'
    'VisionMasterMain.AccessManager'               = 'AccessManager'
    'VisionMasterMain.Converter'                   = 'Converter'
    'VisionMaster.AppMainWindow'                   = 'Guide'
    'VisionMaster'                                 = 'AccessManager'
    'appmainwindow'                                = 'Styles'
}

# 原厂命名空间 -> 我方命名空间（长串在前）
$nsMap = [ordered]@{}
$nsMap['VisionMasterMain.AppMainWindow.SoftwareSet'] = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.SoftwareSet'
$nsMap['VisionMasterMain.AppMainWindow'] = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.AppMainWindow'
$nsMap['VisionMasterMain.AccessManager'] = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.AccessManager'
$nsMap['VisionMasterMain.Converter'] = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.Converter'
$nsMap['VisionMasterMain'] = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main'
$nsMap['VisionMaster.AppMainWindow'] = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide'
$nsMap['VisionMaster'] = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.AccessManager'

# using 映射（与 Promote-ShellMain.ps1 保持一致，另补视图层特有项）
$map = [ordered]@{}
$map['using Apps.UIHelper.Attach;'] = 'using SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Attach;'
$map['using Apps.UIHelper.Extern;'] = 'using SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern;'
$map['using Apps.XmlUI.ParamTabControl;'] = 'using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTabControl;'
$map['using Apps.XmlUI.ParamTab;'] = 'using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTab;'
$map['using Apps.XmlUI;'] = 'using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation;'
$map['using Apps.XmlParser.ParamTab;'] = 'using SunEyeVision.SourceParameter.ParamTab;'
$map['using Apps.Data.Common;'] = 'using SunEyeVision.SourceCommon.Data;'
$map['using Apps.Data;'] = 'using SunEyeVision.SourceCommon.Data;'
$map['using Apps.PcUI.Controls;'] = 'using SunEyeVision.SourceCommon.PcUI.Controls;'
$map['using Apps.PcUI;'] = 'using SunEyeVision.SourceCommon.PcUI;'
$map['using Apps.ColorFun;'] = 'using SunEyeVision.SourceCommon.ColorFun;'
$map['using Apps.Log;'] = 'using SunEyeVision.SourceCommon.Log;'
$map['using Apps.Localization;'] = 'using SunEyeVision.SourceCommon.GateWay.Localization;'
$map['using Apps.ErrorCode;'] = 'using SunEyeVision.SourceCommon.ErrorCodes;'
$map['using VM.Controls.Utility;'] = 'using SunEyeVision.Plugin.Wpf.Native.Display.PresentationControls.Utility;'
$map['using VM.Controls.Core.Utilities;'] = 'using SunEyeVision.Plugin.Wpf.Native.Display.PresentationControls.Core.Utilities;'
$map['using VM.Utility.Convert;'] = 'using SunEyeVision.Plugin.Wpf.Native.Display.ViewUtility.Convert;'
$map['using VM.Controls;'] = 'using SunEyeVision.Plugin.Wpf.Controls.Foundation;'
$map['using VM.Core;'] = 'using SunEyeVision.SourceModel.Model;'
$map['using VM.PlatformSDKCS;'] = 'using SunEyeVision.SourceCommon.PlatformSDKCS;'
$map['using VM.User;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.User;'
$map['using VM.AppData;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.ApplicationData;'
$map['using VM.Utility.SingleInstance;'] = 'using SunEyeVision.SourceCommon.Utility.SingleInstance;'
$map['using VM.Utility;'] = 'using SunEyeVision.SourceCommon.Utility;'
$map['using VMControls.Data;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.ControlsData;'
$map['using VMControls.Interface;'] = 'using SunEyeVision.SourceContracts;'
$map['using VMControls.WPF.GlobalUI;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.GlobalUI;'
$map['using VMControls.WPF.DataForUI;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.DataForUI;'
$map['using VMControls.WPF.Base;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.Base;'
$map['using VMControls.WPF.Release;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls;'
$map['using VMControls.WPF;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls;'
$map['using Mvvm.Commands;'] = 'using SunEyeVision.SourceCommon.Mvvm.Commands;'
$map['using Hik.Xml;'] = 'using SunEyeVision.SourceCommon.Xml;'
$map['using Hik.Util.Security;'] = 'using SunEyeVision.SourceCommon.GateWay.Util;'
$map['using Hik.Util;'] = 'using SunEyeVision.SourceCommon.Utility;'
$map['Hik.Util.StringUtil'] = 'SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil'
$map['using HikPcUI.Commom;'] = 'using SunEyeVision.SourceCommon.Controls.HikPcUI.Commom;'
$map['using HikPcUI.ListView;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTabControl;'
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
$map['using GlobalScriptUI;'] = 'using SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript;'
$map['using VisionMaster.AppMainWindow;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide;'
$map['using VisionMaster.Project;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Data.Project;'
$map['using VisionMasterMain.AppMainWindow.SoftwareSet;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Views.SoftwareSet;'
$map['using VisionMasterMain.AppMainWindow;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Views.AppMainWindow;'
$map['using VisionMasterMain.AccessManager;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Views.AccessManager;'
$map['using VisionMasterMain.Converter;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Converter;'
$map['using VisionMasterMain;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main;'
$map['using VisionMaster;'] = 'using SunEyeVision.Plugin.Wpf.Native.Shell.Views.AccessManager;'

# XAML xmlns 映射（值含 assembly 表示跨程序集；不含则同程序集）
$xamlAsm = @{
    'System.Windows.Interactivity;assembly=System.Windows.Interactivity' = 'Microsoft.Xaml.Behaviors;assembly=Microsoft.Xaml.Behaviors'
    'Microsoft.Expression.Interactivity.Core;assembly=Microsoft.Expression.Interactions' = 'Microsoft.Xaml.Behaviors.Core;assembly=Microsoft.Xaml.Behaviors'
    'Apps.Localization;assembly=Apps.Localization' = 'SunEyeVision.SourceCommon.GateWay.Localization;assembly=SunEyeVision.SourceCommon'
    'VM.Controls;assembly=VM.Controls' = 'SunEyeVision.Plugin.Wpf.Controls.Foundation'
    'VM.Utility.Convert;assembly=VM.Controls' = 'SunEyeVision.Plugin.Wpf.Native.Display.ViewUtility.Convert'
    'Apps.ColorFun;assembly=Apps.ColorFun' = 'SunEyeVision.Plugin.Wpf.Themes.Palettes'
    'Apps.Data.Common;assembly=Apps.Data' = 'SunEyeVision.SourceCommon.Data;assembly=SunEyeVision.SourceCommon'
    'Apps.Data;assembly=Apps.Data' = 'SunEyeVision.SourceCommon.Data;assembly=SunEyeVision.SourceCommon'
    'HikPcUI.Commom;assembly=VM.PcUI' = 'SunEyeVision.Plugin.Wpf.Native.Display.ImageViewport'
    'HikPcUI.Controls;assembly=VM.PcUI' = 'SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Xml.Controls'
    'HikPcUI.ListView;assembly=VM.PcUI' = 'SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTabControl'
    'Apps.XmlUI;assembly=Apps.XmlUI' = 'SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation'
    'Apps.UIHelper.Extern;assembly=Apps.UIHelper' = 'SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern'
    'Apps.UIHelper.Attach;assembly=Apps.UIHelper' = 'SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Attach'
    'VMControls.WPF.GlobalUI;assembly=VMControls.WPF' = 'SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.GlobalUI'
    'VMControls.WPF.Release;assembly=VMControls.WPF.Release' = 'SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls'
    'VMControls.Interface;assembly=VMControls.Interface' = 'SunEyeVision.SourceContracts;assembly=SunEyeVision.SourceContracts'
    'VM.User;assembly=VM.User' = 'SunEyeVision.Plugin.Wpf.Native.Shell.User'
    'VisionMasterMain.AppMainWindow.SoftwareSet' = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.SoftwareSet'
    'VisionMasterMain.AppMainWindow;assembly=VisionMasterMain' = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.AppMainWindow'
    'VisionMasterMain.AppMainWindow' = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.AppMainWindow'
    'VisionMasterMain.Converter' = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.Converter'
    'VisionMasterMain;assembly=VisionMasterMain' = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main'
    'VisionMasterMain' = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main'
    'VisionMaster.AppMainWindow;assembly=VisionMasterMain' = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide'
    'VisionMaster.AppMainWindow' = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide'
    'VisionMaster;assembly=VisionMasterMain' = 'SunEyeVision.Plugin.Wpf.Native.Shell.Views.AccessManager'
}

function Resolve-Group([string]$relPath) {
    $dir = Split-Path $relPath -Parent
    if ([string]::IsNullOrEmpty($dir) -or $dir -eq '.') { return 'Main' }
    $key = ($dir -replace '^\.\\', '' -replace '\\', '.')
    if ($groupOf.ContainsKey($key)) { return $groupOf[$key] }
    if ($groupOf.ContainsKey($dir)) { return $groupOf[$dir] }
    foreach ($k in ($groupOf.Keys | Sort-Object Length -Descending)) {
        if ($key.StartsWith($k)) { return $groupOf[$k] }
    }
    return 'Main'
}

# 原厂 VM.Controls 一个 xmlns 混装三个程序集的类型：生成时按类型拆前缀。
function Split-VmControlsPrefixes([string]$text) {
    $needPc = $false
    $needCtl = $false
    $needKbn = $false
    # KeyboardNavigation 属 PresentationFramework，CommandBinding 属 PresentationCore：
    # 原厂同一个 input 前缀混用，这里按类型拆出 kbn 前缀。
    $kbnPrefixes = [regex]::Matches($text, 'xmlns:([A-Za-z0-9_]+)="clr-namespace:System\.Windows\.Input;assembly=PresentationCore"') |
        ForEach-Object { $_.Groups[1].Value } | Select-Object -Unique
    foreach ($kp in $kbnPrefixes) {
        $ktag = $kp + ':KeyboardNavigation'
        if ($text.Contains($ktag)) {
            $text = $text.Replace($ktag, 'kbn:KeyboardNavigation')
            $needKbn = $true
        }
    }
    $prefixes = [regex]::Matches($text, 'xmlns:([A-Za-z0-9_]+)="clr-namespace:VM\.Controls;assembly=VM\.Controls"') |
        ForEach-Object { $_.Groups[1].Value } | Select-Object -Unique
    foreach ($p in $prefixes) {
        $tag = $p + ':'
        if ($text.Contains($tag + 'IconMenuItem')) {
            $text = $text.Replace($tag + 'IconMenuItem', 'pc:IconMenuItem')
            $needPc = $true
        }
        if ($text.Contains($tag + 'HikContextMenu')) {
            $text = $text.Replace($tag + 'HikContextMenu', 'srcctl:HikContextMenu')
            $needCtl = $true
        }
    }
    $anchor = 'xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"'
    if (-not $text.Contains($anchor)) { return $text }
    $inject = ''
    if ($needPc) { $inject += ' xmlns:pc="clr-namespace:SunEyeVision.Plugin.Wpf.Native.Display.PresentationControls"' }
    if ($needCtl) { $inject += ' xmlns:srcctl="clr-namespace:SunEyeVision.SourceCommon.Controls;assembly=SunEyeVision.SourceControls"' }
    if ($needKbn) { $inject += ' xmlns:kbn="clr-namespace:System.Windows.Input;assembly=PresentationFramework"' }
    if ($text.Contains('Lang:LocalizationResourceDictionary') -or $text.Contains('Lang:ResourceBinding')) {
        # 原厂 LocalizationResourceDictionary / ResourceBinding 与 AppLocalizationService 同命名空间（Apps.Localization）；
        # 本方把这两个拆到 Common.Localization（ResourceBinding 是 Binding 子类，可作 Setter.Value），
        # AppLocalizationService 仍在 GateWay.Localization，因此按类型分前缀。
        $text = $text.Replace('Lang:LocalizationResourceDictionary', 'loc:LocalizationResourceDictionary')
        $text = $text.Replace('Lang:ResourceBinding', 'loc:ResourceBinding')
        $inject += ' xmlns:loc="clr-namespace:SunEyeVision.Plugin.Wpf.Native.Common.Localization"'
    }
    if ($inject.Length -gt 0) { $text = $text.Replace($anchor, $anchor + $inject) }
    return $text
}

# pack URI 改写（确定性规则，不依赖"就近猜测"）
function Rewrite-PackUri([string]$text) {
    # 除 Source 外，原厂还用 NormalIcon/ClickIcon/HoverIcon/BackImage 等属性承载 pack URI。
    $pattern = '"/([A-Za-z0-9_.]+);component([^"]*)"'
    $result = [regex]::Replace($text, $pattern, {
        param($m)
        $asm = $m.Groups[1].Value
        $path = $m.Groups[2].Value
        if ($asm -like 'SunEyeVision.*') { return $m.Value }
        if ($asm -eq 'VisionMasterMain') {
            $leaf = [System.IO.Path]::GetFileName($path).ToLowerInvariant()
            if ($path -match '/Resources/') {
                return '"/SunEyeVision.Plugin.Wpf;component/Themes/Assets/Native/Shell/resources/' + $leaf + '"'
            }
            if ($path -match '/Styles/') {
                return '"/SunEyeVision.Plugin.Wpf;component/Controls/Native/Shell/Views/Styles/' + $leaf + '"'
            }
            return $m.Value
        }
        if ($asm -eq 'Apps.Style') {
            $rel = $path.TrimStart('/').ToLowerInvariant()
            # 字典(.xaml)在 Themes/Native 下，图标等二进制在 Themes/Assets/Native 下（本仓既有布局）。
            if ($rel.EndsWith('.xaml')) {
                return '"/SunEyeVision.Plugin.Wpf;component/Themes/Native/Composition/SharedStyles/' + $rel + '"'
            }
            return '"/SunEyeVision.Plugin.Wpf;component/Themes/Assets/Native/Composition/SharedStyles/' + $rel + '"'
        }
        if ($asm -eq 'Apps.XmlUI') {
            $leaf = [System.IO.Path]::GetFileName($path).ToLowerInvariant()
            return '"/SunEyeVision.Plugin.Wpf;component/Themes/Native/Composition/ParameterPresentation/styles/' + $leaf + '"'
        }
        return $m.Value
    })
    return $result
}

# 品牌接缝：原厂 logo png 一律换成自研矢量 BrandLogo（Themes/Branding/Logo.xaml）
function Rewrite-BrandLogo([string]$text) {
    $text = [regex]::Replace($text, 'Source="[^"]*/resources/logo(_vm)?\.png"', 'Source="{DynamicResource SunEyeVision.BrandLogo}"')
    $text = $text.Replace('<Image Name="aboutLogoImg" Width="140" Height="60"',
                          '<Image Name="aboutLogoImg" Source="{DynamicResource SunEyeVision.BrandLogo}" Width="140" Height="60"')
    return $text
}

function Strip-CreateDelegate([string]$text) {
    # ilspy 反编译会补出手写的 IComponentConnector._CreateDelegate；XAML 编译器生成的 .g.cs 已有同名成员，必须删掉。
    return [regex]::Replace($text,
        '(?s)\s*\[DebuggerNonUserCode\]\s*\[GeneratedCode\("PresentationBuildTasks", "4\.0\.0\.0"\)\]\s*internal Delegate _CreateDelegate\(Type delegateType, string handler\)\s*\{\s*return Delegate\.CreateDelegate\(delegateType, this, handler\);\s*\}',
        '')
}

function Strip-BrandLogoLoad([string]$text) {
    return [regex]::Replace($text,
        '(?s)[ \t]*BitmapImage bitmapImage = new BitmapImage\(\);.*?(imgLogo|titleLogo|aboutLogoImg)\.Source = bitmapImage;\r?\n',
        "$nl`t`t// 品牌接缝：logo 走自研资源（XAML 用 DynamicResource SunEyeVision.BrandLogo），不再读原厂 Resources 下的 png。$nl")
}

$utf8 = New-Object System.Text.UTF8Encoding($true)
$files = Get-ChildItem -Path $root -Recurse -File | Where-Object { $_.Extension -in @('.cs', '.xaml') }
$written = 0
foreach ($f in $files) {
    if ($skipFiles -contains $f.Name) { Write-Output "skip: $($f.Name)"; continue }
    $rel = $f.FullName.Substring((Resolve-Path $root).Path.Length).TrimStart('\')
    $group = Resolve-Group $rel
    $outDir = Join-Path $dstRoot $group
    if (-not (Test-Path $outDir)) { New-Item -ItemType Directory -Path $outDir -Force | Out-Null }
    $text = [System.IO.File]::ReadAllText($f.FullName)

    if ($f.Extension -eq '.cs') {
        foreach ($key in $map.Keys) { $text = $text.Replace($key, $map[$key]) }
        foreach ($key in $nsMap.Keys) { $text = $text.Replace("namespace $key;", "namespace $($nsMap[$key]);") }
        $text = Strip-BrandLogoLoad $text
        $text = Strip-CreateDelegate $text
        $extra = ''
        if ($text.Contains('HikMessageBox')) { $extra += 'using SunEyeVision.SourceCommon.Controls;' + $nl }
        if ($text.Contains('ConfigurationHelper')) { $extra += 'using ConfigurationHelper = SunEyeVision.SourceCommon.Utility.ConfigurationHelper;' + $nl }

        if ($text.Contains('BaseWindow')) { $extra += 'using BaseWindow = SunEyeVision.Plugin.Wpf.Controls.Foundation.BaseWindow;' + $nl }
        if ($group -ne 'Main' -and @('AccessManagerHelper.cs','TitleBar.xaml.cs','TitleToolBar.xaml.cs') -contains $f.Name) { $extra += 'using MainWindow = SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main.MainWindow;' + $nl }
        if ($extra.Length -gt 0) { $text = $extra + $text }
        if ($text.Contains('DelegateCommand')) {
            $text = 'using DelegateCommand = SunEyeVision.SourceCommon.Mvvm.Commands.DelegateCommand;' + $nl + $text
        }
    } else {
        $text = [regex]::Replace($text, '(?<![A-Za-z:])Name="([A-Za-z_][A-Za-z0-9_]*)"', 'x:Name="$1"')
        $text = Split-VmControlsPrefixes $text
        foreach ($key in ($xamlAsm.Keys | Sort-Object Length -Descending)) {
            $text = $text.Replace("clr-namespace:$key", "clr-namespace:$($xamlAsm[$key])")
        }
        foreach ($key in $nsMap.Keys) {
            $text = $text.Replace("x:Class=`"$key.", "x:Class=`"$($nsMap[$key]).")
        }
        $text = Rewrite-PackUri $text
        $text = Rewrite-BrandLogo $text
    }

    [System.IO.File]::WriteAllText((Join-Path $outDir $f.Name), $text, $utf8)
    $written++
}
Write-Output "generated: $written"
