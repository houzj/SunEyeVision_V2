using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class FontFamilyConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (!(value is Font font)) ? new System.Windows.Media.FontFamily("Microsoft YaHei") : new System.Windows.Media.FontFamily(font.FontFamily.Name);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
