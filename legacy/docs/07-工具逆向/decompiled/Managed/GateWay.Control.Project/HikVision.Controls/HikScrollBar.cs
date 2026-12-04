using System.Windows;
using System.Windows.Controls.Primitives;

namespace HikVision.Controls;

public class HikScrollBar : ScrollBar
{
	static HikScrollBar()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(HikScrollBar), new FrameworkPropertyMetadata(typeof(HikScrollBar)));
	}
}
