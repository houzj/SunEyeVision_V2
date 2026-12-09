using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SunEyeVision.FrontendUI.Design.Guide;

public class GuideButton : Button
{
	public static readonly DependencyProperty LabelContentProperty = DependencyProperty.Register("LabelContent", typeof(string), typeof(GuideButton), new PropertyMetadata((object)null));

	public static readonly DependencyProperty BackImageProperty = DependencyProperty.Register("BackImage", typeof(ImageSource), typeof(GuideButton), new PropertyMetadata((object)null));

	public static readonly DependencyProperty BackImageClickProperty = DependencyProperty.Register("BackImageClick", typeof(ImageSource), typeof(GuideButton), new PropertyMetadata((object)null));

	public static readonly DependencyProperty IsCurrentStepProperty = DependencyProperty.Register("IsCurrentStep", typeof(bool), typeof(GuideButton), new PropertyMetadata(false));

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

	public FrontendUIGuideStep FrontendGuideStep { get; set; }
}
