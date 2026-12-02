using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.Wpf.Controls;

public class SevScrollViewer : ScrollViewer
{
	static SevScrollViewer()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SevScrollViewer), new FrameworkPropertyMetadata(typeof(SevScrollViewer)));
	}
}
