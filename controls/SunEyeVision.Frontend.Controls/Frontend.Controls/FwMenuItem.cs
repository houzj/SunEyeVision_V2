using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.Frontend.Controls;

public class FwMenuItem : MenuItem
{
	static FwMenuItem()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FwMenuItem), new FrameworkPropertyMetadata(typeof(FwMenuItem)));
	}
}
