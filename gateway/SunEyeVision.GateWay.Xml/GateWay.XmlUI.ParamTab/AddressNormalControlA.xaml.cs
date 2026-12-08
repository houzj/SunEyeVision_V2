using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.GateWay.Localization;
using SunEyeVision.GateWay.Xml.Controls;
using SunEyeVision.GateWay.XmlParser.ParamTab;

namespace SunEyeVision.GateWay.XmlUI.ParamTab;

public partial class AddressNormalControlA : UserControl, IComponentConnector
{
	private double CustomParamCHWidth = 733.0;

	private double CustomParamENWidth = 733.0;

	public AddressNormalControlA()
	{
		InitializeComponent();
	}

	private void AddressNormalControlA_Loaded(object sender, RoutedEventArgs e)
	{
		if (DataContext is AddressDataSetA addressDataSetA)
		{
			addressDataSetA.ItemWidthA = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENWidth : CustomParamCHWidth);
			addressDataSetA.AddressWidthA = addressDataSetA.ItemWidthA - 8.0;
			ApplyAddressPanelKind(addressDataSetA);
		}
	}

	/// <summary>
	/// OPC UA 设备才显示「调试」入口。
	/// 调试面板只做浏览与看值（辅助排查），生产配置仍走地址列表（数据同步/事件/读写都绑地址）。
	/// 用反射读 ModuleName，避免参数页项目反向依赖数据层。
	/// </summary>
	private void ApplyAddressPanelKind(AddressDataSetA dataSet)
	{
		bool isOpcUa = false;
		object device = dataSet.AddressDevice;
		if (device != null)
		{
			System.Reflection.PropertyInfo property = device.GetType().GetProperty("ModuleName",
				System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			string moduleName = property?.GetValue(device) as string;
			isOpcUa = string.Equals(moduleName, "OpcUaModule", StringComparison.Ordinal);
		}
		btnOpcUaDebug.Visibility = isOpcUa ? Visibility.Visible : Visibility.Collapsed;
	}

	/// <summary>
	/// 打开 OPC UA 调试窗口：地址空间树 + 实时值列表 + 浏览耗时。
	/// 独立窗口而不是替换地址区，避免把「调试视图」和「生产地址配置」混在一起。
	/// </summary>
	private void OnOpenOpcUaDebugClick(object sender, RoutedEventArgs e)
	{
		if (!(DataContext is AddressDataSetA dataSet))
		{
			return;
		}
		Window window = new Window
		{
			Title = "OPC UA 调试（浏览与实时值，只读）",
			Width = 960,
			Height = 600,
			Owner = Window.GetWindow(this),
			WindowStartupLocation = WindowStartupLocation.CenterOwner,
			Content = new OpcUaAddressPanel { DataContext = dataSet.AddressDevice }
		};
		window.ShowDialog();
	}

	private void m_btnFullScren_Click(object sender, RoutedEventArgs e)
	{
		(gridView.Children[0] as AddressGridControlA).AddressWidth = 200.0;
		FullScreen fullScreen = new FullScreen();
		fullScreen.DataContext = DataContext;
		plcAddress.Children.Remove(gridView);
		fullScreen.SetChild(gridView);
		fullScreen.ShowDialog();
		fullScreen.RemoveChild();
		plcAddress.Children.Add(gridView);
		(gridView.Children[0] as AddressGridControlA).AddressWidth = 100.0;
	}

}
