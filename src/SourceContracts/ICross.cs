using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface ICross : IShape, IShapeBase
{
	Point CenterPoint { get; }
}
