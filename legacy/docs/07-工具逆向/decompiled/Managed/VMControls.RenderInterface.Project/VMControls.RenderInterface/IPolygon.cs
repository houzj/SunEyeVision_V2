using System.Collections.Generic;
using System.Windows;

namespace VMControls.RenderInterface;

public interface IPolygon : IShape, IShapeBase
{
	List<Point> Points { get; }
}
