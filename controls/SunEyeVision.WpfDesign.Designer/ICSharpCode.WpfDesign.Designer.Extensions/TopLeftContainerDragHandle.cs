using System.Windows;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// The drag handle displayed for Framework Elements
/// </summary>
[ExtensionServer(typeof(OnlyOneItemSelectedExtensionServer))]
[ExtensionFor(typeof(FrameworkElement))]
public class TopLeftContainerDragHandle : AdornerProvider
{
	/// <summary />
	public TopLeftContainerDragHandle()
	{
		ContainerDragHandle containerDragHandle = new ContainerDragHandle();
		containerDragHandle.PreviewMouseDown += (object sender, MouseButtonEventArgs e) =>
		{
			new DragMoveMouseGesture(ExtendedItem, isDoubleClick: false).Start(ExtendedItem.Services.DesignPanel, e);
			e.Handled = true;
		};
		AddAdorner(new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Top)
		{
			XOffset = -7.0,
			YOffset = -7.0
		}, AdornerOrder.Background, containerDragHandle);
	}
}
