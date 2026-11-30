using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface IPoint : IShape, IShapeBase
{
	Point Point { get; }
}
