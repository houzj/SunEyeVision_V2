using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using GateWay.Localization;
using GateWay.Xml.Controls;
using GateWay.XmlParser.ParamTab;

namespace GateWay.XmlUI.ParamTab;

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
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
