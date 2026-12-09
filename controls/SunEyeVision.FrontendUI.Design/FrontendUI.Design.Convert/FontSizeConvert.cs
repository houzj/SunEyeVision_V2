using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class FontSizeConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (!(value is Font font)) ? 10.0 : ((double)font.Size);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
