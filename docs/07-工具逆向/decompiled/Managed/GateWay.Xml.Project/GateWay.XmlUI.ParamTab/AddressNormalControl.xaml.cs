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

public partial class AddressNormalControl : UserControl, IComponentConnector
{
	private double CustomParamCHWidth = 748.0;

	private double CustomParamENWidth = 748.0;

	public AddressNormalControl()
	{
		InitializeComponent();
	}

	private void AddressNormalControl_Loaded(object sender, RoutedEventArgs e)
	{
		if (DataContext is AddressDataSet addressDataSet)
		{
			curAddressGridControl.Owner = addressDataSet;
			addressDataSet.addressGrid = curAddressGridControl;
			addressDataSet.ItemWidthA = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENWidth : CustomParamCHWidth);
			addressDataSet.AddressWidthA = addressDataSet.ItemWidthA - 8.0;
			addressDataSet.ShowType = AppLocalizationService.GetLang("Lang_GridHide");
		}
	}

	private void m_btnFullScreen_Click(object sender, RoutedEventArgs e)
	{
		curAddressGridControl.isMax = true;
		FullScreen fullScreen = new FullScreen();
		fullScreen.DataContext = DataContext;
		gridView.Children.Remove(curAddressGridControl);
		fullScreen.SetChild(curAddressGridControl);
		fullScreen.ShowDialog();
		fullScreen.RemoveChild();
		gridView.Children.Add(curAddressGridControl);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
