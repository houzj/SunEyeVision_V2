// 原厂反编译件逐字迁移（仅命名空间改名 Apps.Localization → SunEyeVision.Localization）：
// legacy/docs/07-工具逆向/decompiled/ModuleControls/SendDatasModuleControl/SendDatasModuleControl/StringToMultiLenConverter.cs
// 对应 XAML 声明原厂 hash: 2693547492abbe58eedec7aa275b3b4d7c4ae68b67b21d176e7dd8254cc32f8c:9
using System;
using System.Globalization;
using System.Windows.Data;
using SunEyeVision.Localization;

namespace SendDatasModuleControl;

public class StringToMultiLenConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return "";
		}
		string result = "";
		if (value is string infoKey)
		{
			result = AppLocalizationService.GetLang(infoKey);
			result = result.Replace("\\r\\n", "\r\n");
		}
		return result;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
