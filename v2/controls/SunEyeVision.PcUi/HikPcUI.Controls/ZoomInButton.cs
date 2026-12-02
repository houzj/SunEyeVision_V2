using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SunEyeVision.PcUi.ImageView;

namespace SunEyeVision.PcUi.Controls;

public class ZoomInButton : Button
{
	public static readonly DependencyProperty HookSevImageViewProperty;

	public static readonly DependencyProperty HookImageViewBoxProperty;

	public SevImageView HookSevImageView
	{
		get
		{
			return (SevImageView)GetValue(HookSevImageViewProperty);
		}
		set
		{
			SetValue(HookSevImageViewProperty, value);
		}
	}

	public FrameworkElement HookImageViewBox
	{
		get
		{
			return (FrameworkElement)GetValue(HookImageViewBoxProperty);
		}
		set
		{
			SetValue(HookImageViewBoxProperty, value);
		}
	}

	private static void CallBack(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Button targetElement = d as Button;
		if (e.NewValue != null)
		{
			BindingHelper.BindingPath("EnableZoomIn", "IsEnabled", e.NewValue, BindingMode.TwoWay, targetElement);
		}
	}

	static ZoomInButton()
	{
		HookSevImageViewProperty = DependencyProperty.Register("HookSevImageView", typeof(SevImageView), typeof(ZoomInButton), new PropertyMetadata(null, CallBack));
		HookImageViewBoxProperty = DependencyProperty.Register("HookImageViewBox", typeof(FrameworkElement), typeof(ZoomInButton), new PropertyMetadata(null, CallBack));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ZoomInButton), new FrameworkPropertyMetadata(typeof(ZoomInButton)));
	}

	protected override void OnClick()
	{
		base.OnClick();
		if (HookSevImageView != null)
		{
			HookSevImageView.Shrink();
		}
		if (HookImageViewBox != null)
		{
			HookImageViewBox.GetType().GetMethod("Shrink")?.Invoke(HookImageViewBox, null);
		}
	}
}
