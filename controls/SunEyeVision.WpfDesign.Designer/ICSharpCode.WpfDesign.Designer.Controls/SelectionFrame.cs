using System.Windows;
using System.Windows.Controls;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// The rectangle shown during a rubber-band selecting operation.
/// </summary>
public class SelectionFrame : Control
{
	static SelectionFrame()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SelectionFrame), new FrameworkPropertyMetadata(typeof(SelectionFrame)));
	}
}
