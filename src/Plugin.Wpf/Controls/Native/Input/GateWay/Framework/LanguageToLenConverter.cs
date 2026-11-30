using System;
using System.Globalization;
using System.Windows.Data;
using SunEyeVision.SourceCommon.GateWay.Localization;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class LanguageToLenConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = 76.0;
		if (!string.IsNullOrEmpty(AppLocalizationService.GetLang("Lang_LanguageType")))
		{
			num = 130.0;
		}
		return num;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
