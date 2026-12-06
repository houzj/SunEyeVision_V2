using System;
using System.Windows;

namespace ICSharpCode.WpfDesign.Adorners;

/// <summary>
/// Placement class providing properties for different kinds of relative placements.
/// </summary>
public sealed class RelativePlacement : AdornerPlacement
{
	private double widthRelativeToDesiredWidth;

	private double heightRelativeToDesiredHeight;

	private double widthRelativeToContentWidth;

	private double heightRelativeToContentHeight;

	private double widthOffset;

	private double heightOffset;

	private double xOffset;

	private double yOffset;

	private double xRelativeToAdornerWidth;

	private double yRelativeToAdornerHeight;

	private double xRelativeToContentWidth;

	private double yRelativeToContentHeight;

	/// <summary>
	/// Gets/Sets the width of the adorner as factor relative to the desired adorner width.
	/// </summary>
	public double WidthRelativeToDesiredWidth
	{
		get
		{
			return widthRelativeToDesiredWidth;
		}
		set
		{
			widthRelativeToDesiredWidth = value;
		}
	}

	/// <summary>
	/// Gets/Sets the height of the adorner as factor relative to the desired adorner height.
	/// </summary>
	public double HeightRelativeToDesiredHeight
	{
		get
		{
			return heightRelativeToDesiredHeight;
		}
		set
		{
			heightRelativeToDesiredHeight = value;
		}
	}

	/// <summary>
	/// Gets/Sets the width of the adorner as factor relative to the width of the adorned item.
	/// </summary>
	public double WidthRelativeToContentWidth
	{
		get
		{
			return widthRelativeToContentWidth;
		}
		set
		{
			widthRelativeToContentWidth = value;
		}
	}

	/// <summary>
	/// Gets/Sets the height of the adorner as factor relative to the height of the adorned item.
	/// </summary>
	public double HeightRelativeToContentHeight
	{
		get
		{
			return heightRelativeToContentHeight;
		}
		set
		{
			heightRelativeToContentHeight = value;
		}
	}

	/// <summary>
	/// Gets/Sets an offset that is added to the adorner width for the size calculation.
	/// </summary>
	public double WidthOffset
	{
		get
		{
			return widthOffset;
		}
		set
		{
			widthOffset = value;
		}
	}

	/// <summary>
	/// Gets/Sets an offset that is added to the adorner height for the size calculation.
	/// </summary>
	public double HeightOffset
	{
		get
		{
			return heightOffset;
		}
		set
		{
			heightOffset = value;
		}
	}

	/// <summary>
	/// Gets/Sets an offset that is added to the adorner position.
	/// </summary>
	public double XOffset
	{
		get
		{
			return xOffset;
		}
		set
		{
			xOffset = value;
		}
	}

	/// <summary>
	/// Gets/Sets an offset that is added to the adorner position.
	/// </summary>
	public double YOffset
	{
		get
		{
			return yOffset;
		}
		set
		{
			yOffset = value;
		}
	}

	/// <summary>
	/// Gets/Sets the left border of the adorner element as factor relative to the width of the adorner.
	/// </summary>
	public double XRelativeToAdornerWidth
	{
		get
		{
			return xRelativeToAdornerWidth;
		}
		set
		{
			xRelativeToAdornerWidth = value;
		}
	}

	/// <summary>
	/// Gets/Sets the top border of the adorner element as factor relative to the height of the adorner.
	/// </summary>
	public double YRelativeToAdornerHeight
	{
		get
		{
			return yRelativeToAdornerHeight;
		}
		set
		{
			yRelativeToAdornerHeight = value;
		}
	}

	/// <summary>
	/// Gets/Sets the left border of the adorner element as factor relative to the width of the adorned content.
	/// </summary>
	public double XRelativeToContentWidth
	{
		get
		{
			return xRelativeToContentWidth;
		}
		set
		{
			xRelativeToContentWidth = value;
		}
	}

	/// <summary>
	/// Gets/Sets the top border of the adorner element as factor relative to the height of the adorned content.
	/// </summary>
	public double YRelativeToContentHeight
	{
		get
		{
			return yRelativeToContentHeight;
		}
		set
		{
			yRelativeToContentHeight = value;
		}
	}

	/// <summary>
	/// Creates a new RelativePlacement instance. The default instance is a adorner with zero size, you
	/// have to set some properties to define the placement.
	/// </summary>
	public RelativePlacement()
	{
	}

	/// <summary>
	/// Creates a new RelativePlacement instance from the specified horizontal and vertical alignments.
	/// </summary>
	public RelativePlacement(HorizontalAlignment horizontal, VerticalAlignment vertical)
	{
		switch (horizontal)
		{
		case HorizontalAlignment.Left:
			widthRelativeToDesiredWidth = 1.0;
			xRelativeToAdornerWidth = -1.0;
			break;
		case HorizontalAlignment.Right:
			widthRelativeToDesiredWidth = 1.0;
			xRelativeToContentWidth = 1.0;
			break;
		case HorizontalAlignment.Center:
			widthRelativeToDesiredWidth = 1.0;
			xRelativeToContentWidth = 0.5;
			xRelativeToAdornerWidth = -0.5;
			break;
		case HorizontalAlignment.Stretch:
			widthRelativeToContentWidth = 1.0;
			break;
		}
		switch (vertical)
		{
		case VerticalAlignment.Top:
			heightRelativeToDesiredHeight = 1.0;
			yRelativeToAdornerHeight = -1.0;
			break;
		case VerticalAlignment.Bottom:
			heightRelativeToDesiredHeight = 1.0;
			yRelativeToContentHeight = 1.0;
			break;
		case VerticalAlignment.Center:
			heightRelativeToDesiredHeight = 1.0;
			yRelativeToContentHeight = 0.5;
			yRelativeToAdornerHeight = -0.5;
			break;
		case VerticalAlignment.Stretch:
			heightRelativeToContentHeight = 1.0;
			break;
		}
	}

	private Size CalculateSize(UIElement adorner, Size adornedElementSize)
	{
		return new Size(Math.Max(widthOffset + widthRelativeToDesiredWidth * adorner.DesiredSize.Width + widthRelativeToContentWidth * adornedElementSize.Width, 0.0), Math.Max(heightOffset + heightRelativeToDesiredHeight * adorner.DesiredSize.Height + heightRelativeToContentHeight * adornedElementSize.Height, 0.0));
	}

	private Point CalculatePosition(Size adornedElementSize, Size adornerSize)
	{
		return new Point(xOffset + xRelativeToAdornerWidth * adornerSize.Width + xRelativeToContentWidth * adornedElementSize.Width, yOffset + yRelativeToAdornerHeight * adornerSize.Height + yRelativeToContentHeight * adornedElementSize.Height);
	}

	/// <summary>
	/// Arranges the adorner element on the specified adorner panel.
	/// </summary>
	public override void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize)
	{
		Size size = CalculateSize(adorner, adornedElementSize);
		adorner.Arrange(new Rect(CalculatePosition(adornedElementSize, size), size));
	}
}
