using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer.Converters;

public class CollapsedWhenNotNull : IValueConverter
{
	public static readonly CollapsedWhenNotNull Instance = new CollapsedWhenNotNull();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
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
