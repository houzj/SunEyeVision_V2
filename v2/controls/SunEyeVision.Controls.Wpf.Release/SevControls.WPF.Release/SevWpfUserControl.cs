using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.Controls.Wpf.Release;

public class SevWpfUserControl : UserControl
{
	static SevWpfUserControl()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SevWpfUserControl), new FrameworkPropertyMetadata(typeof(SevWpfUserControl)));
	}
}
