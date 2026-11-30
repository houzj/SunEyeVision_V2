using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.Shape;

public class PolygonShape : ShapeControlBase
{
	private const int MIN_POINT_COUNT = 3;

	private PolyLineSegment polyLineSegment = new PolyLineSegment();

	private PathFigure figure = new PathFigure
	{
		IsClosed = true
	};

	public static ShapeControlBase GetPolygonShape(IPolygon polygon, int ImageSourceWidth, int ImageSourceHeight, double ControlToImageRadio, double ThicknessScale)
	{
		if (ImageSourceWidth == 0 || ImageSourceHeight == 0)
		{
			return null;
		}
		List<Point> points = polygon.Points;
		if (points == null || points.Count < 3)
		{
			return null;
		}
		PolygonShape polygonShape = new PolygonShape();
		List<Point> list = points.Select((Point p) => new Point((p.X + 0.5) * ControlToImageRadio, (p.Y + 0.5) * ControlToImageRadio)).ToList();
		polygonShape.figure.StartPoint = list[0];
		polygonShape.polyLineSegment.Points = new PointCollection(list);
		polygonShape.Stroke = DrawShapeHelper.GetBrushByString(polygon.Stroke);
		polygonShape.ToolTip = new ToolTip
		{
			Content = polygon.ToolTip,
			StaysOpen = true
		};
		polygonShape.Opacity = polygon.Opacity;
		polygonShape.Fill = DrawShapeHelper.GetBrushByString(polygon.Fill);
		polygonShape.IsHitTestVisible = !string.IsNullOrEmpty(polygon.ToolTip);
		polygonShape.StrokeThickness = polygon.StrokeThickness / ThicknessScale;
		polygonShape.BaseStrokeThickness = polygon.StrokeThickness;
		return polygonShape;
	}

	static PolygonShape()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PolygonShape), new FrameworkPropertyMetadata(typeof(PolygonShape)));
	}

	public PolygonShape()
	{
		PathGeometry pathGeometry = new PathGeometry();
		figure.Segments.Add(polyLineSegment);
		pathGeometry.Figures.Add(figure);
		geometry.AddGeometry(pathGeometry);
	}
}
