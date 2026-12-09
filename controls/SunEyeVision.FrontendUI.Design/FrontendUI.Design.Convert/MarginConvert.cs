using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using SunEyeVision.Localization;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class MarginConvert : TypeConverter
{
	private static readonly ThicknessConverter MConverter = new ThicknessConverter();

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		Thickness thickness = (Thickness)value;
		return $"{thickness.Left},{thickness.Top},{thickness.Right},{thickness.Bottom}";
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		return MConverter.CanConvertTo(context, destinationType);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		string[] array = $"{value}".Split(',');
		double[] array2 = new double[4];
		if (array.Length != 1 && array.Length != 2 && array.Length != 4)
		{
			throw new FormatException(AppLocalizationService.GetLang("格式错误"));
		}
		bool flag = true;
		for (int i = 0; i < array.Length; i++)
		{
			double result = 0.0;
			if (!double.TryParse(array[i], out result))
			{
				flag = false;
				break;
			}
			array2[i] = result;
		}
		if (!flag)
		{
			throw new FormatException(AppLocalizationService.GetLang("格式错误"));
		}
		if (array.Length == 1)
		{
			return new Thickness(array2[0], array2[0], array2[0], array2[0]);
		}
		if (array.Length == 2)
		{
			return new Thickness(array2[0], array2[1], array2[0], array2[1]);
		}
		return new Thickness(array2[0], array2[1], array2[2], array2[3]);
	}

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		return MConverter.CanConvertFrom(context, sourceType);
	}
}
