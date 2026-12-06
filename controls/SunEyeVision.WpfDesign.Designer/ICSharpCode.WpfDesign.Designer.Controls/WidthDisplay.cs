using System.Windows;
using System.Windows.Controls;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Display width of the element.
/// </summary>
public class WidthDisplay : Control
{
	static WidthDisplay()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(WidthDisplay), new FrameworkPropertyMetadata(typeof(WidthDisplay)));
	}
}
