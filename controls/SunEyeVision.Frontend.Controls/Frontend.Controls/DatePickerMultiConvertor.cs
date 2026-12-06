using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.Frontend.Controls;

[ValueConversion(typeof(bool), typeof(bool))]
public class DatePickerMultiConvertor : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if ((bool)values[0] || (bool)values[1])
		{
			return (bool)values[0] || (bool)values[1];
		}
		return false;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return null;
	}
}
