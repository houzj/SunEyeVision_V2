using System;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using SunEyeVision.Data;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Controls;
using SunEyeVision.Controls.Utility;
using SunEyeVision.Core;
using SunEyeVision.Utility;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.BaseInterface;

namespace SunEyeVision.Controls.Wpf.GlobalUI;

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
