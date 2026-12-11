using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.XmlUi.ParamTabControl;

/// <summary>
/// 参数页右栏的脚本渲染宿主。只按 Core 契约向 Ioc 取视图，不引用 Wpf.Release，
/// 从而解开「Wpf.Release → XmlUi」造成的反向引用环。对应原厂 ShellRun.xaml:138
/// 的 VmRenderControl，挂载/卸载对应 ShellRun.xaml.cs:415/471。
///
/// 原厂 ShellRun.xaml:138 上写的三个成员在本类同名保留，供
/// ModuleControls/Shell/ShellRun 逐行迁移后的 code-behind 调用：
///   IImageSource（绑定 ShellRun.CurImage）、ChangeImageComboBoxVisibility（ShellRun.xaml.cs:391）、
///   DrawShape（ShellRun.xaml.cs:368-371）。
/// </summary>
public sealed class SevScriptRenderHostControl : ContentControl
{
	/// <summary>原厂 VmRenderControl.IImageSource（ShellRun.xaml:138）。</summary>
	public static readonly DependencyProperty IImageSourceProperty = DependencyProperty.Register(
		"IImageSource", typeof(ImageData), typeof(SevScriptRenderHostControl), new PropertyMetadata(null, OnIImageSourceChanged));

	/// <summary>
	/// 是否由本宿主自行注册渲染出口。默认 true（既有模板共用）；
	/// ModuleControls/Shell/ShellRun 由参数页寄存器注册（原厂 ShellRun.xaml.cs:415），故置 false，
	/// 避免后注册者覆盖先注册者。
	/// </summary>
	public static readonly DependencyProperty AttachToRenderManagerProperty = DependencyProperty.Register(
		"AttachToRenderManager", typeof(bool), typeof(SevScriptRenderHostControl), new PropertyMetadata(true));

	private ISevScriptRenderControl _renderControl;

	public SevScriptRenderHostControl()
	{
		Loaded += OnLoaded;
		Unloaded += OnUnloaded;
	}

	public ImageData IImageSource
	{
		get => (ImageData)GetValue(IImageSourceProperty);
		set => SetValue(IImageSourceProperty, value);
	}

	public bool AttachToRenderManager
	{
		get => (bool)GetValue(AttachToRenderManagerProperty);
		set => SetValue(AttachToRenderManagerProperty, value);
	}

	private static void OnIImageSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((SevScriptRenderHostControl)d)._renderControl?.SetImage(e.NewValue);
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
		_renderControl.SetImage(IImageSource);
		Content = _renderControl?.View;
		// 可见性归 ShellRun.xaml 的原厂绑定控制：
		// Visibility="{Binding ElementName=ShellControl, Path=IsShowImage, Converter=bool2Visibility}"（原厂 ShellRun.xaml:138）。
		// 此处不得覆盖，否则图像区在脚本未 ShowImage 时也会显示（IsShowImage 默认 false）。
		if (AttachToRenderManager)
		{
			_renderControl?.Attach();
		}
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		if (AttachToRenderManager)
		{
			_renderControl?.Detach();
		}
		Content = null;
		_renderControl = null;
	}

	/// <summary>原厂 VmRenderControl.ChangeImageComboBoxVisibility（ShellRun.xaml.cs:391）。</summary>
	public void ChangeImageComboBoxVisibility(bool flag)
	{
		_renderControl?.ChangeImageComboBoxVisibility(flag);
	}

	/// <summary>原厂 VmRenderControl.DrawShape（ShellRun.xaml.cs:370 转发目标）。</summary>
	public bool DrawShape(object shape)
	{
		return _renderControl?.DrawShape(shape) ?? false;
	}
}
