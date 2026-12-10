using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class BrushToSolidColorBrushConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is SolidColorBrush result)
		{
			return result;
		}
		if (value is Brush)
		{
			return new SolidColorBrush((value as SolidColorBrush).Color);
		}
		return DependencyProperty.UnsetValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is SolidColorBrush result)
		{
			return result;
		}
		if (value is Brush result2)
		{
			return result2;
		}
		return DependencyProperty.UnsetValue;
	}
}
