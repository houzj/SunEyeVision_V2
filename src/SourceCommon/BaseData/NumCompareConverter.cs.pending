using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.SourceCommon.BaseData;

public class NumCompareConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (parameter.GetType().IsValueType && value.GetType().IsValueType)
		{
			double num = System.Convert.ToDouble(value);
			double num2 = System.Convert.ToDouble(parameter);
			return (num > num2) ? 1 : ((num < num2) ? (-1) : 0);
		}
		return 0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
