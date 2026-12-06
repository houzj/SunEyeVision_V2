using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.PcUi.App.Controls;
using SunEyeVision.Controls.Core.Utilities;

namespace SunEyeVision.PropertyGrid.Controls;

public partial class ColorPickerShow : UserControl, IComponentConnector
{
	public static readonly DependencyProperty BrushProperty = DependencyProperty.Register("Brush", typeof(Brush), typeof(ColorPickerShow), new PropertyMetadata(null, BrushChanged));

	public Brush Brush
	{
		get
		{
			return (Brush)GetValue(BrushProperty);
		}
		set
		{
			SetValue(BrushProperty, value);
		}
	}

	public ColorPickerShow()
	{
		InitializeComponent();
	}

	private static void BrushChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		PopupButton popupButton = colorPickerControlView.FindVisualChild<PopupButton>("popupButton");
		if (popupButton != null)
		{
			popupButton.IsDropDownOpen = !popupButton.IsDropDownOpen;
		}
	}
}
