using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SunEyeVision.FrontendUI.Design.Convert;

internal class StringToColorConverter : IValueConverter
{
	private SolidColorBrush transColorStringToColor(string strColor)
	{
		System.Drawing.Color color = ColorTranslator.FromHtml(strColor);
		return new SolidColorBrush(System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B));
	}

	private string transBrushToString(SolidColorBrush color)
	{
		return "#" + color.Color.A.ToString("X2") + color.Color.R.ToString("X2") + color.Color.G.ToString("X2") + color.Color.B.ToString("X2");
	}

	object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string strColor = (string)value;
		return transColorStringToColor(strColor);
	}

	object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		SolidColorBrush color = (SolidColorBrush)value;
		return transBrushToString(color);
	}
}
