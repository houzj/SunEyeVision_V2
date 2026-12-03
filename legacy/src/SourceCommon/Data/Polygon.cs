using System;
using System.Collections.Generic;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data.ShapeDefine;

public class Polygon : Shape, IPolygon, IShape, IShapeBase
{
	public int PointNum;

	public Array PointXArray;

	public Array PointYArray;

	public List<System.Windows.Point> PolygonPoints { get; } = new List<System.Windows.Point>();

	List<System.Windows.Point> IPolygon.Points => PolygonPoints;
}
