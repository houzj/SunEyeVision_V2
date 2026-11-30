using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class ComunicateTypeCvt : IValueConverter
{
	public static ComunicateTypeCvt Cvt = new ComunicateTypeCvt();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is CommunicationDevice { ComunicateType: ComunicateType.Device, IsAddAddress: false })
		{
			return Visibility.Visible;
		}
		return Visibility.Collapsed;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
