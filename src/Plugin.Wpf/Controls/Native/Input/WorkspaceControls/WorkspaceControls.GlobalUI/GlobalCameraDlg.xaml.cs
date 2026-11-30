using System;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.Data;
using SunEyeVision.SourceParameter.ParamTab;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.Plugin.Wpf.Native.Numeric.Presentation.Controls;
using SunEyeVision.Plugin.Wpf.Native.Display.PresentationControls.Utility;
using SunEyeVision.SourceModel.Model;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.View.Utility;
using SunEyeVision.Plugin.Wpf.Native.Display.ViewUtility;
using SunEyeVision.SourceCommon.VMUtility.SingleInstance;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.GlobalUI;

/// <summary>
/// GlobalCameraDialog.xaml 的交互逻辑
/// </summary>
/// <summary>
/// GlobalCameraDlg
/// </summary>
public partial class GlobalCameraDlg : BaseWindow, IComponentConnector
{
	private DelegateCommand _openHelpCommand;

	/// <summary>
	/// 打开对应模块的帮助文档网页
	/// </summary>
	public DelegateCommand OpenHelpCommand
	{
		get
		{
			if (_openHelpCommand == null)
			{
				_openHelpCommand = new DelegateCommand(ExecuteOpenHelp);
			}
			return _openHelpCommand;
		}
	}

	private void ExecuteOpenHelp()
	{
		string toolItemInfoPath = CurrentPathHelper.Instance.GetCurrentPath() + "\\\\Resources\\GlobalCamera\\\\ToolItemInfo.xml";
		HelpDocumentUtil.OpenHelpDocument(toolItemInfoPath);
	}

	public GlobalCameraDlg()
	{
		InitializeComponent();
		DataContext = GlobalCameraManager.Instance;
		if (GlobalCameraManager.Instance.CurDeviceA == null)
		{
			return;
		}
		IData data;
		if ((data = GlobalCameraManager.Instance.CurDeviceA?.Params) != null)
		{
			if (data is ModuleParam param)
			{
				GlobalCameraManager.Instance.Root = param.GetParamRoot();
			}
		}
		else
		{
			GlobalCameraManager.Instance.Root = new AlgorithmTabRoot(GlobalCameraManager.Instance.CurDeviceA?.Params);
		}
		GlobalCameraManager.Instance.Root?.GetItemsValueUnit();
	}

	private void tbName_GotFocus(object sender, RoutedEventArgs e)
	{
		DevList.SelectedItem = DevList.Items.OfType<object>().FirstOrDefault((object p) => p == (sender as FrameworkElement).DataContext);
	}

	private void Confirm_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void GlobalModuleWindow_Closed(object sender, EventArgs e)
	{
		FunctionCameraManager.Execute("GetCamera");
		FunctionCameraManager.GetCamerXml(0u, "Release");
	}
}
