using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IMicroPoint : IShape, IShapeBase
{
	Point Point { get; }
}
