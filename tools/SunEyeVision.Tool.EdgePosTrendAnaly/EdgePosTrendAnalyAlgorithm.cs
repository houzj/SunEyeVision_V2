using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.EdgePosTrendAnaly;

/// <summary>趋势分析运行参数（键与 IMVSEdgePosTrendAnalyModuAlgorithm.xml 一致）。</summary>
internal sealed class EdgePosTrendOptions
{
	/// <summary>1 最强 / 2 第一条 / 3 最后一条（FindModeEnum）。</summary>
	public int FindMode;

	/// <summary>1 从黑到白 / 2 从白到黑 / 3 任意（EdgePolarityEnum）。</summary>
	public int EdgePolarity;

	public int HalfKernelSize;

	public int EdgeStrength;

	public int CaliperCount;

	/// <summary>1 从上到下 / 2 从左到右（DetechOrientEnum）。</summary>
	public int DetechOrient;

	public int ProjectionLength;

	public int DistLow;

	public bool DistHighIsAutoEnable;

	public int DistHigh;
}

/// <summary>像素坐标下的检测区域（矩形，可带角度；角度按图像坐标顺时针为正）。</summary>
internal readonly struct RoiRectPixels
{
	public RoiRectPixels(double centerX, double centerY, double width, double height, double angleDegrees)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDegrees = angleDegrees;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double Width { get; }

	public double Height { get; }

	public double AngleDegrees { get; }
}

/// <summary>结果点（像素坐标）。</summary>
internal readonly struct EdgePoint
{
	public EdgePoint(float x, float y)
	{
		X = x;
		Y = y;
	}

	public float X { get; }

	public float Y { get; }
}

/// <summary>一次趋势分析的完整结果（字段与原厂 EdgePosTrendAnalyResult 对齐）。</summary>
internal sealed class EdgePosTrendOutcome
{
	/// <summary>逐卡尺边缘点（未找到时为 0,0，与查找状态 0 对应）。</summary>
	public List<EdgePoint> EdgePoints { get; } = new();

	public List<float> Scores { get; } = new();

	public List<int> Polarities { get; } = new();

	public List<float> Distances { get; } = new();

	public List<int> SearchStatus { get; } = new();

	public int EdgePointNum { get; set; }

	public int EdgePosDetectCount { get; set; }

	public float EdgePosMinDistance { get; set; }

	public float EdgePosMaxDistance { get; set; }

	public float EdgePosAverageDistance { get; set; }

	public EdgePoint MinDistPoint { get; set; }

	public EdgePoint MaxDistPoint { get; set; }

	public int SelEdgePosCount { get; set; }

	public float SelEdgePosMinDistance { get; set; }

	public float SelEdgePosMaxDistance { get; set; }

	public float SelEdgePosAverageDistance { get; set; }

	public int CaliperCount { get; set; }
}

