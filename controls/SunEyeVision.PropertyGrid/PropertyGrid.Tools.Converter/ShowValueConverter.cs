using System;
using System.Collections;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.PropertyGrid.Tools.Converter;

public class ShowValueConverter : IValueConverter
{
	public static string GetShowText(object value)
	{
		string text = "";
		if (value is string)
		{
			return value as string;
		}
		if (value is IEnumerable enumerable)
		{
			foreach (object item in enumerable)
			{
				text = text + item.ToString() + ";";
			}
			return text.TrimEnd(';');
		}
		return (value != null && value.ToString()?.Length > 100) ? null : value?.ToString();
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return GetShowText(value);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
