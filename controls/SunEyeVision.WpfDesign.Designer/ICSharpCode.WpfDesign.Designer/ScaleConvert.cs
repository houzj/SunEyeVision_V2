using System;
using System.Globalization;
using System.Windows.Data;

namespace ICSharpCode.WpfDesign.Designer;

public class ScaleConvert : IValueConverter
{
	private const double Time = 100.0;

	public object Convert(object value, Type type, object parameter, CultureInfo cultureInfo)
	{
		int num = (int)value;
		if (parameter != null)
		{
			if (num < 25)
			{
				num = 25;
			}
			if (num > 800)
			{
				num = 800;
			}
			return num;
		}
		if (num < 25)
		{
			num = 25;
		}
		if (num > 800)
		{
			num = 800;
		}
		return (double)num / 100.0;
	}

	public object ConvertBack(object value, Type type, object parameter, CultureInfo cultureInfo)
	{
		if (parameter != null)
		{
			return value;
		}
		double num = (double)value;
		return (int)(num * 100.0);
	}
}
