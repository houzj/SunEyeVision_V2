using System;
using System.Globalization;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer.Controls.Converters;

/// <summary>
/// Offset the Handle Length with MarginHandle.HandleLengthOffset
/// </summary>
public class HandleLengthWithOffset : IValueConverter
{
	public static HandleLengthWithOffset Instance = new HandleLengthWithOffset();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is double)
		{
			return Math.Max((double)value - MarginHandle.HandleLengthOffset, 0.0);
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
