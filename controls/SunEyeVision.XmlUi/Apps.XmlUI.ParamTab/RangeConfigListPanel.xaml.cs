using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace SunEyeVision.XmlUi.ParamTab;

/// <summary>
/// 像素统计阈值范围配置面板（原厂 <c>IMVSPixelCountModuVAControl.UI.RangeConfigListPanel</c> 迁移）。
/// DataContext 为 <see cref="SunEyeVision.XmlParser.ParamTab.PixelModuRangeConfigList"/>。
/// </summary>
public partial class RangeConfigListPanel : Control, IComponentConnector
{
	public static readonly DependencyProperty ItemTemplateProperty = DependencyProperty.Register("ItemTemplate", typeof(DataTemplate), typeof(RangeConfigListPanel), new PropertyMetadata(null));

	public DataTemplate ItemTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ItemTemplateProperty);
		}
		set
		{
			SetValue(ItemTemplateProperty, value);
		}
	}

	public RangeConfigListPanel()
	{
		InitializeComponent();
	}

	private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
	{
		(sender as FrameworkElement).Focus();
	}
}

/// <summary>bool → Visibility（true 显示），面板内删除按钮显隐用。</summary>
public sealed class BoolToVisibilityConverter : IValueConverter
{
	public object Convert(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
	{
		return value is true ? Visibility.Visible : Visibility.Collapsed;
	}

	public object ConvertBack(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
