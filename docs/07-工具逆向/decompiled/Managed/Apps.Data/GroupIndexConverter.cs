// 原件出处：Apps.Data.dll（sha256 DBA74D10C1B4168E8A2E524B3C07148CC0E4CFF04E134D1BA874803E809A88AD）
// 用 ilspycmd 11.2.0（ICSharpCode.Decompiler 11.2.0）静态反编译，命令：
//   ilspycmd -t Apps.Data.Common.GroupIndexConverter "C:\Program Files\VisionMaster4.4.0\Applications\myLibs\Apps.Data.dll"
// 用途证据：SharedStyles/ItemsControlStyle/ItemsControlStyle.xaml:32 用 MultiBinding 调它，
// 取"分组在 CollectionView 的 Groups 中的序号"；找不到分组时返回 -1（不抛错）。

using System;
using System.Globalization;
using System.Windows.Data;

namespace Apps.Data.Common;

public class GroupIndexConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values.Length > 1 && values[1] is ListCollectionView listCollectionView)
		{
			return listCollectionView.Groups.IndexOf(values[0]);
		}
		return -1;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
