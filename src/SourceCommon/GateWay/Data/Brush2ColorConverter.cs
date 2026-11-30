using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SunEyeVision.SourceCommon.GateWay.Data.Common;

public class Brush2ColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is SolidColorBrush)
		{
			return ((SolidColorBrush)value).Color.ToString();
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string)
		{
			BrushConverter brushConverter = new BrushConverter();
			return (Brush)brushConverter.ConvertFromString(value as string);
		}
		return null;
	}
}
