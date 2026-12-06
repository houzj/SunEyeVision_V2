using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer.Converters;

public class ControlToRealHeightConverter : IMultiValueConverter
{
	public static readonly ControlToRealHeightConverter Instance = new ControlToRealHeightConverter();

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		return PlacementOperation.GetRealElementSize((UIElement)values[0]).Height;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
