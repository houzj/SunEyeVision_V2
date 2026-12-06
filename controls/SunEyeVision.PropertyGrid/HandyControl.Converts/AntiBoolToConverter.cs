using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.PropertyGrid.Converts;

public class AntiBoolToConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return false;
		}
		bool flag = (bool)value;
		return !flag;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return false;
		}
		bool flag = (bool)value;
		return !flag;
	}
}
