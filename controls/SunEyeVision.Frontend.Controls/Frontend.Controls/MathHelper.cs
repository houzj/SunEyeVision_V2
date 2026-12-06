using System;
using System.Windows;

namespace SunEyeVision.Frontend.Controls;

public static class MathHelper
{
	public static Point[] GetLine(double startX, double startY, double angle, double distance)
	{
		Point point = new Point(startX, startY);
		return new Point[2]
		{
			point,
			point.GetEndPoint(angle, distance)
		};
	}

	public static Point GetEndPoint(this Point start, double angle, double distance)
	{
		double d = angle * Math.PI / 180.0;
		double d2 = (90.0 - angle) * Math.PI / 180.0;
		double num = distance * (double)(float)Math.Cos(d);
		double num2 = distance * (double)(float)Math.Cos(d2);
		return new Point(start.X + num, start.Y + num2);
	}
}
