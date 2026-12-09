using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class ScaleConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || parameter == null)
		{
			return 1.0;
		}
		double num = double.Parse(parameter.ToString());
		return (double)value * num;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
