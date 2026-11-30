using System.Windows;

namespace VMControls.RenderInterface;

public interface IMicroPoint : IShape, IShapeBase
{
	Point Point { get; }
}
