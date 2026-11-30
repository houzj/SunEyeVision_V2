using System.Windows;

namespace VMControls.RenderInterface;

public interface IAnnularSector : IShape, IShapeBase
{
	Point CenterPoint { get; }

	double OuterRadius { get; }

	double InnerRadius { get; }

	double StartAngle { get; }

	double AngleRange { get; }
}
