using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public partial class ComTypeParamsControl : UserControl, IComponentConnector
{
	public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register("ItemsSource", typeof(object), typeof(ComTypeParamsControl), new PropertyMetadata(null));

	public static readonly DependencyProperty IsShowImageProperty = DependencyProperty.Register("IsShowImage", typeof(bool), typeof(ComTypeParamsControl), new PropertyMetadata(false, IsShowImageChanged));

	public static bool IsAlive;

	public object ItemsSource
	{
		get
		{
			return GetValue(ItemsSourceProperty);
		}
		set
		{
			SetValue(ItemsSourceProperty, value);
		}
	}

	public bool IsShowImage
	{
		get
		{
			return (bool)GetValue(IsShowImageProperty);
		}
		set
		{
			SetValue(IsShowImageProperty, value);
		}
	}

	private static void IsShowImageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as ComTypeParamsControl).OnIsShowImageChanged();
	}

	private void OnIsShowImageChanged()
	{
		if (IsShowImage)
		{
			double value = 400.0;
			myGrid.ColumnDefinitions[0].Width = new GridLength(value, GridUnitType.Pixel);
			myGrid.ColumnDefinitions[1].Width = new GridLength(1.0, GridUnitType.Star);
		}
		else
		{
			myGrid.ColumnDefinitions[0].Width = new GridLength(1.0, GridUnitType.Pixel);
			myGrid.ColumnDefinitions[1].Width = new GridLength(0.0, GridUnitType.Star);
		}
	}

	public ComTypeParamsControl()
	{
		InitializeComponent();
	}
}
