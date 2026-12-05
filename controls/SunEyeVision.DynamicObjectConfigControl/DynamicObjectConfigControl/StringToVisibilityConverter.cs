// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/StringToVisibilityConverter.cs:1-24
//   仅当值为 DynamicOutputParam 时可见（输出页才显示「累积输出」列）。
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.DynamicObjectConfigControl;

public class StringToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = (string)value;
		if (!string.IsNullOrEmpty(text) && text.Equals("DynamicOutputParam"))
		{
			return Visibility.Visible;
		}
		return Visibility.Collapsed;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
