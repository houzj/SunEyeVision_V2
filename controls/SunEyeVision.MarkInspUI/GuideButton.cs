using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.MarkInspUI;

public class GuideButton : Button
{
	public static readonly DependencyProperty LabelContentProperty = DependencyProperty.Register("LabelContent", typeof(string), typeof(GuideButton), new PropertyMetadata((object)null));

	public static readonly DependencyProperty BackImageProperty = DependencyProperty.Register("BackImage", typeof(ImageSource), typeof(GuideButton), new PropertyMetadata((object)null));

	public static readonly DependencyProperty BackImageClickProperty = DependencyProperty.Register("BackImageClick", typeof(ImageSource), typeof(GuideButton), new PropertyMetadata((object)null));

	public static readonly DependencyProperty IsCurrentStepProperty = DependencyProperty.Register("IsCurrentStep", typeof(bool), typeof(GuideButton), new PropertyMetadata(false));

	public static readonly DependencyProperty HelpContentProperty = DependencyProperty.Register("HelpContent", typeof(string), typeof(GuideButton), new PropertyMetadata((object)null));

	public static readonly DependencyProperty ModelTrainStepProperty = DependencyProperty.Register("ModelTrainStep", typeof(ModelTrainStep), typeof(GuideButton), new PropertyMetadata(ModelTrainStep.LocationModel));

	public string LabelContent
	{
		get
		{
			return (string)GetValue(LabelContentProperty);
		}
		set
		{
			SetValue(LabelContentProperty, value);
		}
	}

	public ImageSource BackImage
	{
		get
		{
			return (ImageSource)GetValue(BackImageProperty);
		}
		set
		{
			SetValue(BackImageProperty, value);
		}
	}

	public ImageSource BackImageClick
	{
		get
		{
			return (ImageSource)GetValue(BackImageClickProperty);
		}
		set
		{
			SetValue(BackImageClickProperty, value);
		}
	}

	public bool IsCurrentStep
	{
		get
		{
			return (bool)GetValue(IsCurrentStepProperty);
		}
		set
		{
			SetValue(IsCurrentStepProperty, value);
		}
	}

	public string HelpContent
	{
		get => (string)GetValue(HelpContentProperty);
		set => SetValue(HelpContentProperty, value);
	}

	public ModelTrainStep ModelTrainStep
	{
		get => (ModelTrainStep)GetValue(ModelTrainStepProperty);
		set => SetValue(ModelTrainStepProperty, value);
	}
}
