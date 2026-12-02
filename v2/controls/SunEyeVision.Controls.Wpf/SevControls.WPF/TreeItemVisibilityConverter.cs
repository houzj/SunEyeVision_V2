using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using SunEyeVision.XmlParser.Variable;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Wpf;

public class TreeItemVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		Visibility visibility = Visibility.Visible;
		if (parameter == null)
		{
			if (value is SevIO sevIO && (!sevIO.VisibleInResultTree || !sevIO.Visible))
			{
				visibility = Visibility.Collapsed;
			}
		}
		else
		{
			visibility = Visibility.Hidden;
			string[] source = VariableManager.GetSupportIO().ToArray();
			if (value is ISevIO sevIO2 && source.Contains(sevIO2.TypeName) && !(sevIO2.Owner is ISevProcedure))
			{
				visibility = Visibility.Visible;
			}
		}
		return visibility;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
