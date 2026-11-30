using System.Collections.Generic;
using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface IArrowPath : IShape, IShapeBase
{
	List<Point> Points { get; }
}
