using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface ILine : IShape, IShapeBase
{
	Point StartPoint { get; }

	Point EndPoint { get; }

	bool IsThroughLine { get; }
}
