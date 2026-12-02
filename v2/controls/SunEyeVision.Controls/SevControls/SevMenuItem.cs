using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.Controls;

public class SevMenuItem : MenuItem
{
	static SevMenuItem()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SevMenuItem), new FrameworkPropertyMetadata(typeof(SevMenuItem)));
	}
}
