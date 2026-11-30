using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using GateWay.Localization;
using GateWay.XmlParser.ParamTab;
using HikVision.Controls;

namespace GateWayFramework;

public partial class AddCommunicationAddressDlg : BaseWindow, IComponentConnector
{
	private double CustomParamCHWidth = 420.0;

	private double CustomParamENWidth = 440.0;

	public static readonly DependencyProperty CustomWidthProperty = DependencyProperty.Register("CustomWidth", typeof(double), typeof(AddCommunicationAddressDlg), new PropertyMetadata(370.0));

	public static readonly DependencyProperty CustomParamsWidthProperty = DependencyProperty.Register("CustomParamsWidth", typeof(double), typeof(AddCommunicationAddressDlg), new PropertyMetadata(320.0));

	public static readonly DependencyProperty ChildLeftWidthProperty = DependencyProperty.Register("ChildLeftWidth", typeof(double), typeof(AddCommunicationAddressDlg), new PropertyMetadata(89.0));

	private double CustomChileLeftCHWidth = 89.0;

	private double CustomChileLeftENWidth = 160.0;

	private bool bClick;

	public double CustomWidth
	{
		get
		{
			return (double)GetValue(CustomWidthProperty);
		}
		set
		{
			SetValue(CustomWidthProperty, value);
		}
	}

	public double CustomParamsWidth
	{
		get
		{
			return (double)GetValue(CustomParamsWidthProperty);
		}
		set
		{
			SetValue(CustomParamsWidthProperty, value);
		}
	}

	public double ChildLeftWidth
	{
		get
		{
			return (double)GetValue(ChildLeftWidthProperty);
		}
		set
		{
			SetValue(ChildLeftWidthProperty, value);
		}
	}

	public AddCommunicationAddressDlg()
	{
		InitializeComponent();
		Width = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENWidth : CustomParamCHWidth);
		CustomParamsWidth = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENWidth : CustomParamCHWidth) - 50.0;
		ChildLeftWidth = ((AppLocalizationService.GetLang("Language") == "English") ? CustomChileLeftENWidth : CustomChileLeftCHWidth);
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		bool exit = false;
		UIElement uIElement = sender as UIElement;
		ComboBox a;
		VisualTreeHelper.HitTest(uIElement, (DependencyObject potentialHitTestTarget) =>
		{
			if (potentialHitTestTarget is AdornerLayer)
			{
				return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
			}
			if (potentialHitTestTarget is ComboBox)
			{
				a = potentialHitTestTarget as ComboBox;
				exit = true;
				return HitTestFilterBehavior.Stop;
			}
			return HitTestFilterBehavior.Continue;
		}, (HitTestResult result) => HitTestResultBehavior.Stop, new PointHitTestParameters(e.GetPosition(uIElement)));
		if (bClick | exit)
		{
			return;
		}
		ScrollViewer scrollViewer = scrViewDevList;
		if (scrollViewer != null)
		{
			double num = Math.Abs(e.Delta / 2);
			double num2 = 0.0;
			num2 = ((e.Delta <= 0) ? Math.Min(scrollViewer.ScrollableHeight, scrollViewer.VerticalOffset + num) : Math.Max(0.0, scrollViewer.VerticalOffset - num));
			if (num2 != scrollViewer.VerticalOffset)
			{
				scrollViewer.ScrollToVerticalOffset(num2);
				e.Handled = true;
			}
		}
	}

	private void scrViewDevList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		bool exit = false;
		UIElement uIElement = sender as UIElement;
		ComboBox a;
		VisualTreeHelper.HitTest(uIElement, (DependencyObject potentialHitTestTarget) =>
		{
			if (potentialHitTestTarget is AdornerLayer)
			{
				return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
			}
			if (potentialHitTestTarget is ComboBox)
			{
				a = potentialHitTestTarget as ComboBox;
				if (a.IsMouseOver)
				{
					exit = true;
				}
				return HitTestFilterBehavior.Stop;
			}
			return HitTestFilterBehavior.Continue;
		}, (HitTestResult result) => HitTestResultBehavior.Stop, new PointHitTestParameters(e.GetPosition(uIElement)));
		bClick = exit;
	}

	private void dlgAddAddress_Closing(object sender, CancelEventArgs e)
	{
		if (DataContext is AddCommunicateAddress addCommunicateAddress)
		{
			addCommunicateAddress.Close(this);
		}
	}

	private NameValueItem GetDeviceNameValueItem(string moduleName, string deviceNameValueItem)
	{
		if (CommunicationDeviceMgr.Instance.CurCommDeviceA is CommunicationDevice communicationDevice && communicationDevice.ModuleName == moduleName && communicationDevice.AlgorithmItems.TabsA[0] is Tab tab && tab.CategorysA[0] is Category category)
		{
			return category.ItemsA.OfType<NameValueItem>().FirstOrDefault((NameValueItem item) => item.Name == "Communicationmode");
		}
		return null;
	}

	private NameValueItem GetAddressNameValueItem(AddCommunicateAddress communicateAddress, string addressNameValueItem)
	{
		if (communicateAddress != null && communicateAddress.DeviceAddressAlgorithmTabItems.TabsA[0] is Tab tab && tab.CategorysA[0] is Category category)
		{
			return category.ItemsA.OfType<NameValueItem>().FirstOrDefault((NameValueItem item) => item.Name == addressNameValueItem);
		}
		return null;
	}

	private void SetDeviceAndAddressNameValueItem()
	{
		NameValueItem deviceNameValueItem = GetDeviceNameValueItem("ModbusModule", "Communicationmode");
		if (deviceNameValueItem == null || !(DataContext is AddCommunicateAddress addCommunicateAddress))
		{
			return;
		}
		NameValueItem addressNameValueItem = GetAddressNameValueItem(addCommunicateAddress, "ProtocolType");
		if (addressNameValueItem != null && addCommunicateAddress.DeviceAddressAlgorithmTabItems.TabsA[0] is Tab tab)
		{
			if (deviceNameValueItem.Value == "1")
			{
				tab.Collection.Remove(addressNameValueItem);
			}
			else if (!tab.Collection.Contains(addressNameValueItem))
			{
				tab.Collection.Add(addressNameValueItem);
			}
		}
	}

	private void dlgAddAddress_Loaded(object sender, RoutedEventArgs e)
	{
		SetDeviceAndAddressNameValueItem();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
