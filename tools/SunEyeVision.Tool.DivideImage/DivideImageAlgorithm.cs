using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.DivideImage;

/// <summary>输入/输出 Box（像素中心 / 像素宽高 / 角度，角度按原厂口径顺时针为正）。</summary>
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
}

/// <summary>
/// 划片拆分（原厂 SplitCombination/IMVSDivideImageModu）。
///
/// 原厂行为见帮助 Applications/Help/CH/GUID-01A37414-3B5F-4C2B-86EF-5BF1689E104D.html：
/// 检测区域长度 L、单个划片长度 S、划片数量 M、重叠率 F（相邻划片重叠部分 / 检测区域长度 L）
/// 满足 S*M-(M-1)*F*L = L；最左/最右划片的重叠区在靠近中心侧，靠边侧无重叠。
/// 由此 S = L*(1+(M-1)*F)/M，相邻划片步进 = S - F*L。
/// 参数键与原厂声明一致：NumX（1~50）、NumY（1~50）、OverlaprateX / OverlaprateY（0~100，按百分比换算 F）。
/// 输出按行优先（Y 外层、X 内层）逐个发布分片矩形，与原厂“分片矩形”多值端口一致。
/// </summary>
internal static class DivideImageAlgorithm
{
	public static List<Box> Divide(Box roi, int numX, int numY, double overlapXPercent, double overlapYPercent)
	{
		if (numX < 1 || numY < 1)
		{
			throw new InvalidOperationException($"划片拆分的划片数非法：{numX} x {numY}");
		}
		if (roi.Width <= 0 || roi.Height <= 0)
		{
			throw new InvalidOperationException($"划片拆分检测区域尺寸非法：{roi.Width} x {roi.Height}");
		}

		double fx = overlapXPercent / 100.0;
		double fy = overlapYPercent / 100.0;
		double sliceWidth = roi.Width * (1 + (numX - 1) * fx) / numX;
		double sliceHeight = roi.Height * (1 + (numY - 1) * fy) / numY;
		double stepX = sliceWidth - fx * roi.Width;
		double stepY = sliceHeight - fy * roi.Height;

		double radians = roi.AngleDeg * Math.PI / 180.0;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);

		List<Box> slices = new List<Box>(numX * numY);
		for (int iy = 0; iy < numY; iy++)
		{
			double v = -roi.Height / 2 + sliceHeight / 2 + iy * stepY;
			for (int ix = 0; ix < numX; ix++)
			{
				double u = -roi.Width / 2 + sliceWidth / 2 + ix * stepX;
				double centerX = roi.CenterX + cos * u - sin * v;
				double centerY = roi.CenterY + sin * u + cos * v;
				slices.Add(new Box(centerX, centerY, sliceWidth, sliceHeight, roi.AngleDeg));
			}
		}
		return slices;
	}
}
