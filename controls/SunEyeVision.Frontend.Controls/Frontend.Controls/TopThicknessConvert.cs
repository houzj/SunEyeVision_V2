using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.Frontend.Controls;

internal class TopThicknessConvert : IValueConverter
{
	private readonly ThicknessConverter _thicknessConverter = new ThicknessConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return default(Thickness);
		}
		return new Thickness(0.0, ((Thickness)value).Top, 0.0, 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = (string)value;
		return (text != null) ? _thicknessConverter.ConvertFromString(text) : ((object)default(Thickness));
	}
}
