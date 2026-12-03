using System;
using System.Globalization;
using System.Windows.Data;

namespace GateWayFramework;

public class BoolToVisibilityBackConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return "Collapsed";
		}
		if (!(bool)value)
		{
			return "Visible";
		}
		return "Collapsed";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
