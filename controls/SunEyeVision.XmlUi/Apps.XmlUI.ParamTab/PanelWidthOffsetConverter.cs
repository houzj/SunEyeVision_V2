using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.XmlUi.ParamTab;

/// <summary>
/// 处理列表列宽换算：列表实际宽度减 3 作为表头与行内容的宽度，
/// 避免竖向滚动条出现时表头与内容错位。
///
/// 原厂：<c>Apps.XmlParser.ParamTab.WidthConver</c>
/// （artifacts/decomp/combine/ctrl/Apps.XmlParser.ParamTab/WidthConver.cs:7-20，<c>value - 3.0</c>）。
/// 原厂 ConvertBack 未实现，这里同样只支持单向绑定。
/// </summary>
public class PanelWidthOffsetConverter : IValueConverter
{
	private const double SCROLLBAR_RESERVE = 3.0;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (double)value - SCROLLBAR_RESERVE;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException("处理列表列宽换算只用于单向绑定，不支持回写。");
	}
}
