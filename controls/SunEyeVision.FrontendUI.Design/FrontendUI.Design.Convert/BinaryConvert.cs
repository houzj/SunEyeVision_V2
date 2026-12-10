using System;
using System.ComponentModel;
using System.Globalization;
using SunEyeVision.Localization;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class BinaryConvert : TypeConverter
{
	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		string infoKey = ((value == null) ? "无" : "二进制");
		return $"[{AppLocalizationService.GetLang(infoKey)}]";
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		return value;
	}
}
