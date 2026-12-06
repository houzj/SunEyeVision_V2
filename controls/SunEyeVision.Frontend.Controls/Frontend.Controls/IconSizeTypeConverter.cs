using System;
using System.ComponentModel;
using System.Globalization;

namespace SunEyeVision.Frontend.Controls;

public class IconSizeTypeConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if (sourceType == typeof(string))
		{
			return true;
		}
		return base.CanConvertFrom(context, sourceType);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string text)
		{
			IconSize iconSize = new IconSize(20.0);
			string text2 = text.Trim();
			if (!string.IsNullOrEmpty(text2))
			{
				string[] array = text2.Split(new char[2] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length > 1)
				{
					iconSize.IconWidth = Convert.ToDouble(array[0]);
					iconSize.IconHeight = Convert.ToDouble(array[1]);
				}
				else
				{
					try
					{
						iconSize = new IconSize((text2.ToLower() == "auto") ? double.NaN : Convert.ToDouble(text2));
					}
					catch
					{
					}
				}
				return iconSize;
			}
			return base.ConvertFrom(context, culture, value);
		}
		return base.ConvertFrom(context, culture, value);
	}
}
