using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTab;

public partial class AddressRecvGridControl : UserControl, IComponentConnector
{
	public static readonly DependencyProperty DataSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(AddressRecvGridControl), new PropertyMetadata(null, null));

	public static readonly DependencyProperty AddressIDProperty = DependencyProperty.Register("AddressID", typeof(int), typeof(AddressRecvGridControl), new PropertyMetadata(-1, null));

	public static readonly DependencyProperty AddressRecvDataProperty = DependencyProperty.Register("AddressRecvData", typeof(string), typeof(AddressRecvGridControl), new PropertyMetadata("", null));

	public object DataSource
	{
		get
		{
			return GetValue(DataSourceProperty);
		}
		set
		{
			SetValue(DataSourceProperty, value);
		}
	}

	public int AddressID
	{
		get
		{
			return (int)GetValue(AddressIDProperty);
		}
		set
		{
			SetValue(AddressIDProperty, value);
		}
	}

	public string AddressRecvData
	{
		get
		{
			return (string)GetValue(AddressRecvDataProperty);
		}
		set
		{
			SetValue(AddressRecvDataProperty, value);
		}
	}

	public AddressRecvGridControl()
	{
		InitializeComponent();
	}

	private void Grid_MouseEnter(object sender, MouseEventArgs e)
	{
		borde.BorderBrush = new SolidColorBrush(Colors.Black);
	}

	private void Grid_MouseLeave(object sender, MouseEventArgs e)
	{
		borde.BorderBrush = new SolidColorBrush(Colors.Transparent);
	}
}
