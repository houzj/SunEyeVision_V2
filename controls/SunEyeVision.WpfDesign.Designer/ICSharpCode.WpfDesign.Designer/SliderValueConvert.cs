using System;
using System.Globalization;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer;

public class SliderValueConvert : IValueConverter
{
	private double LowTick = 1.0 / 150.0;

	private double HighTick = 0.0007142857142857143;

	public object Convert(object value, Type type, object parameter, CultureInfo cultureInfo)
	{
		if (value == null)
		{
			return 0.5;
		}
		int num = (int)value;
		if (num == 100)
		{
			return 0.5;
		}
		if (num < 100)
		{
			return 0.5 - LowTick * (double)(100 - num);
		}
		return 0.5 + HighTick * (double)(num - 100);
	}

	public object ConvertBack(object value, Type type, object parameter, CultureInfo cultureInfo)
	{
		if (value == null)
		{
			return 100;
		}
		double num = (double)value;
		if (Math.Abs(num - 0.5) < 1E-05)
		{
			return 100;
		}
		if (num > 0.5)
		{
			return 100 + (int)((num - 0.5) / HighTick);
		}
		return 100 - (int)((0.5 - num) / LowTick);
	}
}
