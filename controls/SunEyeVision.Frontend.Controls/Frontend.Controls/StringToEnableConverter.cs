using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.Frontend.Controls;

public class StringToEnableConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = (string)value;
		if (text.ToLower().Contains("w"))
		{
			return true;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
