using System;
using System.Globalization;
using System.Windows.Data;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.DataAdapters;

// 原件 Apps.Data.dll（sha256 DBA74D10C1B4168E8A2E524B3C07148CC0E4CFF04E134D1BA874803E809A88AD）
// 的 Apps.Data.Common.GroupIndexConverter，证据见
// docs/07-工具逆向/decompiled/Managed/Apps.Data/GroupIndexConverter.cs。
// 语义：第二个值必须是 ListCollectionView，返回第一个值所在分组的序号；否则 -1（不抛错）。
/// <summary>CollectionView 分组序号：找不到分组返回 -1，供 ItemsControlStyle 的分组头使用。</summary>
public sealed class GroupIndexConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        => values.Length > 1 && values[1] is ListCollectionView view ? view.Groups.IndexOf(values[0]) : -1;

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
