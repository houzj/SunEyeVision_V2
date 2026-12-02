using System;
using System.Globalization;
using System.Reflection;
using System.Windows.Data;
using SunEyeVision.Utility;

namespace SunEyeVision.PcUi.Utility;

public class ToolTipShowConvert : IValueConverter
{
	public string FontFamily = "Microsoft YaHei";

	public double FontSize = 12.0;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return false;
		}
		if (value is string)
		{
			string text = value.ToString();
			MeasureText measureText = new MeasureText(text, FontSize, FontFamily);
			if (parameter == null)
			{
				return false;
			}
			double num = System.Convert.ToDouble(parameter);
			return measureText.Width >= num;
		}
		PropertyInfo propertyInfo = value.GetType().GetProperty("Text") ?? value.GetType().GetProperty("Content") ?? value.GetType().GetProperty("Header");
		if (propertyInfo == null)
		{
			return false;
		}
		string text2 = propertyInfo.GetValue(value, null) as string;
		if (string.IsNullOrEmpty(text2))
		{
			return false;
		}
		PropertyInfo property = value.GetType().GetProperty("FontSize");
		if (property == null)
		{
			return false;
		}
		double fontSize = (double)property.GetValue(value, null);
		PropertyInfo property2 = value.GetType().GetProperty("FontFamily");
		if (property2 == null)
		{
			return false;
		}
		string fontFamily = property2.GetValue(value, null).ToString();
		MeasureText measureText2 = new MeasureText(text2, fontSize, fontFamily);
		if (parameter == null)
		{
			return false;
		}
		double num2 = System.Convert.ToDouble(parameter);
		return measureText2.Width >= num2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
