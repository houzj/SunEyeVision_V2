using System.Collections.Generic;
using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface IPointSet : IShape, IShapeBase
{
	int PointNum { get; }

	List<Point> PointList { get; }
}
