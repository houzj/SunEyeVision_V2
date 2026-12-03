using System.Collections.Generic;
using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IPolygon : IShape, IShapeBase
{
	List<Point> Points { get; }
}
