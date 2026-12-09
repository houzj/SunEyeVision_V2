using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 结果概览下拉按钮（原厂 <c>VM.ModuleControl.ResultOverviewPopupButton : UserControl</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → ResultOverviewPopupButton.xaml + ResultOverviewPopupButton.xaml.cs:1-69。
/// 属性与默认值与原件一致（HorizontalOffsetVal / VerticalOffsetVal 原厂也是 PropertyMetadata(null)），
/// 视觉模板见同目录 ResultOverviewPopupButton.xaml。
/// </summary>
public partial class ResultOverviewPopupButton : UserControl
{
	public static readonly DependencyProperty ButtonStyleProperty = DependencyProperty.Register("ButtonStyle", typeof(Style), typeof(ResultOverviewPopupButton), new PropertyMetadata(null));

	public static readonly DependencyProperty SubContentProperty = DependencyProperty.Register("SubContent", typeof(ContentControl), typeof(ResultOverviewPopupButton), new PropertyMetadata(null));

	public static readonly DependencyProperty HorizontalOffsetValProperty = DependencyProperty.Register("HorizontalOffsetVal", typeof(double), typeof(ResultOverviewPopupButton), new PropertyMetadata(null));

	public static readonly DependencyProperty VerticalOffsetValProperty = DependencyProperty.Register("VerticalOffsetVal", typeof(double), typeof(ResultOverviewPopupButton), new PropertyMetadata(null));

	public Style ButtonStyle
	{
		get
		{
			return (Style)GetValue(ButtonStyleProperty);
		}
		set
		{
			SetValue(ButtonStyleProperty, value);
		}
	}

	public ContentControl SubContent
	{
		get
		{
			return (ContentControl)GetValue(SubContentProperty);
		}
		set
		{
			SetValue(SubContentProperty, value);
		}
	}

	public double HorizontalOffsetVal
	{
		get
		{
			return (double)GetValue(HorizontalOffsetValProperty);
		}
		set
		{
			SetValue(HorizontalOffsetValProperty, value);
		}
	}

	public double VerticalOffsetVal
	{
		get
		{
			return (double)GetValue(VerticalOffsetValProperty);
		}
		set
		{
			SetValue(VerticalOffsetValProperty, value);
		}
	}

	public ResultOverviewPopupButton()
	{
		InitializeComponent();
	}
}
