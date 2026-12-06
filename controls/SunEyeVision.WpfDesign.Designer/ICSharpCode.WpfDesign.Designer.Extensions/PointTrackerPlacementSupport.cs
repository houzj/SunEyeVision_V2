using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Adorners;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

public class PointTrackerPlacementSupport : AdornerPlacement
{
	private Shape shape;

	private PlacementAlignment alignment;

	public int Index { get; set; }

	public PointTrackerPlacementSupport(Shape s, PlacementAlignment align, int index)
	{
		shape = s;
		alignment = align;
		Index = index;
	}

	/// <summary>
	/// Arranges the adorner element on the specified adorner panel.
	/// </summary>
	public override void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize)
	{
		Point point = new Point(0.0, 0.0);
		if (shape is Line)
		{
			Line line = shape as Line;
			double x;
			double y;
			if (alignment == PlacementAlignment.BottomRight)
			{
				x = line.X2;
				y = line.Y2;
			}
			else
			{
				x = line.X1;
				y = line.Y1;
			}
			point = new Point(x, y);
		}
		else if (shape is Polygon)
		{
			Polygon polygon = shape as Polygon;
			point = polygon.Points[Index];
		}
		else if (shape is Polyline)
		{
			Polyline polyline = shape as Polyline;
			point = polyline.Points[Index];
		}
		Transform transform = shape.RenderedGeometry.Transform;
		if (transform != null)
		{
			point = transform.Transform(point);
		}
		adorner.Arrange(new Rect(point.X - 3.5, point.Y - 3.5, 7.0, 7.0));
	}
}
