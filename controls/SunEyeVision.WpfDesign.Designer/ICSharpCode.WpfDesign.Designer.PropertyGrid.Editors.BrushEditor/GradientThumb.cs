using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors.BrushEditor;

public class GradientThumb : Thumb
{
	public GradientStop GradientStop => DataContext as GradientStop;

	protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
	{
		base.OnPreviewMouseDown(e);
		GradientItemsControl gradientItemsControl = ItemsControl.ItemsControlFromItemContainer(this) as GradientItemsControl;
		gradientItemsControl.SelectedItem = GradientStop;
	}
}
