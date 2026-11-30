using System.Windows;

namespace VMControls.RenderInterface;

public interface ILine : IShape, IShapeBase
{
	Point StartPoint { get; }

	Point EndPoint { get; }

	bool IsThroughLine { get; }
}
