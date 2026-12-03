using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.XmlUi;

public class UserTempConverter : IValueConverter
{
	public static ResourceDictionary _ResourceDictionary;

	public static List<Assembly> ExternAssembly = new List<Assembly>();

	public ResourceDictionary ResourceDictionary
	{
		get
		{
			if (_ResourceDictionary == null)
			{
				Uri resourceLocator = new Uri("/SunEyeVision.XmlUi;component/Styles/ParamUserControlDataTemplate.xaml", UriKind.Relative);
				_ResourceDictionary = (ResourceDictionary)Application.LoadComponent(resourceLocator);
			}
			return _ResourceDictionary;
		}
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (ResourceDictionary == null)
		{
			return null;
		}
		string key = value as string;
		bool hit = key != null && ResourceDictionary.Contains(key);
		// 参数页按 DisplayType 字符串在模板字典里查 DataTemplate；缺键时会静默回落到 Default，
		// 表现为「页签空白且无任何日志」。这里记录一次查找结果，便于定位缺模板/未合并。
		SunEyeVision.Log.LogHelper.Info($"参数页模板查找:key={key},命中={hit},外部程序集={string.Join(",", ExternAssembly.ConvertAll(a => a.GetName().Name))}");
		return hit ? (ResourceDictionary[key] as DataTemplate) : (ResourceDictionary["Default"] as DataTemplate);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
