using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.Frontend.Controls;

public class FwScrollViewer : ScrollViewer
{
	static FwScrollViewer()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FwScrollViewer), new FrameworkPropertyMetadata(typeof(FwScrollViewer)));
	}
}
