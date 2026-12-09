using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.FrontendUI.Design.View;

public partial class DeviceSelectPanel : Control, IComponentConnector
{
	public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register("ItemsSource", typeof(IEnumerable), typeof(DeviceSelectPanel), new PropertyMetadata(null));

	public static readonly DependencyProperty BindingPathProperty = DependencyProperty.Register("BindingPath", typeof(string), typeof(DeviceSelectPanel), new PropertyMetadata(null));

	public IEnumerable ItemsSource
	{
		get
		{
			return (IEnumerable)GetValue(ItemsSourceProperty);
		}
		set
		{
			SetValue(ItemsSourceProperty, value);
		}
	}

	public string BindingPath
	{
		get
		{
			return (string)GetValue(BindingPathProperty);
		}
		set
		{
			SetValue(BindingPathProperty, value);
		}
	}

	public DeviceSelectPanel()
	{
		InitializeComponent();
	}
}
