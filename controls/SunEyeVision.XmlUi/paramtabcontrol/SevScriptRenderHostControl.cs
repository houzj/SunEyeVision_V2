using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;

namespace SunEyeVision.XmlUi.ParamTabControl;

/// <summary>
/// 参数页右栏的脚本渲染宿主。只按 Core 契约向 Ioc 取视图，不引用 Wpf.Release，
/// 从而解开「Wpf.Release → XmlUi」造成的反向引用环。对应原厂 ShellRun.xaml:138
/// 的 VmRenderControl，挂载/卸载对应 ShellRun.xaml.cs:415/471。
/// </summary>
public sealed class SevScriptRenderHostControl : ContentControl
{
	private ISevScriptRenderControl _renderControl;

	public SevScriptRenderHostControl()
	{
		Loaded += OnLoaded;
		Unloaded += OnUnloaded;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		ISevScriptRenderViewFactory factory = Ioc.Get<ISevScriptRenderViewFactory>();
		if (factory == null)
		{
			Visibility = Visibility.Collapsed;
			return;
		}
		_renderControl = factory.Create();
		Content = _renderControl?.View;
		Visibility = Content == null ? Visibility.Collapsed : Visibility.Visible;
		_renderControl?.Attach();
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		_renderControl?.Detach();
		Content = null;
		_renderControl = null;
	}
}
