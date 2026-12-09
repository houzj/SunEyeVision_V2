using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 训练向导步骤按钮（原厂 <c>VM.ModuleControl.GuideButton : Button</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → GuideButton.cs:1-80（5 个依赖属性 + ModelTrainStep 普通属性）。
///
/// 原厂控件本身不画任何东西：外观完全由使用方的 Style/ControlTemplate 提供
/// （见 IMVSInspectModuControl\ModelTrainDialog.xaml:25-92 的模板，TemplateBinding 到下列属性）。
/// 因此这里只补齐属性面，不引入任何视觉资源。
/// </summary>
public class GuideButton : Button
{
	public static readonly DependencyProperty LabelContentProperty = DependencyProperty.Register(
		"LabelContent", typeof(string), typeof(GuideButton), new PropertyMetadata(null));

	public static readonly DependencyProperty HelpContentProperty = DependencyProperty.Register(
		"HelpContent", typeof(string), typeof(GuideButton), new PropertyMetadata(null));

	public static readonly DependencyProperty BackImageProperty = DependencyProperty.Register(
		"BackImage", typeof(ImageSource), typeof(GuideButton), new PropertyMetadata(null));

	public static readonly DependencyProperty BackImageClickProperty = DependencyProperty.Register(
		"BackImageClick", typeof(ImageSource), typeof(GuideButton), new PropertyMetadata(null));

	public static readonly DependencyProperty IsCurrentStepProperty = DependencyProperty.Register(
		"IsCurrentStep", typeof(bool), typeof(GuideButton), new PropertyMetadata(false));

	public string LabelContent
	{
		get => (string)GetValue(LabelContentProperty);
		set => SetValue(LabelContentProperty, value);
	}

	public string HelpContent
	{
		get => (string)GetValue(HelpContentProperty);
		set => SetValue(HelpContentProperty, value);
	}

	public ImageSource BackImage
	{
		get => (ImageSource)GetValue(BackImageProperty);
		set => SetValue(BackImageProperty, value);
	}

	public ImageSource BackImageClick
	{
		get => (ImageSource)GetValue(BackImageClickProperty);
		set => SetValue(BackImageClickProperty, value);
	}

	public bool IsCurrentStep
	{
		get => (bool)GetValue(IsCurrentStepProperty);
		set => SetValue(IsCurrentStepProperty, value);
	}

	/// <summary>原厂是普通自动属性（非依赖属性），XAML 里按属性语法赋值即可。</summary>
	public ModelTrainStep ModelTrainStep { get; set; }
}
