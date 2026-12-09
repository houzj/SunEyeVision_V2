using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 结果概览下拉按钮（原厂 <c>VM.ModuleControl.ResultOverviewPopupButton : UserControl</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → ResultOverviewPopupButton.xaml + .xaml.cs:1-65。
///
/// 原厂结构是一个把模板换成 ComboBox 的 UserControl：ToggleButton 用调用方给的 ButtonStyle，
/// 下拉内容（SubContent）放在 Popup 里，弹出位置由 HorizontalOffsetVal / VerticalOffsetVal 控制。
/// 这里用 ToggleButton + Popup 等价实现（面板只用这 4 个属性 + Style/DataContext，
/// 见 LocationModelPage.xaml:382-408 的橡皮擦大小按钮）。
/// </summary>
public class ResultOverviewPopupButton : UserControl
{
	public static readonly DependencyProperty ButtonStyleProperty = DependencyProperty.Register(
		"ButtonStyle", typeof(Style), typeof(ResultOverviewPopupButton), new PropertyMetadata(null));

	public static readonly DependencyProperty SubContentProperty = DependencyProperty.Register(
		"SubContent", typeof(ContentControl), typeof(ResultOverviewPopupButton), new PropertyMetadata(null));

	public static readonly DependencyProperty HorizontalOffsetValProperty = DependencyProperty.Register(
		"HorizontalOffsetVal", typeof(double), typeof(ResultOverviewPopupButton), new PropertyMetadata(0.0));

	public static readonly DependencyProperty VerticalOffsetValProperty = DependencyProperty.Register(
		"VerticalOffsetVal", typeof(double), typeof(ResultOverviewPopupButton), new PropertyMetadata(0.0));

	/// <summary>下拉是否展开（原厂由模板内 ComboBox 的 IsDropDownOpen 承担，这里作为依赖属性暴露）。</summary>
	public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
		"IsOpen", typeof(bool), typeof(ResultOverviewPopupButton), new PropertyMetadata(false));

	private readonly Popup popup = new Popup { AllowsTransparency = true, StaysOpen = false };

	public ResultOverviewPopupButton()
	{
		ToggleButton toggle = new ToggleButton
		{
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch
		};
		toggle.SetBinding(StyleProperty, new Binding(nameof(ButtonStyle)) { Source = this });
		toggle.SetBinding(ToggleButton.IsCheckedProperty, new Binding(nameof(IsOpen)) { Source = this, Mode = BindingMode.TwoWay });

		popup.SetBinding(Popup.IsOpenProperty, new Binding(nameof(IsOpen)) { Source = this, Mode = BindingMode.TwoWay });
		popup.SetBinding(Popup.HorizontalOffsetProperty, new Binding(nameof(HorizontalOffsetVal)) { Source = this });
		popup.SetBinding(Popup.VerticalOffsetProperty, new Binding(nameof(VerticalOffsetVal)) { Source = this });

		ContentPresenter presenter = new ContentPresenter();
		presenter.SetBinding(ContentPresenter.ContentProperty, new Binding(nameof(SubContent)) { Source = this });
		popup.Child = presenter;

		popup.PlacementTarget = toggle;
		popup.Placement = PlacementMode.Bottom;
		Content = toggle;
	}

	/// <summary>下拉是否展开。</summary>
	public bool IsOpen
	{
		get => (bool)GetValue(IsOpenProperty);
		set => SetValue(IsOpenProperty, value);
	}

	public Style ButtonStyle
	{
		get => (Style)GetValue(ButtonStyleProperty);
		set => SetValue(ButtonStyleProperty, value);
	}

	public ContentControl SubContent
	{
		get => (ContentControl)GetValue(SubContentProperty);
		set => SetValue(SubContentProperty, value);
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
}
