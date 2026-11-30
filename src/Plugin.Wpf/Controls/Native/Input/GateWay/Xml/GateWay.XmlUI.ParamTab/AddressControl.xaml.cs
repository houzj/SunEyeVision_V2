using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.SourceCommon.GateWay.Data.Common;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.Interface;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTab;

public partial class AddressControl : UserControl, IComponentConnector
{
	public bool isBtnVisible = true;

	public static readonly DependencyProperty DataSourceProperty = DependencyProperty.Register("DataSource", typeof(AddressInfo), typeof(AddressControl), new PropertyMetadata(null, null));

	public static readonly DependencyProperty AddressModeProperty = DependencyProperty.Register("AddressMode", typeof(int), typeof(AddressControl), new PropertyMetadata(1, OnAddressModeChanged));

	public static readonly DependencyProperty AddressColorProperty = DependencyProperty.Register("AddressColor", typeof(Brush), typeof(AddressControl), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF48B500")), null));

	public static readonly DependencyProperty AddressNameProperty = DependencyProperty.Register("AddressName", typeof(string), typeof(AddressControl), new PropertyMetadata("", null));

	public static readonly DependencyProperty AddressToolTipsProperty = DependencyProperty.Register("AddressToolTips", typeof(string), typeof(AddressControl), new PropertyMetadata("", null));

	public static readonly DependencyProperty AddressValueProperty = DependencyProperty.Register("AddressValue", typeof(object), typeof(AddressControl), new PropertyMetadata(null, null));

	public static readonly DependencyProperty DeleteBtnVisibleProperty = DependencyProperty.Register("DeleteBtnVisible", typeof(object), typeof(AddressControl), new PropertyMetadata(false));

	public static readonly DependencyProperty ColumnWidthProperty = DependencyProperty.Register("ColumnWidth", typeof(double), typeof(AddressControl), new PropertyMetadata(58.0, null));

	public AddressInfo DataSource
	{
		get
		{
			return (AddressInfo)GetValue(DataSourceProperty);
		}
		set
		{
			SetValue(DataSourceProperty, value);
		}
	}

	public int AddressMode
	{
		get
		{
			return (int)GetValue(AddressModeProperty);
		}
		set
		{
			SetValue(AddressModeProperty, value);
		}
	}

	public Brush AddressColor
	{
		get
		{
			return (Brush)GetValue(AddressColorProperty);
		}
		set
		{
			SetValue(AddressColorProperty, value);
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

	public string AddressToolTips
	{
		get
		{
			return (string)GetValue(AddressToolTipsProperty);
		}
		set
		{
			SetValue(AddressToolTipsProperty, value);
		}
	}

	public object AddressValue
	{
		get
		{
			return GetValue(AddressValueProperty);
		}
		set
		{
			SetValue(AddressValueProperty, value);
		}
	}

	public bool DeleteBtnVisible
	{
		get
		{
			return (bool)GetValue(DeleteBtnVisibleProperty);
		}
		set
		{
			SetValue(DeleteBtnVisibleProperty, value);
		}
	}

	public double ColumnWidth
	{
		get
		{
			return (double)GetValue(ColumnWidthProperty);
		}
		set
		{
			SetValue(ColumnWidthProperty, value);
		}
	}

	public event ObjectEventHandler OnMouseClick;

	public event ObjectEventHandler OnDeleteClick;

	public AddressControl(double width)
	{
		InitializeComponent();
		ColumnWidth = width;
	}

	private static void OnAddressModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != null)
		{
			AddressControl addressControl = (AddressControl)d;
			if ((int)e.NewValue >= 0 && (int)e.NewValue < 4)
			{
				addressControl.AddressColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(AddressDataSetBase.gridColorArray[(int)e.NewValue]));
			}
		}
	}

	private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		MessageBox.Show("编辑地址");
		if (OnMouseClick != null)
		{
			OnMouseClick(new ObjectEventArgs
			{
				Param = DataSource
			});
		}
	}

	private void BtnDel_Click(object sender, RoutedEventArgs e)
	{
		MessageBox.Show("删除地址");
		if (OnDeleteClick != null)
		{
			OnDeleteClick(new ObjectEventArgs
			{
				Param = DataSource
			});
		}
	}

	private void Grid_MouseEnter(object sender, MouseEventArgs e)
	{
		if (isBtnVisible)
		{
			DeleteBtnVisible = true;
		}
		borde.BorderBrush = new SolidColorBrush(Colors.Black);
	}

	private void Grid_MouseLeave(object sender, MouseEventArgs e)
	{
		DeleteBtnVisible = false;
		borde.BorderBrush = new SolidColorBrush(Colors.Transparent);
	}
}
