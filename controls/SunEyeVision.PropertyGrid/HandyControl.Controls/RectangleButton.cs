using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SunEyeVision.PropertyGrid.Controls;

internal class RectangleButton : Button
{
	public static readonly DependencyProperty HoverBorderBrushProperty = DependencyProperty.Register("HoverBorderBrush", typeof(Brush), typeof(RectangleButton), new PropertyMetadata(Brushes.Black));

	public static readonly DependencyProperty PressedBrushProperty = DependencyProperty.Register("PressedBrush", typeof(Brush), typeof(RectangleButton), new PropertyMetadata(Brushes.Black));

	public Brush HoverBorderBrush
	{
		get
		{
			return (Brush)GetValue(HoverBorderBrushProperty);
		}
		set
		{
			SetValue(HoverBorderBrushProperty, value);
		}
	}

	public Brush PressedBrush
	{
		get
		{
			return (Brush)GetValue(PressedBrushProperty);
		}
		set
		{
			SetValue(PressedBrushProperty, value);
		}
	}
}
