using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface ICircle : IShape, IShapeBase
{
	Point CenterPoint { get; }

	double Radius { get; }
}
