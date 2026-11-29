using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.Plugin.Wpf.Native.Common.Localization;

// 原件 Apps.Localization.dll（sha256 C6DEED301D6263586ED551EEC8F050C937CCE5058D3C96412944306E43AF8BF7）
// 的 Apps.Localization.PathResourceBinding，证据见
// docs/07-工具逆向/decompiled/Managed/Apps.Localization/PathResourceBinding.cs。
// 与 ResourceBinding 的区别：ResourceBinding 整串翻一次；这里按 '.' 切段，逐段独立查语言包再拼回。
/// <summary>点分路径逐段本地化的绑定。</summary>
public class PathResourceBinding : Binding
{
	private sealed class PathOfLangConverter : IValueConverter
	{
		internal static readonly PathOfLangConverter Current = new();

		public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
		{
			if (value is null)
			{
				return null;
			}
			return string.Join(".", ((string)value).Split('.').Select(segment => AppLocalizationService.GetLang(segment)));
		}

		public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
			=> throw new NotImplementedException();
	}

	public PathResourceBinding()
	{
		Converter = PathOfLangConverter.Current;
	}

	public PathResourceBinding(string path)
		: this()
	{
		Path = new PropertyPath(path);
	}
}
