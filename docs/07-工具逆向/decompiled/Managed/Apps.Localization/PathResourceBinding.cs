// 原件出处：Apps.Localization.dll（sha256 C6DEED301D6263586ED551EEC8F050C937CCE5058D3C96412944306E43AF8BF7）
// 用 ilspycmd 11.2.0（ICSharpCode.Decompiler 11.2.0）静态反编译，命令：
//   ilspycmd -t Apps.Localization.PathResourceBinding "C:\Program Files\VisionMaster4.4.0\Applications\myLibs\Apps.Localization.dll"
// 用途证据：Command_EnumEntry.xaml 与 paramusercontroldatatemplate.xaml 用它把"点分资源路径"
// 逐段本地化（与 ResourceBinding 只翻译整串不同：这里按 '.' 切段后每段独立查语言包）。

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace Apps.Localization;

public class PathResourceBinding : Binding
{
	private class PathOfLangConverter : IValueConverter
	{
		private const char pot = '.';

		public static readonly PathOfLangConverter Current = new PathOfLangConverter();

		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value == null)
			{
				return value;
			}
			IEnumerable<string> values = from p in ((string)value).Split('.')
				select AppLocalizationService.GetLang(p);
			return string.Join(".", values);
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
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
