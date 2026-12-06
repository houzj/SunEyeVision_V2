using System.Windows;
using System.Windows.Controls.Primitives;

namespace SunEyeVision.Frontend.Controls;

public class FwScrollBar : ScrollBar
{
	static FwScrollBar()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FwScrollBar), new FrameworkPropertyMetadata(typeof(FwScrollBar)));
	}
}
