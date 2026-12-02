using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.Controls.Wpf.Release;

public class VMWpfControl : Control
{
	static VMWpfControl()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(VMWpfControl), new FrameworkPropertyMetadata(typeof(VMWpfControl)));
	}
}
