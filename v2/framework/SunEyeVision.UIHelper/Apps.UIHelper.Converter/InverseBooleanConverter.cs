using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.UIHelper.Converter;

[ValueConversion(typeof(bool), typeof(bool))]
public class InverseBooleanConverter : IValueConverter
{
	private bool Con(object value, Type targetType)
	{
		if (targetType != typeof(bool) && targetType != typeof(bool?))
		{
			throw new InvalidOperationException("The target must be a boolean");
		}
		return !(bool)(value ?? ((object)false));
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Con(value, targetType);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Con(value, targetType);
	}
}
