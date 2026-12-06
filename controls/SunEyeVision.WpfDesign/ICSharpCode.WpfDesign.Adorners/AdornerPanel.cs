using System;
using System.Windows;
using System.Windows.Controls;

namespace ICSharpCode.WpfDesign.Adorners;

/// <summary>
/// Manages display of adorners on the design surface.
/// </summary>
public sealed class AdornerPanel : Panel
{
	/// <summary>
	/// The dependency property used to store the placement of adorner visuals.
	/// </summary>
	public static readonly DependencyProperty PlacementProperty = DependencyProperty.RegisterAttached("Placement", typeof(AdornerPlacement), typeof(AdornerPanel), new FrameworkPropertyMetadata(AdornerPlacement.FillContent, FrameworkPropertyMetadataOptions.AffectsParentMeasure));

	private UIElement _adornedElement;

	private DesignItem _adornedDesignItem;

	private AdornerOrder _Order = AdornerOrder.Content;

	/// <summary>
	/// Gets the element adorned by this AdornerPanel.
	/// </summary>
	public UIElement AdornedElement => _adornedElement;

	/// <summary>
	/// Gets the design item adorned by this AdornerPanel.
	/// </summary>
	public DesignItem AdornedDesignItem => _adornedDesignItem;

	/// <summary>
	/// Gets/Sets the order used to display the AdornerPanel relative to other AdornerPanels.
	/// Do not change this property after the panel was added to an AdornerLayer!
	/// </summary>
	public AdornerOrder Order
	{
		get
		{
			return _Order;
		}
		set
		{
			_Order = value;
		}
	}

	/// <summary>
	/// 装饰器面板
	/// </summary>
	public AdornerPanel()
	{
	}

	/// <summary>
	/// Gets the placement of the specified adorner.
	/// </summary>
	public static AdornerPlacement GetPlacement(UIElement adorner)
	{
		if (adorner == null)
		{
			throw new ArgumentNullException("adorner");
		}
		return (AdornerPlacement)adorner.GetValue(PlacementProperty);
	}

	/// <summary>
	/// Converts an absolute vector to a vector relative to the element adorned by this <see cref="T:ICSharpCode.WpfDesign.Adorners.AdornerPanel" />.
	/// </summary>
	public Vector AbsoluteToRelative(Vector absolute)
	{
		return new Vector(absolute.X / ((FrameworkElement)_adornedElement).ActualWidth, absolute.Y / ((FrameworkElement)_adornedElement).ActualHeight);
	}

	/// <summary>
	/// Converts a vector relative to the element adorned by this <see cref="T:ICSharpCode.WpfDesign.Adorners.AdornerPanel" /> to an absolute vector.
	/// </summary>
	public Vector RelativeToAbsolute(Vector relative)
	{
		return new Vector(relative.X * ((FrameworkElement)_adornedElement).ActualWidth, relative.Y * ((FrameworkElement)_adornedElement).ActualHeight);
	}

	/// <summary>
	/// Sets the placement of the specified adorner.
	/// </summary>
	public static void SetPlacement(UIElement adorner, AdornerPlacement placement)
	{
		if (adorner == null)
		{
			throw new ArgumentNullException("adorner");
		}
		if (placement == null)
		{
			throw new ArgumentNullException("placement");
		}
		adorner.SetValue(PlacementProperty, placement);
	}

	/// <summary>
	/// Sets the AdornedElement and AdornedDesignItem properties.
	/// This method can be called only once.
	/// </summary>
	public void SetAdornedElement(UIElement adornedElement, DesignItem adornedDesignItem)
	{
		if (adornedElement == null)
		{
			throw new ArgumentNullException("adornedElement");
		}
		if (_adornedElement != adornedElement || _adornedDesignItem != adornedDesignItem)
		{
			if (_adornedElement != null)
			{
				throw new InvalidOperationException("AdornedElement is already set.");
			}
			_adornedElement = adornedElement;
			_adornedDesignItem = adornedDesignItem;
		}
	}

	/// <summary />
	protected override Size MeasureOverride(Size availableSize)
	{
		if (AdornedElement != null)
		{
			foreach (DependencyObject internalChild in InternalChildren)
			{
				if (internalChild is UIElement uIElement)
				{
					uIElement.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				}
			}
			return PlacementOperation.GetRealElementSize(AdornedElement);
		}
		return base.MeasureOverride(availableSize);
	}

	/// <summary />
	protected override Size ArrangeOverride(Size finalSize)
	{
		foreach (UIElement internalChild in InternalChildren)
		{
			GetPlacement(internalChild).Arrange(this, internalChild, finalSize);
		}
		return finalSize;
	}
}
