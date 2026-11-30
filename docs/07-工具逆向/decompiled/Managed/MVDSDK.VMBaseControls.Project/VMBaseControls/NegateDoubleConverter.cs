using System;
using System.Globalization;
using System.Windows.Data;

namespace VMBaseControls;

public class NegateDoubleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is double))
		{
			return value;
		}
		return 0.0 - (double)value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Convert(value, targetType, parameter, culture);
	}
}
