using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using SunEyeVision.SourceCommon.GateWay.Data;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI;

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
