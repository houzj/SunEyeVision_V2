using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface ICross : IShape, IShapeBase
{
	Point CenterPoint { get; }
}
