using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface IMicroPoint : IShape, IShapeBase
{
	Point Point { get; }
}
