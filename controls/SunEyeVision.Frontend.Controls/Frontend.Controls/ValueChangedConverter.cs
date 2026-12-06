using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.Frontend.Controls;

public class ValueChangedConverter : IValueConverter
{
	private object _lastValue = null;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return null;
		}
		try
		{
			if (_lastValue?.ToString() != value.ToString())
			{
				string text = ((dynamic)parameter)?.ParentDataSource + "-" + ((dynamic)parameter)?.DataSource.DisplayName;
				((dynamic)parameter)?.DataSource?.UiRecord(text, value.ToString());
				_lastValue = value;
			}
		}
		catch (Exception)
		{
		}
		return value;
	}
}
