using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Media;

namespace SunEyeVision.FrontendUI.Wpf.Convert;

public class CrossBrushConverter : TypeConverter
{
	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		return base.CanConvertTo(context, destinationType);
	}

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		return base.CanConvertFrom(context, sourceType);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		return new SolidColorBrush((Color)ColorConverter.ConvertFromString(value.ToString()));
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		return ((Brush)value).ToString();
	}
}
