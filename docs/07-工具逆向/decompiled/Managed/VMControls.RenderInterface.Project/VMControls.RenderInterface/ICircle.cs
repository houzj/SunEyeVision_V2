using System.Windows;

namespace VMControls.RenderInterface;

public interface ICircle : IShape, IShapeBase
{
	Point CenterPoint { get; }

	double Radius { get; }
}
