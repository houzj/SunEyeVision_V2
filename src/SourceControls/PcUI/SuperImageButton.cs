using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.SourceCommon.PcUI.Common;

public class SuperImageButton : Button
{
	public static readonly DependencyProperty NormalConnentProperty;

	public static readonly DependencyProperty PressedConnentProperty;

	public static readonly DependencyProperty MOverConnentProperty;

	public static readonly DependencyProperty DisableConnentProperty;

	public object NormalConnent
	{
		get
		{
			return GetValue(NormalConnentProperty);
		}
		set
		{
			SetValue(NormalConnentProperty, value);
		}
	}

	public object PressedConnent
	{
		get
		{
			return GetValue(PressedConnentProperty);
		}
		set
		{
			SetValue(PressedConnentProperty, value);
		}
	}

	public object MOverConnent
	{
		get
		{
			return GetValue(MOverConnentProperty);
		}
		set
		{
			SetValue(MOverConnentProperty, value);
		}
	}

	public object DisableConnent
	{
		get
		{
			return GetValue(DisableConnentProperty);
		}
		set
		{
			SetValue(DisableConnentProperty, value);
		}
	}

	static SuperImageButton()
	{
		NormalConnentProperty = DependencyProperty.Register("NormalConnent", typeof(object), typeof(SuperImageButton), new PropertyMetadata(null));
		PressedConnentProperty = DependencyProperty.Register("PressedConnent", typeof(object), typeof(SuperImageButton), new PropertyMetadata(null));
		MOverConnentProperty = DependencyProperty.Register("MOverConnent", typeof(object), typeof(SuperImageButton), new PropertyMetadata(null));
		DisableConnentProperty = DependencyProperty.Register("DisableConnent", typeof(object), typeof(SuperImageButton), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SuperImageButton), new FrameworkPropertyMetadata(typeof(SuperImageButton)));
	}
}
