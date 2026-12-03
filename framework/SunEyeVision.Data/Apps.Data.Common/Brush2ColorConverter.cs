using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SunEyeVision.Data.Common;

public class Brush2ColorConverter : IValueConverter
{
	private const string DefaultStrColorValue = "#FFFFFFFF";

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is SolidColorBrush solidColorBrush)
		{
			return solidColorBrush.ToString();
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string text)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return "#FFFFFFFF";
			}
			if (text[0] != '#')
			{
				text = "#" + text;
			}
			BrushConverter brushConverter = new BrushConverter();
			if (!brushConverter.IsValid(text))
			{
				return "#FFFFFFFF";
			}
			return (Brush)brushConverter.ConvertFromString(text);
		}
		return null;
	}
}
