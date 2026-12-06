using System;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public static class ColorHelper
{
	public static Color ColorFromString(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return Colors.White;
		}
		if (s[0] != '#')
		{
			s = "#" + s;
		}
		try
		{
			return (Color)ColorConverter.ConvertFromString(s);
		}
		catch
		{
			return Colors.White;
		}
	}

	public static string StringFromColor(Color c)
	{
		return c.ToString().Substring(1);
	}

	public static Color ColorFromHsv(double h, double s, double v)
	{
		RgbFromHsv(h, s, v, out var r, out var g, out var b);
		return Color.FromRgb((byte)(r * 255.0), (byte)(g * 255.0), (byte)(b * 255.0));
	}

	public static void HsvFromColor(Color c, out double h, out double s, out double v)
	{
		HsvFromRgb((double)(int)c.R / 255.0, (double)(int)c.G / 255.0, (double)(int)c.B / 255.0, out h, out s, out v);
	}

	public static void HsvFromRgb(double r, double g, double b, out double h, out double s, out double v)
	{
		double num = Math.Max(r, Math.Max(g, b));
		double num2 = Math.Min(r, Math.Min(g, b));
		if (num == num2)
		{
			h = 0.0;
		}
		else if (num == r)
		{
			h = 60.0 * (g - b) / (num - num2) % 360.0;
		}
		else if (num == g)
		{
			h = 60.0 * (b - r) / (num - num2) + 120.0;
		}
		else
		{
			h = 60.0 * (r - g) / (num - num2) + 240.0;
		}
		if (h < 0.0)
		{
			h += 360.0;
		}
		if (num == 0.0)
		{
			s = 0.0;
		}
		else
		{
			s = 1.0 - num2 / num;
		}
		v = num;
	}

	public static void RgbFromHsv(double h, double s, double v, out double r, out double g, out double b)
	{
		h %= 360.0;
		if (h < 0.0)
		{
			h += 360.0;
		}
		int num = (int)(h / 60.0) % 6;
		double num2 = h / 60.0 - (double)(int)(h / 60.0);
		double num3 = v * (1.0 - s);
		double num4 = v * (1.0 - num2 * s);
		double num5 = v * (1.0 - (1.0 - num2) * s);
		switch (num)
		{
		case 0:
			r = v;
			g = num5;
			b = num3;
			break;
		case 1:
			r = num4;
			g = v;
			b = num3;
			break;
		case 2:
			r = num3;
			g = v;
			b = num5;
			break;
		case 3:
			r = num3;
			g = num4;
			b = v;
			break;
		case 4:
			r = num5;
			g = num3;
			b = v;
			break;
		default:
			r = v;
			g = num3;
			b = num4;
			break;
		}
	}
}