/// <summary>
/// 边缘位置趋势分析（原厂 DefectDetection/IMVSEdgePosTrendAnalyModu）。
///
/// 行为依据（原厂帮助 Applications/Help/CH/GUID-D4EF98A4-3663-4FD5-9A25-6EBA822EB9EB.html）：
/// 在 ROI 内按卡尺数量分布卡尺，每个卡尺取一个边缘点，统计所有边缘点到「ROI 某边」的距离
/// （最大/最小/平均及对应点）；再按距离阈值筛选出目标点集并统计其最大/最小/平均距离。
/// 边缘查找方向随 ROI 角度旋转（FromTop: ROI 角 0° 时向下扫描）。
/// 距离阈值规则（帮助原文）：低阈值 &lt; 高阈值时取「≥低 且 ≤高」；低阈值 ≥ 高阈值时取「&gt;低 或 &lt;高」。
///
/// 未取证（按语义实现，需实机对照）：
/// - 卡尺在 ROI 内的分布位置（本实现按 (i+0.5)/N 等分，未见原件公式）；
/// - EdgePointNum 与 EdgePosDetectCount 的区分（本实现：前者=输出槽位数=卡尺数，后者=实际找到边缘的卡尺数）；
/// - 高阈值使能的自适应高阈值公式（未公开，模块层对该开关显式抛 NotSupportedException）；
/// - 模块状态 NG/OK 判据未公开，由执行引擎统一上报。
/// </summary>
internal static class EdgePosTrendAnalyAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	public static HObject ToHImage(ImageData image)
	{
		GCHandle handle = GCHandle.Alloc(image.ImageBuffer, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject himage, "byte", image.Width, image.Height, handle.AddrOfPinnedObject());
			return himage;
		}
		finally
		{
			handle.Free();
		}
	}

	public static EdgePosTrendOutcome Run(ImageData image, RoiRectPixels roi, EdgePosTrendOptions options)
	{
		if (image?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"边缘位置趋势分析当前只迁移了 Mono8 输入（输入像素格式 {image.DetailedPixelFormat}）");
		}
		if (roi.Width <= 0 || roi.Height <= 0)
		{
			throw new InvalidOperationException($"边缘位置趋势分析的检测区域尺寸无效：{roi.Width}×{roi.Height}");
		}
		if (options.DetechOrient != 1 && options.DetechOrient != 2)
		{
			throw new InvalidOperationException($"边缘查找方向取值无效：{options.DetechOrient}");
		}
		if (options.FindMode != 1 && options.FindMode != 2 && options.FindMode != 3)
		{
			throw new InvalidOperationException($"边缘类型取值无效：{options.FindMode}");
		}
		int caliperCount = Math.Clamp(options.CaliperCount, 1, 1000);
		double caliperWidth = Math.Clamp(options.ProjectionLength, 1, 500);
		bool topToBottom = options.DetechOrient == 1;
		string transition = options.EdgePolarity switch
		{
			1 => "positive",
			2 => "negative",
			3 => "all",
			_ => throw new InvalidOperationException($"边缘极性取值无效：{options.EdgePolarity}")
		};

		double radians = roi.AngleDegrees * Math.PI / 180d;
		double ux = Math.Cos(radians);
		double uy = Math.Sin(radians);
		double vx = -Math.Sin(radians);
		double vy = Math.Cos(radians);
		// 分布轴 = 卡尺排布方向；扫描轴 = 卡尺搜索方向（同时是距离基准方向）。
		double normX = topToBottom ? ux : vx;
		double normY = topToBottom ? uy : vy;
		double dirX = topToBottom ? vx : ux;
		double dirY = topToBottom ? vy : uy;
		double span = topToBottom ? roi.Width : roi.Height;
		double scanLength = topToBottom ? roi.Height : roi.Width;
		if (!(span > 0) || !(scanLength > 0))
		{
			throw new InvalidOperationException("边缘位置趋势分析的卡尺分布轴或扫描轴长度为 0，请检查 ROI。");
		}
		// 距离基准：扫描起点所在的 ROI 边（从上到下 → 上边；从左到右 → 左边）。
		double baseX = roi.CenterX - dirX * scanLength / 2d;
		double baseY = roi.CenterY - dirY * scanLength / 2d;
		double phi = Math.Atan2(dirY, dirX);
		double halfLength = Math.Max(0.5, scanLength / 2d);
		double halfWidth = Math.Max(0.5, caliperWidth / 2d);
		double sigma = Math.Max(0.4, options.HalfKernelSize / 2d);
		sigma = Math.Min(sigma, Math.Max(0.4, (scanLength - 1) / 6d));
		double threshold = Math.Max(1, options.EdgeStrength);

		var outcome = new EdgePosTrendOutcome { CaliperCount = caliperCount };
		List<double> distances = new List<double>(caliperCount);
		List<(double X, double Y)> foundPoints = new List<(double, double)>(caliperCount);
		using HObject himage = ToHImage(image);
		for (int index = 0; index < caliperCount; index++)
		{
			double offset = (index + 0.5) / caliperCount * span;
			double centerX = roi.CenterX + normX * (offset - span / 2d);
			double centerY = roi.CenterY + normY * (offset - span / 2d);
			HOperatorSet.GenMeasureRectangle2(centerY, centerX, phi, halfLength, halfWidth,
				image.Width, image.Height, "bilinear", out HTuple measure);
			try
			{
				HOperatorSet.MeasurePos(himage, measure, sigma, threshold, transition, "all",
					out HTuple rows, out HTuple columns, out HTuple amplitudes, out HTuple profileDistances);
				int count;
				double[] rowArray;
				double[] columnArray;
				double[] amplitudeArray;
				try
				{
					count = rows.Length;
					// 空 HTuple 的 DArr 会抛 HTupleAccessException，无边缘时按 0 条处理。
					if (count == 0)
					{
						rowArray = Array.Empty<double>();
						columnArray = Array.Empty<double>();
						amplitudeArray = Array.Empty<double>();
					}
					else
					{
						rowArray = rows.DArr;
						columnArray = columns.DArr;
						amplitudeArray = amplitudes.DArr;
					}
				}
				finally
				{
					rows.Dispose();
					columns.Dispose();
					amplitudes.Dispose();
					profileDistances.Dispose();
				}
				if (count == 0)
				{
					outcome.EdgePoints.Add(new EdgePoint(0, 0));
					outcome.Scores.Add(0f);
					outcome.Polarities.Add(0);
					outcome.Distances.Add(0f);
					outcome.SearchStatus.Add(0);
					continue;
				}
				int pick = 0;
				double pickDistance = (columnArray[0] - baseX) * dirX + (rowArray[0] - baseY) * dirY;
				for (int at = 1; at < count; at++)
				{
					double distance = (columnArray[at] - baseX) * dirX + (rowArray[at] - baseY) * dirY;
					if (options.FindMode == 1)
					{
						if (amplitudeArray[at] > amplitudeArray[pick])
						{
							pick = at;
							pickDistance = distance;
						}
					}
					else if (options.FindMode == 2)
					{
						if (distance < pickDistance)
						{
							pick = at;
							pickDistance = distance;
						}
					}
					else if (distance > pickDistance)
					{
						pick = at;
						pickDistance = distance;
					}
				}
				double edgeX = columnArray[pick];
				double edgeY = rowArray[pick];
				outcome.EdgePoints.Add(new EdgePoint((float)edgeX, (float)edgeY));
				outcome.Scores.Add((float)amplitudeArray[pick]);
				outcome.Polarities.Add(ResolvePolarity(image, edgeX, edgeY, dirX, dirY, options.EdgePolarity));
				outcome.Distances.Add((float)pickDistance);
				outcome.SearchStatus.Add(1);
				distances.Add(pickDistance);
				foundPoints.Add((edgeX, edgeY));
			}
			finally
			{
				HOperatorSet.CloseMeasure(measure);
				measure.Dispose();
			}
		}

		outcome.EdgePointNum = caliperCount;
		outcome.EdgePosDetectCount = distances.Count;
		if (distances.Count > 0)
		{
			ComputeStats(distances, foundPoints, out double min, out double max, out double average,
				out double minX, out double minY, out double maxX, out double maxY);
			outcome.EdgePosMinDistance = (float)min;
			outcome.EdgePosMaxDistance = (float)max;
			outcome.EdgePosAverageDistance = (float)average;
			outcome.MinDistPoint = new EdgePoint((float)minX, (float)minY);
			outcome.MaxDistPoint = new EdgePoint((float)maxX, (float)maxY);

			var selected = new List<double>(distances.Count);
			foreach (double distance in distances)
			{
				bool keep = options.DistLow < options.DistHigh
					? distance >= options.DistLow && distance <= options.DistHigh
					: distance > options.DistLow || distance < options.DistHigh;
				if (keep)
				{
					selected.Add(distance);
				}
			}
			outcome.SelEdgePosCount = selected.Count;
			if (selected.Count > 0)
			{
				double sum = 0;
				double selMin = selected[0];
				double selMax = selected[0];
				foreach (double distance in selected)
				{
					sum += distance;
					selMin = Math.Min(selMin, distance);
					selMax = Math.Max(selMax, distance);
				}
				outcome.SelEdgePosMinDistance = (float)selMin;
				outcome.SelEdgePosMaxDistance = (float)selMax;
				outcome.SelEdgePosAverageDistance = (float)(sum / selected.Count);
			}
		}
		return outcome;
	}

	private static void ComputeStats(List<double> distances, List<(double X, double Y)> points,
		out double min, out double max, out double average,
		out double minX, out double minY, out double maxX, out double maxY)
	{
		min = distances[0];
		max = distances[0];
		minX = points[0].X;
		minY = points[0].Y;
		maxX = points[0].X;
		maxY = points[0].Y;
		double sum = 0;
		for (int index = 0; index < distances.Count; index++)
		{
			double distance = distances[index];
			sum += distance;
			if (distance < min)
			{
				min = distance;
				minX = points[index].X;
				minY = points[index].Y;
			}
			if (distance > max)
			{
				max = distance;
				maxX = points[index].X;
				maxY = points[index].Y;
			}
		}
		average = sum / distances.Count;
	}

	/// <summary>
	/// 边缘极性：指定极性时直接取参数值；任意极性时按扫描方向上的灰度变化判定
	/// （沿扫描方向灰度升高 = 从黑到白 1，降低 = 从白到黑 2）。
	/// </summary>
	private static int ResolvePolarity(ImageData image, double x, double y, double dirX, double dirY, int requested)
	{
		if (requested == 1 || requested == 2)
		{
			return requested;
		}
		byte ahead = Sample(image, x + dirX, y + dirY);
		byte behind = Sample(image, x - dirX, y - dirY);
		return ahead >= behind ? 1 : 2;
	}

	private static byte Sample(ImageData image, double x, double y)
	{
		int column = (int)Math.Round(x);
		int row = (int)Math.Round(y);
		column = Math.Clamp(column, 0, image.Width - 1);
		row = Math.Clamp(row, 0, image.Height - 1);
		return image.ImageBuffer[row * image.Width + column];
	}
}
