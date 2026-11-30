using System.Collections.Generic;
using System.Windows;

namespace VMControls.RenderInterface;

public interface IPointSet : IShape, IShapeBase
{
	int PointNum { get; }

	List<Point> PointList { get; }
}
