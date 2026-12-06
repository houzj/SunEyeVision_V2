using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.Frontend.Controls;

public class DoubleToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			double value2 = System.Convert.ToDouble(value);
			return TimeSpan.FromSeconds(value2).ToString();
		}
		catch (Exception)
		{
			return "0";
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (TimeSpan.TryParse(value as string, out var result))
		{
			return result.TotalSeconds;
		}
		return 0;
	}
}
