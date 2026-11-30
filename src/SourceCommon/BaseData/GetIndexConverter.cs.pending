using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.SourceCommon.BaseData;

public class GetIndexConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return 0;
		}
		return System.Convert.ToInt32(value) + 1;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
