using System.Windows;
using System.Windows.Controls;
using SunEyeVision.PcUi.ImageView;

namespace SunEyeVision.PcUi.Controls;

public class ClientOriginScaleButton : Button
{
	public static readonly DependencyProperty HookSevImageViewProperty;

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

	static ClientOriginScaleButton()
	{
		HookSevImageViewProperty = DependencyProperty.Register("HookSevImageView", typeof(SevImageView), typeof(ClientOriginScaleButton), new PropertyMetadata((object)null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ClientOriginScaleButton), new FrameworkPropertyMetadata(typeof(ClientOriginScaleButton)));
	}

	protected override void OnClick()
	{
		base.OnClick();
		if (HookSevImageView != null)
		{
			HookSevImageView.Init();
		}
	}
}
