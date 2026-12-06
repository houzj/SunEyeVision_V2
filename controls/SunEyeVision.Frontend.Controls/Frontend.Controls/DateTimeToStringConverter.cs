using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.Frontend.Controls;

[ValueConversion(typeof(string), typeof(DateTime))]
internal class DateTimeToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if (value == null || !(value is DateTime))
			{
				return "";
			}
			return ((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss");
		}
		catch (Exception)
		{
			return "";
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (DateTime.TryParse(value.ToString(), out var result))
		{
			return result;
		}
		return DateTime.MinValue;
	}
}
