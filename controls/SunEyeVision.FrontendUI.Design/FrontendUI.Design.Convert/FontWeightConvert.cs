using System;
using System.Drawing;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class FontWeightConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is Font font))
		{
			return FontWeights.Normal;
		}
		return font.Bold ? FontWeights.Bold : FontWeights.Normal;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
