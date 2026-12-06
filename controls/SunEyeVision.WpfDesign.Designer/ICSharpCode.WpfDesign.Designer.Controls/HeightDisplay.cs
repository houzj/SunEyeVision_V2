using System.Windows;
using System.Windows.Controls;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Display height of the element.
/// </summary>
public class HeightDisplay : Control
{
	static HeightDisplay()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(HeightDisplay), new FrameworkPropertyMetadata(typeof(HeightDisplay)));
	}
}
