using System;
using System.ComponentModel;
using System.Globalization;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.WPF.Helper;
using static SunEyeVision.Frontend.Base.Utility.Resource;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public class PatternConvert : TypeConverter
{
	private static string _float;

	private static string _int;

	static PatternConvert()
	{
		Rest();
	}

	public static void Rest()
	{
		_float = ResourceBinding.FindResoure("float");
		_int = ResourceBinding.FindResoure("int");
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		Pattern val = (Pattern)value;
		return ((int)val == 1) ? _float : _int;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		string text = $"{value}";
		Pattern result = (Pattern)0;
		if (text != _float && text != _int)
		{
			Enum.TryParse<Pattern>(text, out result);
		}
		else if (text == _float)
		{
			result = (Pattern)1;
		}
		return result;
	}
}
