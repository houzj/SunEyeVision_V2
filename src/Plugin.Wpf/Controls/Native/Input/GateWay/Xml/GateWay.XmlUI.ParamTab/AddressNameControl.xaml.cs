using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTab;

public partial class AddressNameControl : UserControl, IComponentConnector
{
	public static readonly DependencyProperty DataSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(AddressNameControl), new PropertyMetadata(null, null));

	public static readonly DependencyProperty NameWidthProperty = DependencyProperty.Register("NameWidth", typeof(double), typeof(AddressNameControl), new PropertyMetadata(80.0, null));

	public static readonly DependencyProperty AddressNameProperty = DependencyProperty.Register("AddressName", typeof(string), typeof(AddressNameControl), new PropertyMetadata("", null));

	public static readonly DependencyProperty AddressIDProperty = DependencyProperty.Register("AddressID", typeof(int), typeof(AddressNameControl), new PropertyMetadata(-1, null));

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

	public double NameWidth
	{
		get
		{
			return (double)GetValue(NameWidthProperty);
		}
		set
		{
			SetValue(NameWidthProperty, value);
		}
	}

	public string AddressName
	{
		get
		{
			return (string)GetValue(AddressNameProperty);
		}
		set
		{
			SetValue(AddressNameProperty, value);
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

	public AddressNameControl()
	{
		InitializeComponent();
	}

	private void Grid_MouseEnter(object sender, MouseEventArgs e)
	{
		btnDel.Visibility = Visibility.Visible;
		borde.BorderBrush = new SolidColorBrush(Colors.Black);
	}

	private void Grid_MouseLeave(object sender, MouseEventArgs e)
	{
		btnDel.Visibility = Visibility.Collapsed;
		borde.BorderBrush = new SolidColorBrush(Colors.Transparent);
	}
}
