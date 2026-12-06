using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer.Converters;

public class EnumVisibility : IValueConverter
{
	public static readonly EnumVisibility Instance = new EnumVisibility();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(parameter is string value2))
		{
			return DependencyProperty.UnsetValue;
		}
		if (!Enum.IsDefined(value.GetType(), value))
		{
			return DependencyProperty.UnsetValue;
		}
		object obj = Enum.Parse(value.GetType(), value2);
		return (!obj.Equals(value)) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(parameter is string value2))
		{
			return DependencyProperty.UnsetValue;
		}
		return Enum.Parse(targetType, value2);
	}
}
