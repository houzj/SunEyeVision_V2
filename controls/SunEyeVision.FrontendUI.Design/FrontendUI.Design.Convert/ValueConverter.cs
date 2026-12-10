using System;
using System.Globalization;
using System.Windows.Data;
using SunEyeVision.Log;

namespace SunEyeVision.FrontendUI.Design.Convert;

internal class ValueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return value;
		}
		if (parameter != null)
		{
			string message = parameter.ToString() + "值被修改为" + value.ToString();
			LogHelper.frontedLog.Info(message);
		}
		if (value.ToString() == "False")
		{
			return false;
		}
		if (value.ToString() == "True")
		{
			return true;
		}
		return value;
	}
}
