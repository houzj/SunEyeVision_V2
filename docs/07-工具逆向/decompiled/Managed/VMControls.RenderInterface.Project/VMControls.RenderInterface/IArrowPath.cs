using System.Collections.Generic;
using System.Windows;

namespace VMControls.RenderInterface;

public interface IArrowPath : IShape, IShapeBase
{
	List<Point> Points { get; }
}
