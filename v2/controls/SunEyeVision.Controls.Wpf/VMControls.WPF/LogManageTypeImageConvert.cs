using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace SunEyeVision.Controls.Wpf;

public class LogManageTypeImageConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ("错误" == (string)value)
		{
			return new BitmapImage(new Uri("/SunEyeVision.XmlUi;component/Resources/ic_log_错误.png", UriKind.Relative));
		}
		if ("警告" == (string)value)
		{
			return new BitmapImage(new Uri("/SunEyeVision.XmlUi;component/Resources/ic_log_告警.png", UriKind.Relative));
		}
		if ("信息" == (string)value)
		{
			return new BitmapImage(new Uri("/SunEyeVision.XmlUi;component/Resources/ic_log_信息.png", UriKind.Relative));
		}
		return new BitmapImage(new Uri("/SunEyeVision.XmlUi;component/Resources/ic_log_信息.png", UriKind.Relative));
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
