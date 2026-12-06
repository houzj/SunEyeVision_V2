using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace SunEyeVision.CalibGuide;

public class ImageSourceConfigOKConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		return values.Cast<bool>().All((bool a) => a);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
