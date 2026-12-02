using System.Windows;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.Data.ShapeDefine;

public class Point : Shape, IPoint, IShape, IShapeBase, IIndex
{
	private int index = -1;

	System.Windows.Point IPoint.Point => new System.Windows.Point(CenterX, CenterY);

	int IIndex.Index
	{
		get
		{
			return index;
		}
		set
		{
			index = value;
		}
	}
}
