using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Designer.Converters;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class PanelMoveAdorner : Control
{
	private ScaleTransform scaleTransform;

	private DesignItem item;

	static PanelMoveAdorner()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PanelMoveAdorner), new FrameworkPropertyMetadata(typeof(PanelMoveAdorner)));
	}

	public PanelMoveAdorner(DesignItem item)
	{
		this.item = item;
		scaleTransform = new ScaleTransform(1.0, 1.0);
		LayoutTransform = scaleTransform;
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		e.Handled = true;
		DesignItem clickedOn = item;
		if (item != null && (item?.View is Canvas || item?.View is Grid))
		{
			DesignItem controlContainerDesignItem = ModelTools.GetControlContainerDesignItem(item, bContainCanvas: false);
			if (controlContainerDesignItem != null)
			{
				clickedOn = controlContainerDesignItem;
			}
		}
		new DragMoveMouseGesture(clickedOn, isDoubleClick: false, setSelectionIfNotMoving: true).Start(item.Services.DesignPanel, e);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		Binding binding = new Binding("IsVisible")
		{
			Source = item.Component
		};
		binding.Converter = CollapsedWhenFalse.Instance;
		BindingOperations.SetBinding(this, UIElement.VisibilityProperty, binding);
		DesignSurface designSurface = this.TryFindParent<DesignSurface>();
		if (designSurface != null && designSurface.ZoomControl != null)
		{
			binding = new Binding("CurrentZoom")
			{
				Source = designSurface.ZoomControl
			};
			binding.Converter = InvertedZoomConverter.Instance;
			BindingOperations.SetBinding(scaleTransform, ScaleTransform.ScaleXProperty, binding);
			BindingOperations.SetBinding(scaleTransform, ScaleTransform.ScaleYProperty, binding);
		}
	}
}
