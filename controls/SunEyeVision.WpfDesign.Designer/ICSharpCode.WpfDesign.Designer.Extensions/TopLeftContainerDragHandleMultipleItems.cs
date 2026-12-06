using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// The drag handle displayed for Framework Elements
/// </summary>
[ExtensionServer(typeof(PrimarySelectionButOnlyWhenMultipleSelectedExtensionServer))]
[ExtensionFor(typeof(FrameworkElement))]
public class TopLeftContainerDragHandleMultipleItems : AdornerProvider
{
	/// <summary />
	public TopLeftContainerDragHandleMultipleItems()
	{
	}

	protected override void OnInitialized()
	{
		base.OnInitialized();
		ContainerDragHandle containerDragHandle = new ContainerDragHandle();
		containerDragHandle.PreviewMouseDown += (object sender, MouseButtonEventArgs e) =>
		{
			new DragMoveMouseGesture(ExtendedItem, isDoubleClick: false).Start(ExtendedItem.Services.DesignPanel, e);
			e.Handled = true;
		};
		ICollection<DesignItem> selectedItems = ExtendedItem.Services.Selection.SelectedItems;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		foreach (DesignItem item in selectedItems)
		{
			Point point = item.View.TranslatePoint(new Point(0.0, 0.0), ExtendedItem.View);
			num = ((num < point.X) ? num : point.X);
			num2 = ((num2 < point.Y) ? num2 : point.Y);
			num3 = ((num3 > point.X + ((FrameworkElement)item.View).ActualWidth) ? num3 : (point.X + ((FrameworkElement)item.View).ActualWidth));
			num4 = ((num4 > point.Y + ((FrameworkElement)item.View).ActualHeight) ? num4 : (point.Y + ((FrameworkElement)item.View).ActualHeight));
		}
		Rectangle rectangle = new Rectangle
		{
			Width = num3 - num + 4.0,
			Height = num4 - num2 + 4.0,
			Stroke = Brushes.Orange,
			StrokeThickness = 1.5,
			StrokeDashArray = new DoubleCollection { 4.0, 2.0 }
		};
		RelativePlacement relativePlacement = new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Top);
		relativePlacement.XOffset = num - 3.0;
		relativePlacement.YOffset = num2 - 3.0;
		RelativePlacement relativePlacement2 = new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Top);
		relativePlacement2.XOffset = num + rectangle.Width - 2.0;
		relativePlacement2.YOffset = num2 + rectangle.Height - 2.0;
		AddAdorner(relativePlacement, AdornerOrder.Background, containerDragHandle);
		AddAdorner(relativePlacement2, AdornerOrder.Background, rectangle);
	}
}
