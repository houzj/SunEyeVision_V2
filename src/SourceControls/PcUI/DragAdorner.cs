using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SunEyeVision.SourceCommon.PcUI.DragDropControl;

public class DragAdorner : Adorner
{
	private Rectangle child = null;

	private double offsetLeft = 0.0;

	private double offsetTop = 0.0;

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
		GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
		generalTransformGroup.Children.Add(base.GetDesiredTransform(transform));
		generalTransformGroup.Children.Add(new TranslateTransform(offsetLeft, offsetTop));
		return generalTransformGroup;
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
