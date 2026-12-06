using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.Frontend.Controls;

[ValueConversion(typeof(string), typeof(int))]
internal class IntToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return value.ToString();
		}
		catch (Exception)
		{
			return "";
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (int.TryParse(value.ToString(), out var result))
		{
			return result;
		}
		return -1;
	}
}
