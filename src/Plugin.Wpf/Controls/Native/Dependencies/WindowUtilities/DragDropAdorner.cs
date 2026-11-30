using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern;

public class DragDropAdorner : Adorner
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

	public DragDropAdorner(UIElement adornedElement, Size size, Brush brush)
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

	public DragDropAdorner(UIElement adornedElement, FrameworkElement DragObj, Rect region, Brush brush)
		: base(adornedElement)
	{
		child = new Rectangle
		{
			Clip = new RectangleGeometry(new Rect(0.0 - region.X, 0.0 - region.Y, region.Width, region.Height)),
			Margin = new Thickness(region.X, region.Y, 0.0, 0.0),
			Fill = brush,
			Width = region.Width,
			Height = region.Height,
			IsHitTestVisible = false
		};
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		if (transform != null)
		{
			GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
			transform = base.GetDesiredTransform(transform);
			string[] array = transform.ToString().Split(',');
			double num = 1.0;
			double num2 = 1.0;
			if (array.Length > 4)
			{
				num = double.Parse(array[0]);
				num2 = double.Parse(array[3]);
			}
			generalTransformGroup.Children.Add(transform);
			generalTransformGroup.Children.Add(new TranslateTransform(offsetLeft * num, offsetTop * num2));
			return generalTransformGroup;
		}
		return null;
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
