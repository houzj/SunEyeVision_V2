using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTab;

public partial class AddressButtonControl : UserControl, IComponentConnector
{
	public static readonly DependencyProperty IsEnableProperty = DependencyProperty.Register("IsEnable", typeof(bool), typeof(AddressRowControl), new PropertyMetadata(true, null));

	private bool isUsed;

	private int addressID = -1;

	private int index;

	public bool IsEnable
	{
		get
		{
			return (bool)GetValue(IsEnableProperty);
		}
		set
		{
			SetValue(IsEnableProperty, value);
			if (!value)
			{
				myGrid.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE1E1E2"));
			}
			else
			{
				myGrid.Background = Brushes.Transparent;
			}
		}
	}

	public AddressRowControl Owner { get; set; }

	public bool IsUsed
	{
		get
		{
			return isUsed;
		}
		set
		{
			if (isUsed != value)
			{
				isUsed = value;
			}
		}
	}

	public int AddressID
	{
		get
		{
			return addressID;
		}
		set
		{
			if (value != addressID)
			{
				addressID = value;
			}
		}
	}

	public int Index
	{
		get
		{
			return index;
		}
		set
		{
			index = value;
		}
	}

	public AddressButtonControl()
	{
		InitializeComponent();
		myGrid.SetBinding(UIElement.IsEnabledProperty, new Binding("IsEnable")
		{
			Source = this
		});
	}

	private void Grid_MouseEnter(object sender, MouseEventArgs e)
	{
		if (!IsUsed && IsEnable)
		{
			addressText.Text = "+";
		}
	}

	private void Grid_MouseLeave(object sender, MouseEventArgs e)
	{
		if (!IsUsed)
		{
			addressText.Text = "";
		}
	}
}
