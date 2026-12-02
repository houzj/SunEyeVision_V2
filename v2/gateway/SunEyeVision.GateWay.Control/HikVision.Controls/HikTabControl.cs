using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.Wpf.Controls;

public class SevTabControl : TabControl
{
	public static readonly DependencyProperty ExpanderDirectionProperty;

	public ExpandDirection ExpanderDirection
	{
		get
		{
			return (ExpandDirection)GetValue(ExpanderDirectionProperty);
		}
		set
		{
			SetValue(ExpanderDirectionProperty, value);
		}
	}

	static SevTabControl()
	{
		ExpanderDirectionProperty = DependencyProperty.Register("ExpanderDirection", typeof(ExpandDirection), typeof(SevTabControl), new PropertyMetadata(ExpandDirection.LeftToRight));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SevTabControl), new FrameworkPropertyMetadata(typeof(SevTabControl)));
	}
}
