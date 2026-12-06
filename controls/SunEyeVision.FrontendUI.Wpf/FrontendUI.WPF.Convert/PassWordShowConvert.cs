using System;
using System.Globalization;
using System.Windows.Data;
using SunEyeVision.FrontendUI.Wpf.Helper;

namespace SunEyeVision.FrontendUI.Wpf.Convert;

public class PassWordShowConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string strMsg = ((value == null) ? "无" : "二进制");
		return $"[{ResourceBinding.FindResoure(strMsg)}]";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
