using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Wpf.Base;

/// <summary>
/// TreeViewItem只在数据是组合时显示
/// </summary>
internal class SevDataVisibleConverter : IValueConverter
{
	public object Convert(object o, Type type, object parameter, CultureInfo culture)
	{
		if (o is IDecorate decorate)
		{
			o = decorate.DecorateSource;
		}
		return (!(o is ISevModuleSet)) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object o, Type type, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
