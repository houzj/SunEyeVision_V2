using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class BoolToHeigthcoverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return 370;
		}
		if (value is CommunicationDevice { ComunicateType: ComunicateType.Device } communicationDevice)
		{
			return communicationDevice.IsAddAddress ? 630 : 370;
		}
		return 620;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
