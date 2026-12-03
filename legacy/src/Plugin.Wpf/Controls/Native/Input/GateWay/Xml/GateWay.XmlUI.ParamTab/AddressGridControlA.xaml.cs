using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTab;

public partial class AddressGridControlA : UserControl, IComponentConnector
{
	public static readonly DependencyProperty AddressIDProperty = DependencyProperty.Register("AddressID", typeof(int), typeof(AddressGridControlA), new PropertyMetadata(-1, null));

	public static readonly DependencyProperty AddressWidthProperty = DependencyProperty.Register("AddressWidth", typeof(double), typeof(AddressGridControlA), new PropertyMetadata(100.0, null));

	public static readonly DependencyProperty MyBordBrushProperty = DependencyProperty.Register("MyBordBrush", typeof(bool), typeof(AddressGridControlA), new PropertyMetadata(false, null));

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

	public double AddressWidth
	{
		get
		{
			return (double)GetValue(AddressWidthProperty);
		}
		set
		{
			SetValue(AddressWidthProperty, value);
		}
	}

	public bool MyBordBrush
	{
		get
		{
			return (bool)GetValue(MyBordBrushProperty);
		}
		set
		{
			SetValue(MyBordBrushProperty, value);
		}
	}

	public AddressGridControlA()
	{
		InitializeComponent();
	}

	private void Grid_MouseEnter(object sender, MouseEventArgs e)
	{
		MyBordBrush = true;
	}

	private void Grid_MouseLeave(object sender, MouseEventArgs e)
	{
		MyBordBrush = false;
	}
}
