using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IPoint : IShape, IShapeBase
{
	Point Point { get; }
}
