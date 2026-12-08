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
	/// 按设备模块名切换地址区视图：OPC UA 用「浏览树 + 地址列表」面板，其它协议保持原列表。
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
		curAddressGridControla.Visibility = isOpcUa ? Visibility.Collapsed : Visibility.Visible;
		opcUaAddressPanel.Visibility = isOpcUa ? Visibility.Visible : Visibility.Collapsed;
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
