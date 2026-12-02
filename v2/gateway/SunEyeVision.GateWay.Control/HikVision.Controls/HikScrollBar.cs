using System.Windows;
using System.Windows.Controls.Primitives;

namespace SunEyeVision.Wpf.Controls;

public class SevScrollBar : ScrollBar
{
	static SevScrollBar()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SevScrollBar), new FrameworkPropertyMetadata(typeof(SevScrollBar)));
	}
}
