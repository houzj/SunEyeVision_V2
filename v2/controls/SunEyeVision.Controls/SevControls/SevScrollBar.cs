using System.Windows;
using System.Windows.Controls.Primitives;

namespace SunEyeVision.Controls;

public class SevScrollBar : ScrollBar
{
	static SevScrollBar()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SevScrollBar), new FrameworkPropertyMetadata(typeof(SevScrollBar)));
	}
}
