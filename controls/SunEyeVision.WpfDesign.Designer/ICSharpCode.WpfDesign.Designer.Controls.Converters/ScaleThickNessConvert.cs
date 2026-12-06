using System;
using System.Globalization;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer.Controls.Converters;

public class ScaleThickNessConvert : IValueConverter
{
	public double VisualThickness = 1.0;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = VisualThickness;
		if (parameter != null && double.TryParse(parameter as string, out var result))
		{
			num = result;
		}
		double num2 = Math.Ceiling(num / ((double)(int)value / 100.0));
		return (num2 < 1.0) ? 1.0 : num2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
