using System.Collections.Generic;
using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IPointSet : IShape, IShapeBase
{
	int PointNum { get; }

	List<Point> PointList { get; }
}
