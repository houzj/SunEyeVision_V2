using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SunEyeVision.CalibGuide;

public class ForegroundConverter : IValueConverter
{
	object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		CalibrationType calibrationType = (CalibrationType)value;
		return (calibrationType == (CalibrationType)int.Parse(parameter.ToString())) ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#666666")) : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A6A6A6"));
	}

	object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
