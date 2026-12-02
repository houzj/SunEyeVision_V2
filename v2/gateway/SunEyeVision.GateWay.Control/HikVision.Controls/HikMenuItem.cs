using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.Wpf.Controls;

public class SevMenuItem : MenuItem
{
	static SevMenuItem()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SevMenuItem), new FrameworkPropertyMetadata(typeof(SevMenuItem)));
	}
}
