using System.Windows;
using System.Windows.Controls;

using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.MarkInspUI;

/// <summary>
/// 原厂 <c>VM.ModuleControl.ResultOverviewPopupButton</c> 的最小占位（本仓尚未迁移该控件）。
/// 仅保留原厂 XAML 使用的属性与内容槽，保证 OCR 训练页的布局/触发器/绑定路径原样加载；
/// 弹出面板与滑块交互后续迁移时替换，不在此实现业务。
/// </summary>
public class ResultOverviewPopupButton : Button
{
	public static readonly DependencyProperty ButtonStyleProperty = DependencyProperty.Register(
		"ButtonStyle", typeof(Style), typeof(ResultOverviewPopupButton), new PropertyMetadata(null));

	public static readonly DependencyProperty HorizontalOffsetValProperty = DependencyProperty.Register(
		"HorizontalOffsetVal", typeof(double), typeof(ResultOverviewPopupButton), new PropertyMetadata(0d));

	public static readonly DependencyProperty VerticalOffsetValProperty = DependencyProperty.Register(
		"VerticalOffsetVal", typeof(double), typeof(ResultOverviewPopupButton), new PropertyMetadata(0d));

	public static readonly DependencyProperty SubContentProperty = DependencyProperty.Register(
		"SubContent", typeof(object), typeof(ResultOverviewPopupButton), new PropertyMetadata(null));

	public Style ButtonStyle
	{
		get => (Style)GetValue(ButtonStyleProperty);
		set => SetValue(ButtonStyleProperty, value);
	}

	public double HorizontalOffsetVal
	{
		get => (double)GetValue(HorizontalOffsetValProperty);
		set => SetValue(HorizontalOffsetValProperty, value);
	}

	public double VerticalOffsetVal
	{
		get => (double)GetValue(VerticalOffsetValProperty);
		set => SetValue(VerticalOffsetValProperty, value);
	}

	public object SubContent
	{
		get => GetValue(SubContentProperty);
		set => SetValue(SubContentProperty, value);
	}
}

/// <summary>
/// 原厂 <c>VM.ModuleControl.PxSlider</c> 的最小占位（本仓尚未迁移该控件）。
/// 只保留 Value 与原厂 XAML 监听的两个路由事件；滑块外观走原厂 Style 绑定，不在此重画。
/// </summary>
public class PxSlider : Slider
{
	public static readonly RoutedEvent OnThumbMouseLeftButtonDownEvent = EventManager.RegisterRoutedEvent(
		"OnThumbMouseLeftButtonDown", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(PxSlider));

	public static readonly RoutedEvent OnThumbMouseLeftButtonUpEvent = EventManager.RegisterRoutedEvent(
		"OnThumbMouseLeftButtonUp", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(PxSlider));

	public event RoutedEventHandler OnThumbMouseLeftButtonDown
	{
		add => AddHandler(OnThumbMouseLeftButtonDownEvent, value);
		remove => RemoveHandler(OnThumbMouseLeftButtonDownEvent, value);
	}

	public event RoutedEventHandler OnThumbMouseLeftButtonUp
	{
		add => AddHandler(OnThumbMouseLeftButtonUpEvent, value);
		remove => RemoveHandler(OnThumbMouseLeftButtonUpEvent, value);
	}
}
