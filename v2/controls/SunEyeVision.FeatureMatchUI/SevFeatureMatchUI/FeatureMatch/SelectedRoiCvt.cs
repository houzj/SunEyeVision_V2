using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.ModuleControl.Controls.FeatureMatch;

public class SelectedRoiCvt : IValueConverter
{
	public static SelectedRoiCvt Cvt = new SelectedRoiCvt();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is IList<IROI> source)
		{
			return source.FirstOrDefault();
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
