using System.Windows;

namespace VMControls.RenderInterface;

public interface IRectangle : IShape, IShapeBase
{
	Point CenterPoint { get; }

	double Width { get; }

	double Height { get; }

	double Angle { get; }

	double SkewAngleX { get; }

	double SkewAngleY { get; }
}
