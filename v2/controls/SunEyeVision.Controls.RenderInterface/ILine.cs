using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface ILine : IShape, IShapeBase
{
	Point StartPoint { get; }

	Point EndPoint { get; }

	bool IsThroughLine { get; }
}
