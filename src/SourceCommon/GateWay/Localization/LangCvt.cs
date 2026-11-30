using System;
using System.Globalization;
using System.Windows.Data;

using SunEyeVision.SourceCommon.Localization;

namespace SunEyeVision.SourceCommon.GateWay.Localization;

public sealed class LangCvt : IValueConverter
{
	public static LangCvt Cvt = new LangCvt();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return AppLocalizationService.GetLang(value?.ToString());
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
