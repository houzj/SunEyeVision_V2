using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.PropertyGrid.Tools.Converter;

public class BorderCircularConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values.Length == 2 && values[0] is double num && values[1] is double num2)
		{
			if (num < double.Epsilon || num2 < double.Epsilon)
			{
				return default(CornerRadius);
			}
			double num3 = Math.Min(num, num2);
			return new CornerRadius(num3 / 2.0);
		}
		return DependencyProperty.UnsetValue;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
