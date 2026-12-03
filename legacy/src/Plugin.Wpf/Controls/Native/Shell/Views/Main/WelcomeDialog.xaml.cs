using System.Windows;
using System.Windows.Markup;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main;

/// <summary>
/// 启动闪屏。
///
/// 原厂实现从 <c>&lt;exe&gt;\WelcomePage.GIF</c> 加载启动动画（<c>WelcomeDialog.xaml.cs:14</c>），
/// 本平台不取用原厂像素，改为本方品牌闪屏（<c>SunEyeVision.BrandLogo</c> + 版本号），
/// 版本经 <c>NativeShellBootstrap.GetVersionText()</c> 读取（rule-022 单一真源）。
/// </summary>
public partial class WelcomeDialog : Window, IComponentConnector
{
    public WelcomeDialog()
    {
        InitializeComponent();
        versionText.Text = NativeShellBootstrap.GetVersionText();
    }

    /// <summary>更新闪屏状态文案（启动阶段的进度提示）。</summary>
    public void UpdateStatus(string status)
    {
        statusText.Text = status;
    }
}
