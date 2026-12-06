using System.Windows;
using System.Windows.Controls.Primitives;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Description of RenderTransformThumb.
/// </summary>
public class RenderTransformOriginThumb : Thumb
{
	static RenderTransformOriginThumb()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RenderTransformOriginThumb), new FrameworkPropertyMetadata(typeof(RenderTransformOriginThumb)));
	}
}
