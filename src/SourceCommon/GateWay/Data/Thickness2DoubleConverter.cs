using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.SourceCommon.GateWay.Data.Common;

public class Thickness2DoubleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return ((Thickness)value).Top;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Convert(value, targetType, parameter, culture);
	}
}
