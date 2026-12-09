using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class BooleanConver : IValueConverter
{
	public object Convert(object value, Type type, object parameter, CultureInfo cultureInfo)
	{
		bool? flag = value as bool?;
		return flag.HasValue && flag.Value;
	}

	public object ConvertBack(object value, Type type, object parameter, CultureInfo cultureInfo)
	{
		throw new NotImplementedException();
	}
}
