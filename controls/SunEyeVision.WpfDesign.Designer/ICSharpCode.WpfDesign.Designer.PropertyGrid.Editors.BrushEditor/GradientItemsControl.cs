using System.Windows;
using System.Windows.Controls.Primitives;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors.BrushEditor;

public class GradientItemsControl : Selector
{
	protected override DependencyObject GetContainerForItemOverride()
	{
		return new GradientThumb();
	}
}
