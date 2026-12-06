using System;
using System.ComponentModel;
using System.Globalization;

namespace SunEyeVision.FrontendUI.Wpf.Convert;

public class CrossWidthConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		return sourceType == typeof(string);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (destinationType == typeof(string))
		{
			return ((double)value).ToString("N0", culture);
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string)
		{
			string s = (string)value;
			double num = double.Parse(s, culture);
			if (num > 999.0)
			{
				num = 999.0;
			}
			if (num < 0.6)
			{
				num = 0.6;
			}
			return num;
		}
		return base.ConvertFrom(context, culture, value);
	}
}
