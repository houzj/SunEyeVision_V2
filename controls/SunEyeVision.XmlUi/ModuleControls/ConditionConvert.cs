using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.XmlUi.ModuleControls;

public class ConditionConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		// 原厂条件区由 ConditionGroupItem 触发显示；数据分类与数据筛选各有一套原厂 ConditionGroupItem，
		// 数据筛选侧为 DataFilterConditionGroupItem（避免与分类同名冲突而改名），两者都命中。
		if (value is ConditionGroupItem || value is DataFilterConditionGroupItem)
		{
			return Visibility.Visible;
		}
		return Visibility.Collapsed;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
