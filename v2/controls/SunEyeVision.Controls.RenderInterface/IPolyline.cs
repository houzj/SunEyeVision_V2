using System.Collections.Generic;
using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IPolyline : IShape, IShapeBase
{
	List<Point> PolylinePointList { get; }
}
