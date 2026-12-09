using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class MulitBoolOrConvert : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values == null)
		{
			return false;
		}
		if (values.Length == 2)
		{
			bool flag = false;
			if (values[0] == null || !(values[0] is bool) || values[1] == null || !(values[1] is bool))
			{
				return flag;
			}
			if ((bool)values[0] || (bool)values[1])
			{
				flag = true;
			}
			return flag;
		}
		return false;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
