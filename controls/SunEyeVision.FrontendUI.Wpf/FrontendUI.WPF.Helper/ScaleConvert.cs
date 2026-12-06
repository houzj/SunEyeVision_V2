using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.FrontendUI.Wpf.Helper;

public class ScaleConvert : IValueConverter
{
	public object Convert(object value, Type type, object parameter, CultureInfo cultureInfo)
	{
		if (value == null || parameter == null)
		{
			return 1.0;
		}
		double num = double.Parse(parameter.ToString());
		return (double)value * num;
	}

	public object ConvertBack(object value, Type type, object parameter, CultureInfo cultureInfo)
	{
		throw new NotImplementedException();
	}
}
