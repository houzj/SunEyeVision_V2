using System.Collections;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.GateWay.Localization;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public partial class CommunicateMainUI : UserControl, IComponentConnector
{
	public CommunicateMainUI()
	{
		InitializeComponent();
	}

	private void tbxReceiveData_TextChanged(object sender, TextChangedEventArgs e)
	{
		tbxRecvData.ScrollToEnd();
		scrollViewerRecvData.ScrollToEnd();
	}

	private void comMainUI_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		CommunicationDeviceMgr.Instance.DeviceList.CollectionChanged -= DeviceList_CollectionChanged;
		CommunicationDeviceMgr.Instance.DeviceList.CollectionChanged += DeviceList_CollectionChanged;
		CommunicationDeviceMgr.Instance.ControllerList.CollectionChanged -= ControllerList_CollectionChanged;
		CommunicationDeviceMgr.Instance.ControllerList.CollectionChanged += ControllerList_CollectionChanged;
	}

	private void ControllerList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			tvDevList.UpdateLayout();
		}
	}

	private void DeviceList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			tvLightList.UpdateLayout();
		}
	}

	private void ClearTreeViewSelection(TreeView treeView)
	{
		foreach (object item in (IEnumerable)treeView.Items)
		{
			if (item is CommunicationDevice communicationDevice)
			{
				communicationDevice.IsSelected = false;
			}
		}
	}

	private void tvDevList_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (tvDevList.SelectedItem is CommunicationDevice communicationDevice)
		{
			CommnunicationsParametersTextBlock.Text = AppLocalizationService.GetLang("通信参数");
			ClearTreeViewSelection(tvLightList);
			CommunicationDeviceMgr.Instance.CurCommDeviceA = communicationDevice;
			communicationDevice.OnPropertyChanged("IsConnected");
		}
	}

	private void tvLightList_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (tvLightList.SelectedItem is CommunicationDevice communicationDevice)
		{
			CommnunicationsParametersTextBlock.Text = AppLocalizationService.GetLang("Lang_Controller_Parameter");
			ClearTreeViewSelection(tvDevList);
			CommunicationDeviceMgr.Instance.CurCommDeviceA = communicationDevice;
			communicationDevice.OnPropertyChanged("IsConnected");
		}
	}
}
