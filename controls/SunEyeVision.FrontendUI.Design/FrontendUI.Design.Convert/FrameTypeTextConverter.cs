using System;
using System.Globalization;
using System.Windows.Data;
using SunEyeVision.Localization;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Tool;

namespace SunEyeVision.FrontendUI.Design.Convert;

internal class FrameTypeTextConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		FrameType frameType = (FrameType)value;
		if (frameType == FrameType.Custom)
		{
			return AppLocalizationService.GetLang("自定义");
		}
		FrameTypeHelper.ConvertTypeToGridLayoutInfo(frameType, out var nRowCount, out var ColumCount);
		return string.Format("{0}{1}", nRowCount * ColumCount, AppLocalizationService.GetLang("Lang_Screen"));
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
