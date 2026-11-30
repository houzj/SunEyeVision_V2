using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Apps.PcUI.DragDropControl;

public class DragAdorner : Adorner
{
	private Rectangle child;

	private double offsetLeft;

	private double offsetTop;

	public double OffsetLeft
	{
		get
		{
			return offsetLeft;
		}
		set
		{
			offsetLeft = value;
			UpdateLocation();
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
			UpdateLocation();
		}
	}

	protected override int VisualChildrenCount => 1;

	public DragAdorner(UIElement adornedElement, Size size, Brush brush)
		: base(adornedElement)
	{
		child = new Rectangle
		{
			Fill = brush,
			Width = size.Width,
			Height = size.Height,
			IsHitTestVisible = false
		};
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		return new GeneralTransformGroup
		{
			Children = 
			{
				base.GetDesiredTransform(transform),
				(GeneralTransform)new TranslateTransform(offsetLeft, offsetTop)
			}
		};
	}

	public void SetOffsets(double left, double top)
	{
		offsetLeft = left;
		offsetTop = top;
		UpdateLocation();
	}

	protected override Size MeasureOverride(Size constraint)
	{
		child.Measure(constraint);
		return child.DesiredSize;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		child.Arrange(new Rect(finalSize));
		return finalSize;
	}

	protected override Visual GetVisualChild(int index)
	{
		return child;
	}

	private void UpdateLocation()
	{
		if (Parent is AdornerLayer adornerLayer)
		{
			adornerLayer.Update(AdornedElement);
		}
	}
}
