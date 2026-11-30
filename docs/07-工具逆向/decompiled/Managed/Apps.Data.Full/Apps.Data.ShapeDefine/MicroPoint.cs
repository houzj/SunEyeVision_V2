using System.Windows;
using VMControls.RenderInterface;

namespace Apps.Data.ShapeDefine;

public class MicroPoint : Shape, IMicroPoint, IShape, IShapeBase
{
	System.Windows.Point IMicroPoint.Point => new System.Windows.Point(CenterX, CenterY);
}
