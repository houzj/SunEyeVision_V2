using System.Collections.Generic;
using System.Windows;
using VMControls.RenderInterface;

namespace Apps.Data.ShapeDefine;

public class ArrowPath : Shape, IArrowPath, IShape, IShapeBase
{
	public List<System.Windows.Point> Points { get; } = new List<System.Windows.Point>();
}
