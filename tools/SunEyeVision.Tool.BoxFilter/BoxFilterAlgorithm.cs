using System;
using System.Collections.Generic;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.BoxFilter;

/// <summary>Box 过滤参数（原厂 IMVSBoxFilterModuleAlgorithm.xml）。</summary>
internal sealed class BoxFilterOptions
{
	/// <summary>最小目标重叠率：Box 内 255 像素数 / Box 区域像素数（默认 0.5）。</summary>
	public double MinOverlap = 0.5;
}

/// <summary>单个 Box（像素口径，角度按图像坐标系顺时针为正）。</summary>
internal sealed class BoxFilterBox
{
	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double Angle;

	public double Overlap;
}

/// <summary>
/// Box 过滤算法（原厂拆分组合/Box过滤）。
///
/// 证据：帮助 GUID-3CB3ACB0-C44A-490D-8F15-7B3E72CCBBC8
/// （「目标重叠率即每个 Box 区域中像素为 255 的区域与整个 Box 区域的比值」），
/// IMVSBoxFilterModuleAlgorithm.xml（MinOverlap 默认 0.5）。
/// Box 区域像素数按图像范围内的整数像素中心统计，与 255 像素数同口径，保证比值 ≤1。
/// </summary>
internal static class BoxFilterAlgorithm
{
	public const byte WhiteValue = 255;

	public static List<BoxFilterBox> Run(ImageData mask, IReadOnlyList<BoxFilterBox> boxes, BoxFilterOptions options, out List<int> keepIndices)
	{
		if (mask == null || mask.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(mask));
		}
		if (boxes == null)
		{
			throw new ArgumentNullException(nameof(boxes));
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}

		List<BoxFilterBox> kept = new List<BoxFilterBox>();
		keepIndices = new List<int>();
		for (int i = 0; i < boxes.Count; i++)
		{
			BoxFilterBox box = boxes[i];
			double total = 0.0;
			double white = 0.0;
			CountBoxPixels(mask, box, ref total, ref white);
			box.Overlap = total <= 0.0 ? 0.0 : white / total;
			if (box.Overlap >= options.MinOverlap)
			{
				kept.Add(box);
				keepIndices.Add(i);
			}
		}
		return kept;
	}

	private static void CountBoxPixels(ImageData mask, BoxFilterBox box, ref double total, ref double white)
	{
		double halfWidth = Math.Abs(box.Width) / 2.0;
		double halfHeight = Math.Abs(box.Height) / 2.0;
		if (halfWidth <= 0.0 || halfHeight <= 0.0)
		{
			return;
		}

		double radians = box.Angle * Math.PI / 180.0;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);
		double radiusX = Math.Abs(halfWidth * cos) + Math.Abs(halfHeight * sin);
		double radiusY = Math.Abs(halfWidth * sin) + Math.Abs(halfHeight * cos);

		int minX = Math.Max(0, (int)Math.Floor(box.CenterX - radiusX));
		int maxX = Math.Min(mask.Width - 1, (int)Math.Ceiling(box.CenterX + radiusX));
		int minY = Math.Max(0, (int)Math.Floor(box.CenterY - radiusY));
		int maxY = Math.Min(mask.Height - 1, (int)Math.Ceiling(box.CenterY + radiusY));

		for (int y = minY; y <= maxY; y++)
		{
			for (int x = minX; x <= maxX; x++)
			{
				double dx = x - box.CenterX;
				double dy = y - box.CenterY;
				double along = dx * cos + dy * sin;
				double across = -dx * sin + dy * cos;
				// 半开区间取样：轴对齐且整数对齐的 Box，像素数恰好等于 宽×高，比值不会因边界重复计数超过 1。
				if (along < -halfWidth || along >= halfWidth || across < -halfHeight || across >= halfHeight)
				{
					continue;
				}
				total += 1.0;
				if (mask.ImageBuffer[y * mask.Width + x] >= WhiteValue)
				{
					white += 1.0;
				}
			}
		}
	}
}
