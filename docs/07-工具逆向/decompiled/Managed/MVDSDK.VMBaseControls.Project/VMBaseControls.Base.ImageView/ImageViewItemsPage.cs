using System.Windows;
using System.Windows.Controls;

namespace VMBaseControls.Base.ImageView;

public class ImageViewItemsPage : ItemsControl
{
	public static readonly DependencyProperty IsHitTestVisibleOfHostProperty = DependencyProperty.Register("IsHitTestVisibleOfHost", typeof(bool), typeof(ImageViewItemsPage), new PropertyMetadata(true));

	public static readonly DependencyProperty ThicknessScaleProperty = DependencyProperty.Register("ThicknessScale", typeof(double), typeof(ImageViewItemsPage), new PropertyMetadata(1.0));

	public static readonly DependencyProperty ControlToImageRadioProperty = DependencyProperty.Register("ControlToImageRadio", typeof(double), typeof(ImageViewItemsPage), new PropertyMetadata(1.0));

	private Canvas Child;

	public bool IsHitTestVisibleOfHost
	{
		get
		{
			return (bool)GetValue(IsHitTestVisibleOfHostProperty);
		}
		set
		{
			SetValue(IsHitTestVisibleOfHostProperty, value);
		}
	}

	public double ThicknessScale
	{
		get
		{
			return (double)GetValue(ThicknessScaleProperty);
		}
		set
		{
			SetValue(ThicknessScaleProperty, value);
		}
	}

	public double ControlToImageRadio
	{
		get
		{
			return (double)GetValue(ControlToImageRadioProperty);
		}
		set
		{
			SetValue(ControlToImageRadioProperty, value);
		}
	}

	public Canvas SubstituteHost => Child;

	protected override void OnIsMouseCapturedChanged(DependencyPropertyChangedEventArgs e)
	{
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		Child = Template.FindName("Bd", this) as Canvas;
	}
}
