using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.XmlParser.ParamTab;

// 原厂迁移：ImageAcquisitionModuleControl/Apps.XmlParser.ParamTab/InverseBooleanConverter.cs:7
// 语义：仅 Convert 取反；ConvertBack 抛 NotSupportedException（与 SunEyeVision.UIHelper.Converter.InverseBooleanConverter 为两个不同 converter，撞名，勿合并）。
public class InverseBooleanConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (targetType != typeof(bool))
		{
			throw new InvalidOperationException("The target must be a boolean");
		}
		return !(bool)value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
