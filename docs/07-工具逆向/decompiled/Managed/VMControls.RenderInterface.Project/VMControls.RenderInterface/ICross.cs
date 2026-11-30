using System.Windows;

namespace VMControls.RenderInterface;

public interface ICross : IShape, IShapeBase
{
	Point CenterPoint { get; }
}
