using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.Frontend.Controls;

internal class TopThicknessConvert2 : IValueConverter
{
	private readonly ThicknessConverter _thicknessConverter = new ThicknessConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return default(Thickness);
		}
		Thickness thickness = (Thickness)value;
		return new Thickness(thickness.Left, 0.0, thickness.Right, thickness.Bottom);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = (string)value;
		return (text != null) ? _thicknessConverter.ConvertFromString(text) : ((object)default(Thickness));
	}
}
