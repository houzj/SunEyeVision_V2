using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign.Designer.Converters;

public class BlackWhenTrue : IValueConverter
{
	public static readonly BlackWhenTrue Instance = new BlackWhenTrue();

	private Brush black = new SolidColorBrush(Colors.Black);

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return ((bool)value) ? black : null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
