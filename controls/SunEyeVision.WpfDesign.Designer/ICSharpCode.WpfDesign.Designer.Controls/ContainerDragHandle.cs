using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Designer.Converters;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// A thumb where the look can depend on the IsPrimarySelection property.
/// Used by UIElementSelectionRectangle.
/// </summary>
public class ContainerDragHandle : Control
{
	private ScaleTransform scaleTransform;

	static ContainerDragHandle()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ContainerDragHandle), new FrameworkPropertyMetadata(typeof(ContainerDragHandle)));
	}

	public ContainerDragHandle()
	{
		scaleTransform = new ScaleTransform(1.0, 1.0);
		LayoutTransform = scaleTransform;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		DesignSurface designSurface = this.TryFindParent<DesignSurface>();
		if (designSurface != null)
		{
			Binding binding = new Binding("CurrentZoom")
			{
				Source = designSurface.ZoomControl
			};
			binding.Converter = InvertedZoomConverter.Instance;
			BindingOperations.SetBinding(scaleTransform, ScaleTransform.ScaleXProperty, binding);
			BindingOperations.SetBinding(scaleTransform, ScaleTransform.ScaleYProperty, binding);
		}
	}
}
