using System.Collections.Generic;
using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface IPolyline : IShape, IShapeBase
{
	List<Point> PolylinePointList { get; }
}
