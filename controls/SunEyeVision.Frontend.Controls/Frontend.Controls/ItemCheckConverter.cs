using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using SunEyeVision.Frontend.Data;

namespace SunEyeVision.Frontend.Controls;

public class ItemCheckConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is ItemState itemState)
		{
			return itemState switch
			{
				ItemState.GetParamErro => (object)Brushes.Yellow, 
				ItemState.SetParamErro => Brushes.Red, 
				_ => Brushes.Transparent, 
			};
		}
		return Brushes.Transparent;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
