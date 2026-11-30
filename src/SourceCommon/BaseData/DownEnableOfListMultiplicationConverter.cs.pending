using System;
using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.SourceCommon.BaseData;

public class DownEnableOfListMultiplicationConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values[0] == DependencyProperty.UnsetValue)
		{
			return false;
		}
		if (values[1] == DependencyProperty.UnsetValue || values[1] == null)
		{
			return false;
		}
		IList list = values[0] as IList;
		object value = values[1];
		if (list == null)
		{
			return false;
		}
		if (list.IndexOf(value) < list.Count - 1)
		{
			return true;
		}
		return false;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
