using System.Collections.Generic;
using System.Windows;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.Data.ShapeDefine;

public class ArrowPath : Shape, IArrowPath, IShape, IShapeBase
{
	public List<System.Windows.Point> Points { get; } = new List<System.Windows.Point>();
}
