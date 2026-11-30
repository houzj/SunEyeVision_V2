using System.Collections.Generic;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data.ShapeDefine;

public class ArrowPath : Shape, IArrowPath, IShape, IShapeBase
{
	public List<System.Windows.Point> Points { get; } = new List<System.Windows.Point>();
}
