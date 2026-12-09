using System;
using System.ComponentModel;
using System.Globalization;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.WPF.Helper;
using static SunEyeVision.Frontend.Base.Utility.Resource;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public class CommandTypeConvert : TypeConverter
{
	private static string _paramCfg;

	private static string _paramReSet;

	static CommandTypeConvert()
	{
		Rest();
	}

	public static void Rest()
	{
		_paramCfg = ResourceBinding.FindResoure("Lang_ParamSet");
		_paramReSet = ResourceBinding.FindResoure("参数重置");
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		CommandType val = (CommandType)value;
		return ((int)val == 0) ? _paramCfg : _paramReSet;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		string text = $"{value}";
		CommandType result = (CommandType)0;
		if (text != _paramCfg && text != _paramReSet)
		{
			Enum.TryParse<CommandType>(text, out result);
		}
		else if (text == _paramReSet)
		{
			result = (CommandType)1;
		}
		return result;
	}
}
