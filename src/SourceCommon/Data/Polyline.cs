using System.Collections.Generic;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data.ShapeDefine;

public class Polyline : Shape, IPolyline, IShape, IShapeBase
{
	public List<System.Windows.Point> PolylinePoints { get; } = new List<System.Windows.Point>();

	public int PolylinePointNum => PolylinePoints.Count;

	public List<System.Windows.Point> PolylinePointList => PolylinePoints;

	public static Polyline GetPolyline(List<object> polylines)
	{
		if (polylines == null || polylines.Count < 2)
		{
			return null;
		}
		Polyline polyline = new Polyline();
		polyline.Color = (polylines[0] as Polyline).Color;
		polyline.StrokeThickness = (polylines[0] as Polyline).StrokeThickness;
		polyline.Opacity = (polylines[0] as Polyline).Opacity;
		for (int i = 0; i < polylines.Count; i++)
		{
			Polyline polyline2 = polylines[i] as Polyline;
			polyline.PolylinePointList.Add(new System.Windows.Point(polyline2.CenterX, polyline2.CenterY));
		}
		return polyline;
	}
}
