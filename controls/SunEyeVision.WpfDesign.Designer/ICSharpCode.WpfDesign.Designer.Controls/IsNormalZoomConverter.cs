using System;
using System.Globalization;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer.Controls;

internal sealed class IsNormalZoomConverter : IValueConverter
{
	public static readonly IsNormalZoomConverter Instance = new IsNormalZoomConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (parameter is int num && num != 0)
		{
			return true;
		}
		return (double)value == 1.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
