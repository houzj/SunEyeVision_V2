using System;
using System.Drawing;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class FontStyleConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is Font font))
		{
			return FontStyles.Normal;
		}
		return font.Italic ? FontStyles.Italic : FontStyles.Normal;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
