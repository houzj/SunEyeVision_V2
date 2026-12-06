using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.Frontend.Controls;

internal class BottomCornerRadiusConvert : IValueConverter
{
	private readonly CornerRadiusConverter _cornerRadiusConverter = new CornerRadiusConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return default(CornerRadius);
		}
		CornerRadius cornerRadius = (CornerRadius)value;
		return new CornerRadius(0.0, 0.0, cornerRadius.BottomRight, cornerRadius.BottomLeft);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = (string)value;
		return (text != null) ? _cornerRadiusConverter.ConvertFromString(text) : ((object)default(CornerRadius));
	}
}
