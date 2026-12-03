using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern;


namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public class AdornerPanel : Panel
{
	public double offsetLeft = 0.0;

	public double offsetTop = 0.0;

	public double left = 0.0;

	public double top = 0.0;

	public GeneralTransform transform = null;

	public static readonly DependencyProperty PlacementProperty = DependencyProperty.RegisterAttached("Placement", typeof(AdornerPlacement), typeof(AdornerPanel), new FrameworkPropertyMetadata(AdornerPlacement.FillContent, FrameworkPropertyMetadataOptions.AffectsParentMeasure));

	private UIElement _adornedElement;

	private IExtensionItem _adornedDesignItem;

	public UIElement WorkAreaElement { get; set; }

	public UIElement AdornedElement => _adornedElement;

	public bool IsAdornedElementTransformToWorkAreaElement { get; set; } = true;

	public double OffsetLeft
	{
		get
		{
			return offsetLeft;
		}
		set
		{
			offsetLeft = value;
			(Parent as UIElement).InvalidateVisual();
		}
	}

	public double OffsetTop
	{
		get
		{
			return offsetTop;
		}
		set
		{
			offsetTop = value;
			(Parent as UIElement).InvalidateVisual();
		}
	}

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

	public void SetAdornedElement(UIElement adornedElement, IExtensionItem adornedDesignItem)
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

	protected override Size ArrangeOverride(Size finalSize)
	{
		foreach (UIElement internalChild in InternalChildren)
		{
			GetPlacement(internalChild).Arrange(this, internalChild, finalSize);
			if (internalChild is AdornerPanel adornerPanel)
			{
				if (WorkAreaElement != null && adornerPanel.IsAdornedElementTransformToWorkAreaElement)
				{
					transform = AdornedElement.TransformToAncestor(WorkAreaElement);
				}
				else if (transform == null)
				{
					transform = new MatrixTransform();
				}
				MatrixTransform matrixTransform = transform as MatrixTransform;
				string text = matrixTransform.ToString();
				GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
				string[] array = matrixTransform.ToString().Split(',');
				double num = 1.0;
				double num2 = 1.0;
				double num3 = 0.0;
				double num4 = 0.0;
				if (array.Length > 4)
				{
					num = double.Parse(array[0]);
					num2 = double.Parse(array[3]);
					num3 = double.Parse(array[4]) * num;
					num4 = double.Parse(array[5]) * num2;
				}
				generalTransformGroup.Children.Add(transform);
				double num5 = (adornerPanel.offsetLeft - left) * num + left;
				double num6 = (adornerPanel.offsetTop - top) * num2 + top;
				generalTransformGroup.Children.Add(new TranslateTransform(num5 - num3, num6 - num4));
				internalChild.RenderTransform = generalTransformGroup.ToTransform();
			}
		}
		return finalSize;
	}

	public void SetOffsets(Point point, bool isInvalidate = true)
	{
		offsetLeft = point.X;
		offsetTop = point.Y;
		if (isInvalidate)
		{
			(Parent as UIElement).InvalidateVisual();
		}
	}

	public void SetOffsets(double left, double top)
	{
		offsetLeft = left;
		offsetTop = top;
		(Parent as UIElement).InvalidateVisual();
	}

	public static AdornerPlacement GetPlacement(UIElement adorner)
	{
		if (adorner == null)
		{
			throw new ArgumentNullException("adorner");
		}
		return (AdornerPlacement)adorner.GetValue(PlacementProperty);
	}
}
