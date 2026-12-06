using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer.Converters;

public class CollapsedWhenZero : IValueConverter
{
	public static readonly CollapsedWhenZero Instance = new CollapsedWhenZero();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || (value is int && (int)value == 0))
		{
			return Visibility.Collapsed;
		}
		return Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
