using System;
using System.Globalization;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer.Converters;

public class IntFromEnumConverter : IValueConverter
{
	public static readonly IntFromEnumConverter Instance = new IntFromEnumConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (int)value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Enum.ToObject(targetType, (int)value);
	}
}
