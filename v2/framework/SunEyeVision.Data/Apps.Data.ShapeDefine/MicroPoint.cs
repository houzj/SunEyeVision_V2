using System.Windows;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.Data.ShapeDefine;

public class MicroPoint : Shape, IMicroPoint, IShape, IShapeBase
{
	System.Windows.Point IMicroPoint.Point => new System.Windows.Point(CenterX, CenterY);
}
