using System;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace CustomTabControl;

public class AnimationHelper
{
	public static ThicknessAnimation CreateAnimation(Thickness thickness = default(Thickness), double milliseconds = 200.0)
	{
		return new ThicknessAnimation(thickness, new Duration(TimeSpan.FromMilliseconds(milliseconds)))
		{
			EasingFunction = new PowerEase
			{
				EasingMode = EasingMode.EaseInOut
			}
		};
	}

	public static DoubleAnimation CreateAnimation(double toValue, double milliseconds = 200.0)
	{
		return new DoubleAnimation(toValue, new Duration(TimeSpan.FromMilliseconds(milliseconds)))
		{
			EasingFunction = new PowerEase
			{
				EasingMode = EasingMode.EaseInOut
			}
		};
	}

	internal static Geometry ComposeGeometry(string[] strings, double[] arr)
	{
		StringBuilder stringBuilder = new StringBuilder(strings[0]);
		for (int i = 0; i < arr.Length; i++)
		{
			string value = strings[i + 1];
			double num = arr[i];
			if (!double.IsNaN(num))
			{
				stringBuilder.Append(num).Append(value);
			}
		}
		return Geometry.Parse(stringBuilder.ToString());
	}

	internal static Geometry InterpolateGeometry(double[] from, double[] to, double progress, string[] strings)
	{
		double[] array = new double[to.Length];
		for (int i = 0; i < to.Length; i++)
		{
			double num = from[i];
			array[i] = num + (to[i] - num) * progress;
		}
		return ComposeGeometry(strings, array);
	}

	internal static double[] InterpolateGeometryValue(double[] from, double[] to, double progress)
	{
		double[] array = new double[to.Length];
		for (int i = 0; i < to.Length; i++)
		{
			double num = from[i];
			array[i] = num + (to[i] - num) * progress;
		}
		return array;
	}
}
