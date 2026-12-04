using System.Collections.Generic;
using System.Windows;

namespace VMControls.RenderInterface;

public interface IPolyline : IShape, IShapeBase
{
	List<Point> PolylinePointList { get; }
}
