using System.Collections.Generic;
using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface IPolygon : IShape, IShapeBase
{
	List<Point> Points { get; }
}
