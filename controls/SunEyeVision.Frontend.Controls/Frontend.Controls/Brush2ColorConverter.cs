using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SunEyeVision.Frontend.Controls;

public class Brush2ColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is SolidColorBrush { Color: var color })
		{
			return color.R.ToString().PadLeft(3, ' ') + "," + color.G.ToString().PadLeft(3, ' ') + "," + color.B.ToString().PadLeft(3, ' ');
		}
		return Colors.Black;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string strValue)
		{
			byte R = 0;
			byte G = 0;
			byte B = 0;
			if (parseStr(strValue, ref R, ref G, ref B))
			{
				return new SolidColorBrush(new Color
				{
					A = byte.MaxValue,
					R = R,
					G = G,
					B = B
				});
			}
		}
		return Convert(value, targetType, parameter, culture);
	}

	private bool parseStr(string strValue, ref byte R, ref byte G, ref byte B)
	{
		strValue = strValue.Replace('，', ',');
		string[] array = strValue.Split(',');
		if (array.Length == 3)
		{
			int num = 0;
			string[] array2 = array;
			foreach (string text in array2)
			{
				string value = text.TrimStart(' ').TrimEnd(' ');
				try
				{
					switch (num)
					{
					case 0:
						R = System.Convert.ToByte(value);
						break;
					case 1:
						G = System.Convert.ToByte(value);
						break;
					case 2:
						B = System.Convert.ToByte(value);
						break;
					}
				}
				catch
				{
					return false;
				}
				num++;
			}
			return true;
		}
		return false;
	}
}
