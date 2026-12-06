using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Data;
using SunEyeVision.Localization;

namespace SunEyeVision.PropertyGrid.Tools.Converter;

internal class FontShowValueConverter : IValueConverter
{
	public static string GetShowText(object value)
	{
		if (value is Font font)
		{
			return AppLocalizationService.GetLang("Lang_FontSize") + ":" + font.Size + ";" + AppLocalizationService.GetLang("Lang_FontStyle") + ":" + (font.Bold ? AppLocalizationService.GetLang("Lang_Bold") : (font.Italic ? AppLocalizationService.GetLang("Lang_Italic") : AppLocalizationService.GetLang("Lang_Regular")));
		}
		return "";
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return GetShowText(value);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
