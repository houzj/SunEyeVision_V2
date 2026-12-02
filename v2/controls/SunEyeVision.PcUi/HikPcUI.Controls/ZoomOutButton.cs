using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SunEyeVision.PcUi.ImageView;

namespace SunEyeVision.PcUi.Controls;

public class ZoomOutButton : Button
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

	static ZoomOutButton()
	{
		HookSevImageViewProperty = DependencyProperty.Register("HookSevImageView", typeof(SevImageView), typeof(ZoomOutButton), new PropertyMetadata(null, CallBack));
		HookImageViewBoxProperty = DependencyProperty.Register("HookImageViewBox", typeof(FrameworkElement), typeof(ZoomOutButton), new PropertyMetadata(null, CallBack));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ZoomOutButton), new FrameworkPropertyMetadata(typeof(ZoomOutButton)));
	}

	private static void CallBack(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Button targetElement = d as Button;
		if (e.NewValue != null)
		{
			BindingHelper.BindingPath("EnableZoomOut", "IsEnabled", e.NewValue, BindingMode.TwoWay, targetElement);
		}
	}

	protected override void OnClick()
	{
		base.OnClick();
		if (HookSevImageView != null)
		{
			HookSevImageView.Enlarge();
		}
		if (HookImageViewBox != null)
		{
			HookImageViewBox.GetType().GetMethod("Enlarge")?.Invoke(HookImageViewBox, null);
		}
	}
}
