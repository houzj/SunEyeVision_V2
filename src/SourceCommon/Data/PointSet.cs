using System.Collections.Generic;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data.ShapeDefine;

public class PointSet : Shape, IPointSet, IShape, IShapeBase
{
	public List<System.Windows.Point> Points { get; } = new List<System.Windows.Point>();

	public int PointNum => Points.Count;

	public List<System.Windows.Point> PointList => Points;
}
