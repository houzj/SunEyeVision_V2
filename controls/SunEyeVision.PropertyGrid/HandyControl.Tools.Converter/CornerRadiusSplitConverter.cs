using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.PropertyGrid.Tools.Converter;

public class CornerRadiusSplitConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is CornerRadius cornerRadius && true && parameter is string text)
		{
			string[] array = text.Split(',');
			if (array.Length != 4)
			{
				return cornerRadius;
			}
			return new CornerRadius(array[0].Equals("1") ? cornerRadius.TopLeft : 0.0, array[1].Equals("1") ? cornerRadius.TopRight : 0.0, array[2].Equals("1") ? cornerRadius.BottomRight : 0.0, array[3].Equals("1") ? cornerRadius.BottomLeft : 0.0);
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
