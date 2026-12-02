using System;
using System.Windows;
using System.Windows.Markup;
using SunEyeVision.ColorTheme;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Controls.Wpf.Release;

/// <summary>
/// VmGlobalToolControl.xaml 的交互逻辑
/// </summary>
/// <summary>
/// VmGlobalToolControl
/// </summary>
public partial class SevGlobalToolControl : SevWpfUserControl, IDisposable, IComponentConnector
{
	private ToolControl toolControl;

	public SevGlobalToolControl()
	{
		try
		{
			AssemblyResolveHelper.GetInstance();
			ColorThemesResourceDictionary.GetInstance(this);
			InitializeComponent();
			Loaded += SevParamsConfigControl_Loaded;
			Unloaded += SevParamsConfigControl_Unloaded;
		}
		catch (Exception ex)
		{
			SevExceptionUtil.DoneException(ex);
		}
	}

	private void SevParamsConfigControl_Loaded(object sender, RoutedEventArgs e)
	{
	}

	private void SevParamsConfigControl_Unloaded(object sender, RoutedEventArgs e)
	{
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		toolControl = Template.FindName("toolControl", this) as ToolControl;
	}

	/// <summary>
	/// 初始化（COM组件）
	/// </summary>
	public long GetBaseHandle()
	{
		if (toolControl == null)
		{
			return 0L;
		}
		return toolControl.GetBaseHandle();
	}

	/// <summary>
	/// 释放资源
	/// </summary>
	public void Dispose()
	{
		Template = null;
	}

	/// <summary>
	/// 打开单一的全局控件
	/// </summary>
	public void OpenGlobalVariable()
	{
		toolControl.OpenGloablModule("GlobalVariableSet");
	}

	public void OpenGlobalScript()
	{
		toolControl.OpenGloablModule("GlobalScriptSet");
	}

	public void OpenGlobalCamera()
	{
		toolControl.OpenGloablModule("GlobalCameraSet");
	}

	public void OpenCommunicationManager()
	{
		toolControl.OpenGloablModule("GlobalCommSet");
	}

	public void OpenGlobalTrigger()
	{
		toolControl.OpenGloablModule("GlobalTriggerSet");
	}
}
