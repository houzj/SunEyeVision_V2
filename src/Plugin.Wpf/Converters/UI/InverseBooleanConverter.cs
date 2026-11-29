using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.Plugin.Wpf.Converters.UI;

/// <summary>
/// 反向布尔转换器（true ↔ false）。
///
/// 原厂节点模板 <c>diagramitemtemplate.xaml</c> 的 <c>inverseBooleanConverter</c> 来自
/// <c>WindowUtilities.Converter</c> 程序集；该程序集不在本机 VisionMaster 安装目录，也没有反编译源，
/// 故按语义原地实现（XAML 用法是证据：<c>diagramitemtemplate.xaml.pending:10</c> 声明、
/// 后续用于把「可用/不可用」翻转给触发器）。
/// UI 层已有一份 <see cref="SunEyeVision.UI.Converters.UI.InverseBooleanConverter"/>，
/// 但 UI 依赖 Plugin.Wpf，方向不能反，控件层必须自带。
/// </summary>
public sealed class InverseBooleanConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool flag ? !flag : value;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool flag ? !flag : value;
}
