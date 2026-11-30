using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public static class ROIExtension
{
	public static void CopyValue(this IROI target, IROI source)
	{
		if (target.GetType() != source.GetType())
		{
			return;
		}
		if (target is RectROIModel rectROIModel)
		{
			RectROIModel rectROIModel2 = source as RectROIModel;
			rectROIModel.CenterX = rectROIModel2.CenterX;
			rectROIModel.CenterY = rectROIModel2.CenterY;
			rectROIModel.Height = rectROIModel2.Height;
			rectROIModel.Width = rectROIModel2.Width;
			rectROIModel.Angle = rectROIModel2.Angle;
		}
		else if (target is PolygonROIModel polygonROIModel)
		{
			PolygonROIModel polygonROIModel2 = source as PolygonROIModel;
			for (int i = 0; i < polygonROIModel.PolygonPoints.Count; i++)
			{
				Point point = polygonROIModel.PolygonPoints[i];
				Point point2 = polygonROIModel2.PolygonPoints[i];
				point.X = point2.X;
				point.Y = point2.Y;
			}
		}
		else if (target is CircleROIModel circleROIModel)
		{
			CircleROIModel circleROIModel2 = source as CircleROIModel;
			circleROIModel.CenterX = circleROIModel2.CenterX;
			circleROIModel.CenterY = circleROIModel2.CenterY;
			circleROIModel.MinRadius = circleROIModel2.MinRadius;
			circleROIModel.Radius = circleROIModel2.Radius;
		}
		else if (target is EllipseROIModel ellipseROIModel)
		{
			EllipseROIModel ellipseROIModel2 = source as EllipseROIModel;
			ellipseROIModel.CenterX = ellipseROIModel2.CenterX;
			ellipseROIModel.CenterY = ellipseROIModel2.CenterY;
			ellipseROIModel.RadiusX = ellipseROIModel2.RadiusX;
			ellipseROIModel.RadiusY = ellipseROIModel2.RadiusY;
		}
	}
}
