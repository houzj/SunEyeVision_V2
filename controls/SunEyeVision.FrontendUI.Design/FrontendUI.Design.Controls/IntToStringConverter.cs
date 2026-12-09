using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class IntToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is int)
		{
			return value.ToString();
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new Exception();
	}
}
