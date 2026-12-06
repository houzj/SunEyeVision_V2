using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.CalibGuide;

public class TypeToBoolConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		CalibrationType calibrationType = (CalibrationType)value;
		return calibrationType == (CalibrationType)int.Parse(parameter.ToString());
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(bool)value)
		{
			return null;
		}
		return (CalibrationType)int.Parse(parameter.ToString());
	}
}
