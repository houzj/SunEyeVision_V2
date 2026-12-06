using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Draws a dotted line around selected UIElements.
/// </summary>
[ExtensionFor(typeof(UIElement))]
public class SelectedElementRectangleExtension : SelectionAdornerProvider
{
	/// <summary>
	/// Creates a new SelectedElementRectangleExtension instance.
	/// </summary>
	public SelectedElementRectangleExtension()
	{
		Rectangle rectangle = new Rectangle
		{
			SnapsToDevicePixels = true,
			Stroke = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 247, 105, 0)),
			StrokeThickness = 2.5,
			IsHitTestVisible = false
		};
		RelativePlacement placement = new RelativePlacement(HorizontalAlignment.Stretch, VerticalAlignment.Stretch)
		{
			XOffset = -1.0,
			YOffset = -1.0,
			WidthOffset = 2.0,
			HeightOffset = 2.0
		};
		AddAdornersToTop(placement, rectangle);
	}
}
