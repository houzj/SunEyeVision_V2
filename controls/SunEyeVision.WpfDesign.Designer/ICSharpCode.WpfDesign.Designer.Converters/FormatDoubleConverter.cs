using System;
using System.Globalization;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer.Converters;

public class FormatDoubleConverter : IValueConverter
{
	public static readonly FormatDoubleConverter Instance = new FormatDoubleConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Math.Round((double)value);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
