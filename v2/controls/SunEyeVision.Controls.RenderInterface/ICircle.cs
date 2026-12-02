using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface ICircle : IShape, IShapeBase
{
	Point CenterPoint { get; }

	double Radius { get; }
}
