using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.BoxOverlapCalculation;

/// <summary>输入 Box（像素中心 / 像素宽高 / 角度，角度按原厂口径顺时针为正）。</summary>
internal readonly struct Box
{
	public Box(double centerX, double centerY, double width, double height, double angleDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDeg = angleDeg;
	}

	public double CenterX { get; }
	public double CenterY { get; }
	public double Width { get; }
	public double Height { get; }
	public double AngleDeg { get; }

	public double Area => Width * Height;

	public List<Point2> Corners()
	{
		double radians = AngleDeg * Math.PI / 180.0;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);
		double halfW = Width / 2.0;
		double halfH = Height / 2.0;
		List<Point2> corners = new List<Point2>(4);
		Add(corners, CenterX, CenterY, cos, sin, -halfW, -halfH);
		Add(corners, CenterX, CenterY, cos, sin, halfW, -halfH);
		Add(corners, CenterX, CenterY, cos, sin, halfW, halfH);
		Add(corners, CenterX, CenterY, cos, sin, -halfW, halfH);
		return corners;
	}

	private static void Add(List<Point2> corners, double centerX, double centerY, double cos, double sin, double u, double v)
	{
		corners.Add(new Point2(centerX + cos * u - sin * v, centerY + sin * u + cos * v));
	}
}

internal readonly struct Point2
{
	public Point2(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }
	public double Y { get; }
}

/// <summary>
/// Box 重叠率计算（原厂 SplitCombination/IMVSBoxOverlapCalculationModu）。
///
/// 原厂行为见帮助 Applications/Help/CH/GUID-853E533B-BEDF-4DD9-AF0A-3CB9FEA1E758.html：
/// 先求两个 Box 的交集面积（分子），再求两者中较小 Box 的面积（分母），比值即重叠率，范围 0~1。
/// 实现：两个旋转矩形都按凸多边形处理，用 Sutherland-Hodgman 裁出交集后按鞋带公式求面积；
/// 角度按原厂口径顺时针为正（与检测区域角度定义一致）。
/// </summary>
internal static class BoxOverlapAlgorithm
{
	public static double Compute(Box first, Box second)
	{
		if (first.Width <= 0 || first.Height <= 0 || second.Width <= 0 || second.Height <= 0)
		{
			throw new InvalidOperationException($"Box 重叠率计算的 Box 尺寸非法：{first.Width}x{first.Height} / {second.Width}x{second.Height}");
		}
		List<Point2> subject = second.Corners();
		List<Point2> clip = first.Corners();
		if (SignedArea(clip) < 0)
		{
			clip.Reverse();
		}
		List<Point2> intersection = subject;
		for (int i = 0; i < clip.Count && intersection.Count > 0; i++)
		{
			Point2 from = clip[i];
			Point2 to = clip[(i + 1) % clip.Count];
			intersection = Clip(intersection, from, to);
		}
		double intersectionArea = Math.Abs(SignedArea(intersection));
		double minArea = Math.Min(first.Area, second.Area);
		double rate = intersectionArea / minArea;
		if (rate < 0)
		{
			return 0;
		}
		return rate > 1 ? 1 : rate;
	}

	private static List<Point2> Clip(List<Point2> subject, Point2 from, Point2 to)
	{
		List<Point2> output = new List<Point2>(subject.Count + 2);
		if (subject.Count == 0)
		{
			return output;
		}
		Point2 previous = subject[subject.Count - 1];
		bool previousInside = IsInside(previous, from, to);
		foreach (Point2 current in subject)
		{
			bool currentInside = IsInside(current, from, to);
			if (currentInside)
			{
				if (!previousInside)
				{
					output.Add(Intersect(previous, current, from, to));
				}
				output.Add(current);
			}
			else if (previousInside)
			{
				output.Add(Intersect(previous, current, from, to));
			}
			previous = current;
			previousInside = currentInside;
		}
		return output;
	}

	private static bool IsInside(Point2 point, Point2 from, Point2 to)
	{
		return (to.X - from.X) * (point.Y - from.Y) - (to.Y - from.Y) * (point.X - from.X) >= 0;
	}

	private static Point2 Intersect(Point2 start, Point2 end, Point2 clipFrom, Point2 clipTo)
	{
		double x1 = start.X;
		double y1 = start.Y;
		double x2 = end.X;
		double y2 = end.Y;
		double x3 = clipFrom.X;
		double y3 = clipFrom.Y;
		double x4 = clipTo.X;
		double y4 = clipTo.Y;
		double denominator = (x1 - x2) * (y3 - y4) - (y1 - y2) * (x3 - x4);
		if (Math.Abs(denominator) < 1e-12)
		{
			return end;
		}
		double t = ((x1 - x3) * (y3 - y4) - (y1 - y3) * (x3 - x4)) / denominator;
		return new Point2(x1 + t * (x2 - x1), y1 + t * (y2 - y1));
	}

	private static double SignedArea(List<Point2> polygon)
	{
		double sum = 0;
		for (int i = 0; i < polygon.Count; i++)
		{
			Point2 current = polygon[i];
			Point2 next = polygon[(i + 1) % polygon.Count];
			sum += current.X * next.Y - next.X * current.Y;
		}
		return sum / 2.0;
	}
}
