using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IAnnularSector : IShape, IShapeBase
{
	Point CenterPoint { get; }

	double OuterRadius { get; }

	double InnerRadius { get; }

	double StartAngle { get; }

	double AngleRange { get; }
}
