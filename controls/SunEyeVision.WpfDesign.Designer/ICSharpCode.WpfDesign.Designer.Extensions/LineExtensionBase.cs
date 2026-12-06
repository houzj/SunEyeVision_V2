using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// base class for the Line, Polyline and Polygon extension classes
/// </summary>
public class LineExtensionBase : SelectionAdornerProvider
{
	/// <summary>
	/// Used instead of Rect to allow negative values on "Width" and "Height" (here called X and Y).
	/// </summary>
	protected class Bounds
	{
		public double X;

		public double Y;

		public double Left;

		public double Top;
	}

	protected AdornerPanel adornerPanel;

	protected IEnumerable resizeThumbs;

	/// <summary>An array containing this.ExtendedItem as only element</summary>
	protected readonly DesignItem[] extendedItemArray = new DesignItem[1];

	protected IPlacementBehavior resizeBehavior;

	protected PlacementOperation operation;

	protected ChangeGroup changeGroup;

	private Canvas _surface;

	protected bool _isResizing;

	private TextBlock _text;

	/// <summary>
	/// Gets whether this extension is resizing any element.
	/// </summary>
	public bool IsResizing => _isResizing;

	/// <summary>
	/// on creation add adornerlayer
	/// </summary>
	public LineExtensionBase()
	{
		_surface = new Canvas();
		adornerPanel = new AdornerPanel
		{
			MinWidth = 10.0,
			MinHeight = 10.0
		};
		adornerPanel.Order = AdornerOrder.Foreground;
		adornerPanel.Children.Add(_surface);
		Adorners.Add(adornerPanel);
	}

	protected void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		UpdateAdornerVisibility();
	}

	protected override void OnRemove()
	{
		ExtendedItem.PropertyChanged -= OnPropertyChanged;
		base.OnRemove();
	}

	protected void UpdateAdornerVisibility()
	{
		FrameworkElement frameworkElement = ExtendedItem.View as FrameworkElement;
		foreach (DesignerThumb resizeThumb in resizeThumbs)
		{
			bool flag = resizeBehavior != null && resizeBehavior.CanPlace(extendedItemArray, PlacementType.Resize, resizeThumb.Alignment);
			resizeThumb.Visibility = ((!flag) ? Visibility.Hidden : Visibility.Visible);
		}
	}

	/// <summary>
	/// Places resize thumbs at their respective positions
	/// and streches out thumbs which are at the center of outline to extend resizability across the whole outline
	/// </summary>
	/// <param name="designerThumb"></param>
	/// <param name="alignment"></param>
	/// <param name="index">if using a polygon or multipoint adorner this is the index of the point in the Points array</param>
	/// <returns></returns>
	protected PointTrackerPlacementSupport Place(DesignerThumb designerThumb, PlacementAlignment alignment, int index = -1)
	{
		return new PointTrackerPlacementSupport(ExtendedItem.View as Shape, alignment, index);
	}

	/// <summary>
	/// forces redraw of shape
	/// </summary>
	protected void Invalidate()
	{
		if (ExtendedItem.View is Shape shape)
		{
			shape.InvalidateVisual();
			shape.BringIntoView();
		}
	}

	protected void SetSurfaceInfo(int x, int y, string s)
	{
		if (_text == null)
		{
			_text = new TextBlock
			{
				FontSize = 8.0,
				FontStyle = FontStyles.Italic
			};
			_surface.Children.Add(_text);
		}
		AdornerPanel adornerPanel = _surface.Parent as AdornerPanel;
		_surface.Width = adornerPanel.Width;
		_surface.Height = adornerPanel.Height;
		_text.Text = s;
		Canvas.SetLeft(_text, x);
		Canvas.SetTop(_text, y);
	}

	protected void HideSizeAndShowHandles()
	{
		SizeDisplayExtension sizeDisplayExtension = null;
		MarginHandleExtension marginHandleExtension = null;
		foreach (Extension extension in ExtendedItem.Extensions)
		{
			if (extension is SizeDisplayExtension)
			{
				sizeDisplayExtension = extension as SizeDisplayExtension;
			}
			if (extension is MarginHandleExtension)
			{
				marginHandleExtension = extension as MarginHandleExtension;
			}
		}
		if (sizeDisplayExtension != null)
		{
			sizeDisplayExtension.HeightDisplay.Visibility = Visibility.Hidden;
			sizeDisplayExtension.WidthDisplay.Visibility = Visibility.Hidden;
		}
		marginHandleExtension?.ShowHandles();
	}

	protected void ResetWidthHeightProperties()
	{
		ExtendedItem.Properties.GetProperty(FrameworkElement.HeightProperty).Reset();
		ExtendedItem.Properties.GetProperty(FrameworkElement.WidthProperty).Reset();
	}
}
