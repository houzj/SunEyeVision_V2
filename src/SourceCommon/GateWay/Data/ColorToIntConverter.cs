using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SunEyeVision.SourceCommon.GateWay.Data.ShapeDefine;

public class ColorToIntConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = (int)value;
		int num2 = (num >> 24) & 0xFF;
		int num3 = (num >> 16) & 0xFF;
		int num4 = (num >> 8) & 0xFF;
		int num5 = num & 0xFF;
		return new SolidColorBrush(Color.FromArgb((byte)num2, (byte)num3, (byte)num4, (byte)num5));
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		SolidColorBrush solidColorBrush = (SolidColorBrush)value;
		Color color = solidColorBrush.Color;
		int num = color.A << 24;
		num += color.R << 16;
		num += color.G << 8;
		num += color.B;
		return num;
	}
}
