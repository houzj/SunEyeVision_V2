using System.Collections.Generic;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data.ShapeDefine;

public class Path : Shape, IPoint, IShape, IShapeBase
{
	System.Windows.Point IPoint.Point => new System.Windows.Point(CenterX, CenterY);

	public static ArrowPath GetArrowPath(List<object> paths)
	{
		if (paths == null || paths.Count < 2)
		{
			return null;
		}
		ArrowPath arrowPath = new ArrowPath();
		arrowPath.Color = (paths[0] as Path).Color;
		arrowPath.StrokeThickness = (paths[0] as Path).StrokeThickness;
		arrowPath.Opacity = (paths[0] as Path).Opacity;
		for (int i = 0; i < paths.Count; i++)
		{
			Path path = paths[i] as Path;
			arrowPath.Points.Add(new System.Windows.Point(path.CenterX, path.CenterY));
		}
		return arrowPath;
	}
}
