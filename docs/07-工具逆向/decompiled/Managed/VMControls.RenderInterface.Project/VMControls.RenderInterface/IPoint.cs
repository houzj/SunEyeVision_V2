using System.Windows;

namespace VMControls.RenderInterface;

public interface IPoint : IShape, IShapeBase
{
	Point Point { get; }
}
