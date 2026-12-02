using System;
using System.Globalization;
using System.Windows.Data;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Wpf;

public class TreeDeepthConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = 0;
		if (value is ISevIO sevIO)
		{
			for (IParent parent = sevIO.Parent as IParent; parent != null; parent = parent.Parent as IParent)
			{
				num++;
				if (!(parent is ISevIO))
				{
					break;
				}
			}
		}
		return num;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
