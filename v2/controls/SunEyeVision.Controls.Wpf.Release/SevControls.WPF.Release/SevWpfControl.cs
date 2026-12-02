using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.Controls.Wpf.Release;

public class SevWpfControl : Control
{
	static SevWpfControl()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SevWpfControl), new FrameworkPropertyMetadata(typeof(SevWpfControl)));
	}
}
