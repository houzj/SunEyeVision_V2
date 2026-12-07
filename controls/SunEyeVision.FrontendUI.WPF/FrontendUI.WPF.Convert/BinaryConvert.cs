using System;
using System.ComponentModel;
using System.Globalization;
using SunEyeVision.FrontendUI.WPF.Helper;

namespace SunEyeVision.FrontendUI.WPF.Convert;

public class BinaryConvert : TypeConverter
{
	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		string strMsg = ((value == null) ? "无" : "二进制");
		return $"[{ResourceBinding.FindResoure(strMsg)}]";
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		return value;
	}
}
