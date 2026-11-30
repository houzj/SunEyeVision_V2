using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public partial class EventConfigMainUI : UserControl, IComponentConnector
{
	public static readonly DependencyProperty ParamTitleProperty = DependencyProperty.Register("ParamTitle", typeof(object), typeof(EventConfigMainUI), new PropertyMetadata(""));

	public string ParamTitle
	{
		get
		{
			return (string)GetValue(ParamTitleProperty);
		}
		set
		{
			SetValue(ParamTitleProperty, value);
		}
	}

	public EventConfigMainUI()
	{
		InitializeComponent();
	}

	private void tvDevList_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (sender is TreeView treeView)
		{
			ReceiveDataItemMgr.Instance.SelectedItem = treeView.SelectedItem;
		}
	}
}
