using System;
using System.Collections.Generic;
using System.IO;
using HalconDotNet;

namespace SunEyeVision.Tool.EdgePairFlawInsp;

/// <summary>训练期参数（原厂 Algorithm.xml 的 Mod* 组，行号见各字段注释）。</summary>
internal sealed class EdgePairFlawTrainOptions
{
	/// <summary>ModEdgePairEdge0Polarity=3:143-145（1 黑到白 / 2 白到黑 / 3 任意）。</summary>
	public int Edge0Polarity = 3;

	/// <summary>ModEdgePairEdge1Polarity=3:146-148。</summary>
	public int Edge1Polarity = 3;

	/// <summary>ModEdgeStrength=25:140-142；范围 [1,255]。</summary>
	public int EdgeStrength = 25;

	/// <summary>ModCaliperHeight=50:131-133；范围 [1,1500]。</summary>
	public int CaliperHeight = 50;

	/// <summary>ModCaliperWidth=5:134-136；范围 [1,500]。</summary>
	public int CaliperWidth = 5;

	/// <summary>ModCaliperDistCourse=5:128-130；范围 [1,1000]（粗略检测胶体边缘时放置卡尺间距）。</summary>
	public int CaliperDistance = 5;

	/// <summary>ModHalfKernelSize=1:158-160；范围 [1,50]。</summary>
	public int HalfKernelSize = 1;

	/// <summary>ModEdgePairFindMode=2:121-123；1 最宽 / 2 最接近 / 3 最强最接近（Cs.xml:15-34）。</summary>
	public int FindMode = 2;

	/// <summary>ModEdgePairIdealWidth=30:137-139；范围 [1,20000]。</summary>
	public double IdealWidth = 30;

	/// <summary>
	/// ModFineEdgeEnable=是否进行边缘精细检测（原厂 Algorithm.xml:135 / VM 手册 13.5.5）：
	/// 开启后先用绘制轨迹布卡尺求边缘对，再用边缘对中点组成新轨迹重新布卡尺求一次。
	/// </summary>
	public bool FineEdgeEnable;
}

/// <summary>
/// 训练→模型容器的落地层：沿训练轨迹布置卡尺，在训练图上求边缘对，产出本方容器。
///
/// 轨迹结构与 EdgeFlaw 相同：原厂 <c>EDGEINSP_TRAJ_LIST</c>（EdgeflawAlgorithmDef.cs:43-73，
/// 最多 10 条轨迹、每条最多 2048 段、段类型 1 直线 / 2 圆弧）。训练面板
/// <c>Panel_EdgePairpatMatch.ConvertToAlgoStruct</c>（:499-528）只写直线段，圆弧段仍按同一布局支持。
/// </summary>
internal static class EdgePairFlawInspTrainer
{
	private const int ElementSize = 24;

	private const int TrajectorySize = 4 + EdgePairFlawInspModel.MaxElementCount * ElementSize;

	/// <summary>
	/// 原厂 <c>EDGEINSP_TRAJ_LIST</c> 的字节长度（4 + 10×49156）。
	/// 布局按训练面板 Marshal.StructureToPtr 的托管结构推算：段 24 字节（联合体 20 + elem_type 4），
	/// 轨迹 49156 字节（2048×24 + elem_num 4），列表 4 + 10×49156。
	/// </summary>
	public const int TrajectoryListLength = 4 + EdgePairFlawInspModel.MaxTrajectoryCount * TrajectorySize;

	public static List<EdgePairFlawTrajectory> ParseTrajectoryList(byte[] data)
	{
		if (data == null || data.Length < 4)
		{
			throw new InvalidOperationException("训练轨迹 ModelTranj 为空：请先在训练页绘制检测轨迹");
		}
		if (data.Length < TrajectoryListLength)
		{
			throw new InvalidOperationException(
				$"训练轨迹 ModelTranj 长度 {data.Length} 小于原厂结构长度 {TrajectoryListLength}");
		}
		using MemoryStream stream = new MemoryStream(data, writable: false);
		using BinaryReader reader = new BinaryReader(stream);
		int count = reader.ReadInt32();
		if (count < 0 || count > EdgePairFlawInspModel.MaxTrajectoryCount)
		{
			throw new InvalidOperationException(
				$"训练轨迹条数 {count} 超出原厂上限 {EdgePairFlawInspModel.MaxTrajectoryCount}");
		}
		List<EdgePairFlawTrajectory> trajectories = new List<EdgePairFlawTrajectory>(count);
		for (int i = 0; i < count; i++)
		{
			stream.Position = 4 + (long)i * TrajectorySize;
			int elementCount = ReadInt32At(data,
				(int)stream.Position + EdgePairFlawInspModel.MaxElementCount * ElementSize);
			if (elementCount < 0 || elementCount > EdgePairFlawInspModel.MaxElementCount)
			{
				throw new InvalidOperationException(
					$"训练轨迹第 {i} 条的元素个数 {elementCount} 超出原厂上限 {EdgePairFlawInspModel.MaxElementCount}");
			}
			EdgePairFlawTrajectory trajectory = new EdgePairFlawTrajectory();
			for (int j = 0; j < elementCount; j++)
			{
				int offset = (int)stream.Position + j * ElementSize;
				int type = ReadInt32At(data, offset + 20);
				EdgePairFlawTrajectoryElement element = new EdgePairFlawTrajectoryElement { ElementType = type };
				if (type == EdgePairFlawTrajectoryElement.TypeLine)
				{
					// HKA_POINT_F 是 float（EdgeflawAlgorithmDef.cs:15-20），不是 double。
					element.StartX = ReadFloatAt(data, offset);
					element.StartY = ReadFloatAt(data, offset + 4);
					element.EndX = ReadFloatAt(data, offset + 8);
					element.EndY = ReadFloatAt(data, offset + 12);
				}
				else if (type == EdgePairFlawTrajectoryElement.TypeArc)
				{
					element.CenterX = ReadFloatAt(data, offset);
					element.CenterY = ReadFloatAt(data, offset + 4);
					element.Radius = ReadFloatAt(data, offset + 8);
					element.StartAngleDeg = ReadFloatAt(data, offset + 12);
					element.ExtentAngleDeg = ReadFloatAt(data, offset + 16);
				}
				else
				{
					throw new InvalidOperationException($"训练轨迹元素类型 {type} 不受支持（1 直线 / 2 圆弧）");
				}
				trajectory.Elements.Add(element);
			}
			trajectories.Add(trajectory);
		}
		if (trajectories.Count == 0)
		{
			throw new InvalidOperationException("训练轨迹为空：请先在训练页绘制检测轨迹");
		}
		return trajectories;
	}

	private static int ReadInt32At(byte[] data, int offset)
	{
		return BitConverter.ToInt32(data, offset);
	}

	private static float ReadFloatAt(byte[] data, int offset)
	{
		return BitConverter.ToSingle(data, offset);
	}

	/// <summary>
	/// 沿轨迹布置卡尺并在训练图求边缘对，产出容器模型。
	/// 训练图必须是 Mono8（与执行口径一致），轨迹/训练图/掩膜缺一即报错。
	/// </summary>
	public static EdgePairFlawInspModel Build(byte[] imageBuffer, int width, int height,
		IReadOnlyList<EdgePairFlawTrajectory> trajectories, byte[] mask, int maskWidth, int maskHeight,
		EdgePairFlawTrainOptions options)
	{
		if (imageBuffer == null || imageBuffer.Length == 0)
		{
			throw new InvalidOperationException("训练图为空：请先在训练页载入训练图像");
		}
		if (width <= 0 || height <= 0 || imageBuffer.Length != width * height)
		{
			throw new InvalidOperationException(
				$"训练图尺寸与字节数不一致：{width}x{height}，{imageBuffer.Length} 字节（仅支持 Mono8）");
		}
		if (trajectories == null || trajectories.Count == 0)
		{
			throw new InvalidOperationException("训练轨迹为空：请先在训练页绘制检测轨迹");
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}

		int caliperWidth = Math.Clamp(options.CaliperWidth, 1, 500);
		int caliperHeight = Math.Clamp(options.CaliperHeight, 3, 1500);
		int spacing = Math.Clamp(options.CaliperDistance, 1, 1000);

		EdgePairFlawInspModel model = new EdgePairFlawInspModel
		{
			TrainingWidth = width,
			TrainingHeight = height,
			IdealWidth = Math.Max(1d, options.IdealWidth),
			Mask = mask ?? Array.Empty<byte>(),
			MaskWidth = maskWidth,
			MaskHeight = maskHeight
		};
		foreach (EdgePairFlawTrajectory trajectory in trajectories)
		{
			model.Trajectories.Add(trajectory);
		}

		List<CaliperSeed> seeds = new List<CaliperSeed>();
		foreach (EdgePairFlawTrajectory trajectory in trajectories)
		{
			foreach (EdgePairFlawTrajectoryElement element in trajectory.Elements)
			{
				if (element.ElementType == EdgePairFlawTrajectoryElement.TypeLine)
				{
					SeedLine(element, caliperWidth, spacing, seeds);
				}
				else
				{
					SeedArc(element, caliperWidth, spacing, seeds);
				}
			}
		}
		if (seeds.Count == 0)
		{
			throw new InvalidOperationException("训练轨迹长度为 0：无法布置卡尺");
		}

		using HObject image = ToHImage(imageBuffer, width, height);
		List<EdgePairHit> hits = new List<EdgePairHit>(seeds.Count);
		foreach (CaliperSeed seed in seeds)
		{
			hits.Add(Measure(image, width, height, seed, caliperWidth, caliperHeight, options));
		}

		if (options.FineEdgeEnable)
		{
			List<CaliperSeed> refined = ResampleFromHits(hits, caliperWidth, spacing);
			if (refined.Count > 0)
			{
				seeds = refined;
				hits = new List<EdgePairHit>(seeds.Count);
				foreach (CaliperSeed seed in seeds)
				{
					hits.Add(Measure(image, width, height, seed, caliperWidth, caliperHeight, options));
				}
			}
		}

		for (int index = 0; index < seeds.Count; index++)
		{
			CaliperSeed seed = seeds[index];
			EdgePairHit hit = hits[index];
			EdgePairFlawCaliper caliper = new EdgePairFlawCaliper
			{
				CenterX = seed.CenterX,
				CenterY = seed.CenterY,
				AngleDeg = seed.AngleDeg,
				Width = caliperWidth,
				Height = caliperHeight,
				Reference0X = hit.Edge0X,
				Reference0Y = hit.Edge0Y,
				Reference0Status = hit.Found ? 1 : 0,
				Reference1X = hit.Edge1X,
				Reference1Y = hit.Edge1Y,
				Reference1Status = hit.Found ? 1 : 0
			};
			if (hit.Found)
			{
				double[] line = EdgePairGraySampler.SampleLine(image, width, height,
					hit.Edge0X, hit.Edge0Y, hit.Edge1X, hit.Edge1Y,
					EdgePairGraySampler.DefaultSampleCount);
				caliper.ReferenceGray = EdgePairGraySampler.Average(line);
				for (int at = 0; at < 5; at++)
				{
					caliper.ReferenceGraySamples[at] = line[at * (line.Length - 1) / 4];
				}
				caliper.HasReferenceGray = true;
			}
			model.Calipers.Add(caliper);
		}
		model.Validate();
		return model;
	}

	/// <summary>
	/// 用第一遍边缘对中点按原卡尺间距重新采样（精细检测第二遍轨迹）；
	/// 角度取所在折线段的切向。原厂口径：用边缘点形成新轨迹后再布卡尺（VM 手册 13.5.5）。
	/// </summary>
	private static List<CaliperSeed> ResampleFromHits(List<EdgePairHit> hits, int caliperWidth, int spacing)
	{
		List<CaliperSeed> seeds = new List<CaliperSeed>();
		int at = 0;
		while (at < hits.Count)
		{
			if (!hits[at].Found)
			{
				at++;
				continue;
			}
			int start = at;
			int end = at;
			while (end + 1 < hits.Count && hits[end + 1].Found)
			{
				end++;
			}
			if (end > start)
			{
				double length = 0;
				for (int index = start; index < end; index++)
				{
					double dx = hits[index + 1].MidX - hits[index].MidX;
					double dy = hits[index + 1].MidY - hits[index].MidY;
					length += Math.Sqrt(dx * dx + dy * dy);
				}
				double usable = Math.Max(0d, length - caliperWidth);
				int count = usable <= 0 ? 1 : (int)Math.Floor(usable / spacing) + 1;
				for (int k = 0; k < count; k++)
				{
					double along = count == 1 ? length / 2d : caliperWidth / 2d + usable * k / (count - 1);
					double walked = 0;
					for (int index = start; index < end; index++)
					{
						double dx = hits[index + 1].MidX - hits[index].MidX;
						double dy = hits[index + 1].MidY - hits[index].MidY;
						double segment = Math.Sqrt(dx * dx + dy * dy);
						if (segment < 1e-9)
						{
							continue;
						}
						if (walked + segment >= along || index == end - 1)
						{
							double ratio = Math.Clamp((along - walked) / segment, 0d, 1d);
							seeds.Add(new CaliperSeed
							{
								CenterX = hits[index].MidX + dx * ratio,
								CenterY = hits[index].MidY + dy * ratio,
								AngleDeg = Math.Atan2(dy, dx) * 180d / Math.PI
							});
							break;
						}
						walked += segment;
					}
				}
			}
			at = end + 1;
		}
		return seeds;
	}

	private static void SeedLine(EdgePairFlawTrajectoryElement element, int caliperWidth, int spacing,
		List<CaliperSeed> seeds)
	{
		double dx = element.EndX - element.StartX;
		double dy = element.EndY - element.StartY;
		double length = Math.Sqrt(dx * dx + dy * dy);
		if (length < 1e-6)
		{
			return;
		}
		double angleDeg = Math.Atan2(dy, dx) * 180d / Math.PI;
		double usable = Math.Max(0d, length - caliperWidth);
		int count = usable <= 0 ? 1 : (int)Math.Floor(usable / spacing) + 1;
		for (int index = 0; index < count; index++)
		{
			double along = count == 1 ? length / 2d : caliperWidth / 2d + usable * index / (count - 1);
			seeds.Add(new CaliperSeed
			{
				CenterX = element.StartX + dx / length * along,
				CenterY = element.StartY + dy / length * along,
				AngleDeg = angleDeg
			});
		}
	}

	private static void SeedArc(EdgePairFlawTrajectoryElement element, int caliperWidth, int spacing,
		List<CaliperSeed> seeds)
	{
		double radius = Math.Abs(element.Radius);
		if (radius < 1e-6)
		{
			throw new InvalidOperationException("训练轨迹圆弧半径为 0");
		}
		double arcLength = radius * Math.Abs(element.ExtentAngleDeg) * Math.PI / 180d;
		if (arcLength < 1e-6)
		{
			return;
		}
		double sign = Math.Sign(element.ExtentAngleDeg);
		double usable = Math.Max(0d, arcLength - caliperWidth);
		int count = usable <= 0 ? 1 : (int)Math.Floor(usable / spacing) + 1;
		for (int index = 0; index < count; index++)
		{
			double along = count == 1 ? arcLength / 2d : caliperWidth / 2d + usable * index / (count - 1);
			double angleDeg = element.StartAngleDeg + sign * along / radius * 180d / Math.PI;
			double radians = angleDeg * Math.PI / 180d;
			seeds.Add(new CaliperSeed
			{
				CenterX = element.CenterX + radius * Math.Cos(radians),
				CenterY = element.CenterY + radius * Math.Sin(radians),
				// 圆弧参数化 P(a)=center+r(cos a, sin a)，切向 = a + 90°（扫掠为负时反向）。
				AngleDeg = angleDeg + (sign >= 0 ? 90d : -90d)
			});
		}
	}

	/// <summary>
	/// 训练期求边缘对：与执行期同一 measure_pairs + 极性过滤 + 查找类型口径，
	/// 训练图上的结果即为「理想边缘0/边缘1点」。
	/// </summary>
	private static EdgePairHit Measure(HObject image, int width, int height, CaliperSeed seed,
		int caliperWidth, int caliperHeight, EdgePairFlawTrainOptions options)
	{
		double phi = -(seed.AngleDeg + 90d) * Math.PI / 180d;
		double sigma = Math.Clamp(Math.Max(0.4, options.HalfKernelSize), 0.4,
			Math.Max(0.4, (caliperHeight - 1) / 6d));
		double threshold = Math.Clamp(options.EdgeStrength, 1, 255);

		HOperatorSet.GenMeasureRectangle2(seed.CenterY, seed.CenterX, phi,
			caliperHeight / 2d, caliperWidth / 2d, width, height, "bilinear", out HTuple measure);
		try
		{
			HOperatorSet.MeasurePairs(image, measure, sigma, threshold, "all", "all",
				out HTuple row0, out HTuple column0, out HTuple amplitude0,
				out HTuple row1, out HTuple column1, out HTuple amplitude1,
				out HTuple intraDistance, out HTuple interDistance);
			using (row0)
			using (column0)
			using (amplitude0)
			using (row1)
			using (column1)
			using (amplitude1)
			using (intraDistance)
			using (interDistance)
			{
				int best = -1;
				for (int at = 0; at < row0.Length; at++)
				{
					int polarity0 = PolarityAt(image, width, height, column0.DArr[at], row0.DArr[at],
						seed.AngleDeg);
					int polarity1 = PolarityAt(image, width, height, column1.DArr[at], row1.DArr[at],
						seed.AngleDeg);
					if (!PolarityMatches(options.Edge0Polarity, polarity0) ||
						!PolarityMatches(options.Edge1Polarity, polarity1))
					{
						continue;
					}
					if (best < 0 || IsBetterPair(options, intraDistance.DArr, amplitude0.DArr,
						amplitude1.DArr, at, best))
					{
						best = at;
					}
				}
				if (best < 0)
				{
					return new EdgePairHit
					{
						Edge0X = seed.CenterX,
						Edge0Y = seed.CenterY,
						Edge1X = seed.CenterX,
						Edge1Y = seed.CenterY,
						Found = false
					};
				}
				return new EdgePairHit
				{
					Edge0X = column0.DArr[best],
					Edge0Y = row0.DArr[best],
					Edge1X = column1.DArr[best],
					Edge1Y = row1.DArr[best],
					MidX = (column0.DArr[best] + column1.DArr[best]) / 2d,
					MidY = (row0.DArr[best] + row1.DArr[best]) / 2d,
					Width = intraDistance.DArr[best],
					Found = true
				};
			}
		}
		finally
		{
			HOperatorSet.CloseMeasure(measure);
			measure.Dispose();
		}
	}

	private static bool IsBetterPair(EdgePairFlawTrainOptions options, double[] intraDistance,
		double[] amplitude0, double[] amplitude1, int candidate, int current)
	{
		switch (options.FindMode)
		{
			case 1:
				return intraDistance[candidate] > intraDistance[current];
			case 2:
				return Math.Abs(intraDistance[candidate] - options.IdealWidth) <
					Math.Abs(intraDistance[current] - options.IdealWidth);
			case 3:
			{
				double candidateDelta = Math.Abs(intraDistance[candidate] - options.IdealWidth);
				double currentDelta = Math.Abs(intraDistance[current] - options.IdealWidth);
				if (Math.Abs(candidateDelta - currentDelta) > 1e-9)
				{
					return candidateDelta < currentDelta;
				}
				return Math.Abs(amplitude0[candidate]) + Math.Abs(amplitude1[candidate]) >
					Math.Abs(amplitude0[current]) + Math.Abs(amplitude1[current]);
			}
			default:
				throw new NotSupportedException(
					$"训练边缘对查找类型 {options.FindMode} 不受支持（原厂 1 最宽 / 2 最接近 / 3 最强最接近）");
		}
	}

	private static bool PolarityMatches(int requested, int actual)
	{
		if (requested == 3 || actual == 0)
		{
			return true;
		}
		if (requested != 1 && requested != 2)
		{
			throw new NotSupportedException(
				$"训练边缘极性 {requested} 不受支持（原厂 1 黑到白 / 2 白到黑 / 3 任意）");
		}
		return requested == actual;
	}

	private static int PolarityAt(HObject image, int width, int height, double x, double y,
		double trajectoryAngleDeg)
	{
		double radians = trajectoryAngleDeg * Math.PI / 180d;
		double normalX = -Math.Sin(radians);
		double normalY = Math.Cos(radians);
		const double Delta = 1.5;
		int beforeRow = Clamp(y - normalY * Delta, height);
		int beforeColumn = Clamp(x - normalX * Delta, width);
		int afterRow = Clamp(y + normalY * Delta, height);
		int afterColumn = Clamp(x + normalX * Delta, width);

		HOperatorSet.GetGrayval(image, beforeRow, beforeColumn, out HTuple before);
		HOperatorSet.GetGrayval(image, afterRow, afterColumn, out HTuple after);
		using (before)
		using (after)
		{
			double beforeValue = before.D;
			double afterValue = after.D;
			if (afterValue > beforeValue + 1d)
			{
				return 1;
			}
			if (beforeValue > afterValue + 1d)
			{
				return 2;
			}
			return 0;
		}
	}

	private static int Clamp(double value, int size)
	{
		int rounded = (int)Math.Round(value, MidpointRounding.AwayFromZero);
		if (rounded < 0)
		{
			return 0;
		}
		if (rounded > size - 1)
		{
			return size - 1;
		}
		return rounded;
	}

	/// <summary>
	/// 生成原厂 <c>EDGEINSP_EDGE_PAIR_PRC_RESULT</c> 结构的字节，供训练面板
	/// <c>Panel_EdgePairpatMatch.GetModelOutine</c>（:450-497）读取两侧参考边与卡尺框。
	/// 布局来自 EdgeflawAlgorithmDef.cs:104-129（edge0_pts / edge_pts_status /
	/// edge1_pts / edge1_pts_status / traj_center / caliper_box 各 100000 项），总长 5,200,012 字节。
	/// </summary>
	public static byte[] BuildModelProcessResult(EdgePairFlawInspModel model)
	{
		const int MaxPoints = 100000;
		const int PointSize = 8;
		const int StatusSize = 4;
		const int BoxSize = 20;
		int offset0Points = 4;
		int offset0Status = offset0Points + MaxPoints * PointSize;
		int offset1Points = offset0Status + MaxPoints * StatusSize;
		int offset1Status = offset1Points + MaxPoints * PointSize;
		int offsetCount = offset1Status + MaxPoints * StatusSize;
		int offsetTrajCenter = offsetCount + 4;
		int offsetBox = offsetTrajCenter + MaxPoints * PointSize;
		int offsetBoxCount = offsetBox + MaxPoints * BoxSize;
		byte[] data = new byte[offsetBoxCount + 4];

		int count = Math.Min(model.Calipers.Count, MaxPoints);
		using MemoryStream stream = new MemoryStream(data, writable: true);
		using BinaryWriter writer = new BinaryWriter(stream);

		stream.Position = 0;
		writer.Write(MaxPoints);
		stream.Position = offsetCount;
		writer.Write(count);
		stream.Position = offsetBoxCount;
		writer.Write(count);

		for (int i = 0; i < count; i++)
		{
			EdgePairFlawCaliper caliper = model.Calipers[i];
			double edge0X = caliper.Reference0Status == 1 ? caliper.Reference0X : caliper.CenterX;
			double edge0Y = caliper.Reference0Status == 1 ? caliper.Reference0Y : caliper.CenterY;
			double edge1X = caliper.Reference1Status == 1 ? caliper.Reference1X : caliper.CenterX;
			double edge1Y = caliper.Reference1Status == 1 ? caliper.Reference1Y : caliper.CenterY;

			stream.Position = offset0Points + i * PointSize;
			writer.Write((float)edge0X);
			writer.Write((float)edge0Y);
			stream.Position = offset1Points + i * PointSize;
			writer.Write((float)edge1X);
			writer.Write((float)edge1Y);
			stream.Position = offset0Status + i * StatusSize;
			writer.Write(caliper.Reference0Status);
			stream.Position = offset1Status + i * StatusSize;
			writer.Write(caliper.Reference1Status);
			stream.Position = offsetTrajCenter + i * PointSize;
			writer.Write((float)caliper.CenterX);
			writer.Write((float)caliper.CenterY);
			stream.Position = offsetBox + i * BoxSize;
			writer.Write((float)caliper.CenterX);
			writer.Write((float)caliper.CenterY);
			writer.Write((float)caliper.Width);
			writer.Write((float)caliper.Height);
			writer.Write((float)NormalizeAngle(caliper.AngleDeg));
		}
		return data;
	}

	private static double NormalizeAngle(double angleDeg)
	{
		double angle = angleDeg % 180d;
		if (angle < 0)
		{
			angle += 180d;
		}
		return angle;
	}

	private static HObject ToHImage(byte[] buffer, int width, int height)
	{
		System.Runtime.InteropServices.GCHandle handle =
			System.Runtime.InteropServices.GCHandle.Alloc(buffer,
				System.Runtime.InteropServices.GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject himage, "byte", width, height, handle.AddrOfPinnedObject());
			return himage;
		}
		finally
		{
			handle.Free();
		}
	}

	/// <summary>自动生成轨迹参数（原厂 AutoTraj*，见 IMVSEdgePairFlawInspModuAlgorithm.xml:159-190）。</summary>
	internal sealed class EdgePairAutoTrajOptions
	{
		/// <summary>AutoTrajStartIdeaWidth=40：起始点搜索宽度（边缘对理想宽度）。</summary>
		public double StartIdealWidth = 40;

		/// <summary>AutoTrajStartEdgeStrength=25：起始点搜索强度（梯度阈值）。</summary>
		public int StartEdgeStrength = 25;

		/// <summary>AutoTrajStartEdge0Polarity=3：起始点边缘 0 极性（1 黑到白 / 2 白到黑 / 3 任意）。</summary>
		public int Edge0Polarity = 3;

		/// <summary>AutoTrajStartEdge1Polarity=3：起始点边缘 1 极性。</summary>
		public int Edge1Polarity = 3;

		/// <summary>AutoTrajMaxWidthBias=50：跟踪时允许的宽度偏差百分比。</summary>
		public int MaxWidthBias = 50;

		/// <summary>AutoTrajSmoCoef=0：轨迹简化系数（0..4，每 +1 顶点约减半）。</summary>
		public int SmoCoef;
	}

	/// <summary>
	/// 自动生成轨迹（原厂 IAutoGetTrajTool / 训练页 CreateAutoTraj；探针 evidence:
	/// artifacts/vm-evidence/defect-probe tj_*.txt）。
	///
	/// 实测口径（defect-probe，MVDEdgePairFlawInspCpp.dll + CreateAutoGetTrajToolInstance）：
	/// <list type="bullet">
	/// <item>StartIndicate 圆域只给定起始点：轨迹从圆心出发，沿找到的边缘对中心线向两侧延伸到图像边界
	/// （straight 单边 → status=0；pair 双边 → status=1，v[0] 在圆心 y）。</item>
	/// <item>方向随边缘走向自适应：竖直条带 → 竖直轨迹；水平条带 → 水平轨迹；圆环条带 → 沿圆弧绕行。</item>
	/// <item>顶点步距 48px；SmoCoef 每 +1 顶点约减半（smo 0/1/2/3 → 15/7/5/4 个顶点），过大则 status=0。</item>
	/// <item>AutoTrajStartIdeaWidth 必须接近真实边缘对宽度（10 时找不到 → status=0；30/70 正常）。</item>
	/// </list>
	/// 本实现按上述口径：起点的 12 个方向搜索最佳边缘对，沿其切向以 48px 步进跟踪，两侧延伸到图像边界。
	/// </summary>
	public static List<EdgePairFlawTrajectory> CreateAutoTrajectory(byte[] imageBuffer, int width, int height,
		double centerX, double centerY, double radius, EdgePairAutoTrajOptions options)
	{
		if (imageBuffer == null || imageBuffer.Length != width * height)
		{
			throw new InvalidOperationException($"自动生成轨迹失败：训练图尺寸与字节数不一致（{width}x{height}）");
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		using HObject image = ToHImage(imageBuffer, width, height);
		double expectedWidth = Math.Max(1d, options.StartIdealWidth);
		double maxBias = Math.Clamp(options.MaxWidthBias, 1, 100);
		double strength = Math.Clamp(options.StartEdgeStrength, 1, 255);
		double halfLength = Math.Max(expectedWidth, Math.Max(radius * 2d, 20d));

		// 起点方向自适应：按 15° 步进扫 12 个方向，取最接近期望宽度的边缘对
		// （探针：竖直条带 → 轨迹竖直、水平条带 → 轨迹水平、圆环 → 沿圆弧）。
		bool found = false;
		double bestDelta = double.MaxValue;
		double startMidX = centerX;
		double startMidY = centerY;
		double startAngle = 0;
		for (int step = 0; step < 12; step++)
		{
			double theta = step * 15d;
			if (!TryFindPair(image, width, height, centerX, centerY, theta, halfLength, expectedWidth,
				maxBias, strength, options.Edge0Polarity, options.Edge1Polarity,
				out double foundX, out double foundY, out double foundAngle, out double pairWidth))
			{
				continue;
			}
			double delta = Math.Abs(pairWidth - expectedWidth);
			if (delta < bestDelta)
			{
				bestDelta = delta;
				found = true;
				startMidX = foundX;
				startMidY = foundY;
				startAngle = foundAngle;
			}
		}
		if (!found)
		{
			return new List<EdgePairFlawTrajectory>();
		}
		double midX = startMidX;
		double midY = startMidY;
		double pairAngle = startAngle;

		List<CaliperSeed> vertices = new List<CaliperSeed>();
		// 内部以 16px 细步跟踪（圆弧上每步转 ~12°，弦向误差小），输出按 3 步≈48px 采样，
		// 与原厂探针的 48px 顶点步距一致。
		double stepLength = 16d;
		// 两侧延伸：先沿 +切向，再沿 -切向。
		List<CaliperSeed> forward = March(image, width, height, midX, midY, pairAngle, expectedWidth,
			maxBias, strength, options, stepLength);
		List<CaliperSeed> backward = March(image, width, height, midX, midY, pairAngle + 180d, expectedWidth,
			maxBias, strength, options, stepLength);
		for (int index = backward.Count - 1; index >= 0; index--)
		{
			vertices.Add(backward[index]);
		}
		vertices.Add(new CaliperSeed { CenterX = midX, CenterY = midY, AngleDeg = pairAngle });
		vertices.AddRange(forward);
		if (vertices.Count < 2)
		{
			return new List<EdgePairFlawTrajectory>();
		}

		List<CaliperSeed> sampled = new List<CaliperSeed>();
		for (int index = 0; index < vertices.Count; index += 3)
		{
			sampled.Add(vertices[index]);
		}
		if (sampled[sampled.Count - 1] != vertices[vertices.Count - 1])
		{
			sampled.Add(vertices[vertices.Count - 1]);
		}
		// SmoCoef：每 +1 顶点约减半（保留首尾）。
		int keepEvery = 1 << Math.Clamp(options.SmoCoef, 0, 4);
		List<CaliperSeed> simplified = new List<CaliperSeed>();
		for (int index = 0; index < sampled.Count; index += keepEvery)
		{
			simplified.Add(sampled[index]);
		}
		if (simplified[simplified.Count - 1] != sampled[sampled.Count - 1])
		{
			simplified.Add(sampled[sampled.Count - 1]);
		}
		if (simplified.Count < 2)
		{
			return new List<EdgePairFlawTrajectory>();
		}

		EdgePairFlawTrajectory trajectory = new EdgePairFlawTrajectory();
		for (int index = 0; index + 1 < simplified.Count; index++)
		{
			trajectory.Elements.Add(new EdgePairFlawTrajectoryElement
			{
				ElementType = EdgePairFlawTrajectoryElement.TypeLine,
				StartX = simplified[index].CenterX,
				StartY = simplified[index].CenterY,
				EndX = simplified[index + 1].CenterX,
				EndY = simplified[index + 1].CenterY
			});
		}
		List<EdgePairFlawTrajectory> result = new List<EdgePairFlawTrajectory> { trajectory };
		return result;
	}

	private static List<CaliperSeed> March(HObject image, int width, int height, double startX, double startY,
		double angleDeg, double expectedWidth, double maxBias, double strength,
		EdgePairAutoTrajOptions options, double stepLength)
	{
		List<CaliperSeed> points = new List<CaliperSeed>();
		double x = startX;
		double y = startY;
		double direction = angleDeg;
		for (int step = 0; step < 512; step++)
		{
			double radians = direction * Math.PI / 180d;
			double nextX = x + Math.Cos(radians) * stepLength;
			double nextY = y + Math.Sin(radians) * stepLength;
			if (nextX < 1 || nextX > width - 2 || nextY < 1 || nextY > height - 2)
			{
				// 原厂轨迹延伸到图像边界（探针 v[0]/v[last] 距边界 8~12px），此处补一个边界点。
				double dx = Math.Cos(radians);
				double dy = Math.Sin(radians);
				double t = double.MaxValue;
				if (dx > 1e-9) t = Math.Min(t, (width - 2 - x) / dx);
				if (dx < -1e-9) t = Math.Min(t, (1 - x) / dx);
				if (dy > 1e-9) t = Math.Min(t, (height - 2 - y) / dy);
				if (dy < -1e-9) t = Math.Min(t, (1 - y) / dy);
				if (t > 1e-6 && t < double.MaxValue)
				{
					points.Add(new CaliperSeed { CenterX = x + dx * t, CenterY = y + dy * t, AngleDeg = direction });
				}
				break;
			}
			if (!TryFindPair(image, width, height, nextX, nextY, direction - 90d,
				Math.Max(expectedWidth * 2.5, 60d), expectedWidth, maxBias, strength,
				options.Edge0Polarity, options.Edge1Polarity,
				out double midX, out double midY, out double pairAngle, out double measuredWidth))
			{
				break;
			}
			// 切向更新为「上一点 → 新中点」的弦方向（沿圆弧条带转向；直线条带保持原方向）。
			double chordAngle = Math.Atan2(midY - y, midX - x) * 180d / Math.PI;
			direction += NormalizeDelta(chordAngle - direction);
			x = midX;
			y = midY;
			expectedWidth = measuredWidth;
			points.Add(new CaliperSeed { CenterX = x, CenterY = y, AngleDeg = direction });
		}
		return points;
	}

	private static double NormalizeDelta(double delta)
	{
		while (delta > 90d)
		{
			delta -= 180d;
		}
		while (delta < -90d)
		{
			delta += 180d;
		}
		return delta;
	}

	private static bool TryFindPair(HObject image, int width, int height, double centerX, double centerY,
		double scanAngleDeg, double halfLength, double expectedWidth, double maxBias, double strength,
		int polarity0, int polarity1, out double midX, out double midY, out double tangentAngle,
		out double pairWidth)
	{
		midX = centerX;
		midY = centerY;
		tangentAngle = scanAngleDeg + 90d;
		pairWidth = 0;
		double phi = -scanAngleDeg * Math.PI / 180d;
		HOperatorSet.GenMeasureRectangle2(centerY, centerX, phi, Math.Max(2d, halfLength), 2d,
			width, height, "bilinear", out HTuple measure);
		try
		{
			HOperatorSet.MeasurePairs(image, measure, 1d, strength, "all", "all",
				out HTuple row0, out HTuple column0, out HTuple amplitude0,
				out HTuple row1, out HTuple column1, out HTuple amplitude1,
				out HTuple intraDistance, out HTuple interDistance);
			using (row0)
			using (column0)
			using (amplitude0)
			using (row1)
			using (column1)
			using (amplitude1)
			using (intraDistance)
			using (interDistance)
			{
				double bestDelta = double.MaxValue;
				int best = -1;
				for (int at = 0; at < row0.Length; at++)
				{
					if (!PolarityMatch(grayAt(image, column0.DArr[at], row0.DArr[at], scanAngleDeg, -1.5),
						grayAt(image, column0.DArr[at], row0.DArr[at], scanAngleDeg, 1.5), polarity0) ||
						!PolarityMatch(grayAt(image, column1.DArr[at], row1.DArr[at], scanAngleDeg, -1.5),
						grayAt(image, column1.DArr[at], row1.DArr[at], scanAngleDeg, 1.5), polarity1))
					{
						continue;
					}
					double delta = Math.Abs(intraDistance.DArr[at] - expectedWidth);
					if (delta > expectedWidth * maxBias / 100d || delta >= bestDelta)
					{
						continue;
					}
					bestDelta = delta;
					best = at;
				}
				if (best < 0)
				{
					return false;
				}
				midX = (column0.DArr[best] + column1.DArr[best]) / 2d;
				midY = (row0.DArr[best] + row1.DArr[best]) / 2d;
				pairWidth = intraDistance.DArr[best];
				double dx = column1.DArr[best] - column0.DArr[best];
				double dy = row1.DArr[best] - row0.DArr[best];
				// 边缘对连线方向是扫描方向；轨迹沿其法向（边缘切向）走。
				tangentAngle = Math.Atan2(dy, dx) * 180d / Math.PI - 90d;
				return true;
			}
		}
		finally
		{
			HOperatorSet.CloseMeasure(measure);
			measure.Dispose();
		}
	}

	private static double grayAt(HObject image, double x, double y, double angleDeg, double offset)
	{
		double radians = angleDeg * Math.PI / 180d;
		double px = x + Math.Cos(radians) * offset;
		double py = y + Math.Sin(radians) * offset;
		HOperatorSet.GetGrayval(image, (int)Math.Round(py), (int)Math.Round(px), out HTuple value);
		using (value)
		{
			return value.D;
		}
	}

	private static bool PolarityMatch(double before, double after, int requested)
	{
		if (requested == 3)
		{
			return true;
		}
		if (requested == 1)
		{
			return after > before + 1;
		}
		if (requested == 2)
		{
			return before > after + 1;
		}
		return true;
	}

	/// <summary>
	/// 序列化原厂 <c>EDGEINSP_TRAJ_LIST</c>（4 + 10×49156 字节）：
	/// 头 int32 条数；每条 2048 段 × 24 字节（5 float + int32 类型），尾部 int32 段数。
	/// 供训练页 CreateAutoTraj 回读 ModelTranj（Panel_EdgePairpatMatch.GetModelTranj）。
	/// </summary>
	public static byte[] SerializeTrajectoryList(List<EdgePairFlawTrajectory> trajectories)
	{
		if (trajectories == null || trajectories.Count == 0 || trajectories.Count > EdgePairFlawInspModel.MaxTrajectoryCount)
		{
			throw new InvalidOperationException($"自动生成轨迹失败：轨迹条数 {trajectories?.Count ?? 0} 超出 1..{EdgePairFlawInspModel.MaxTrajectoryCount}");
		}
		byte[] buffer = new byte[TrajectoryListLength];
		using (MemoryStream stream = new MemoryStream(buffer, writable: true))
		using (BinaryWriter writer = new BinaryWriter(stream))
		{
			writer.Write(trajectories.Count);
			for (int i = 0; i < trajectories.Count; i++)
			{
				EdgePairFlawTrajectory trajectory = trajectories[i];
				if (trajectory.Elements.Count < 1 || trajectory.Elements.Count > EdgePairFlawInspModel.MaxElementCount)
				{
					throw new InvalidOperationException(
						$"自动生成轨迹失败：轨迹 {i} 段数 {trajectory.Elements.Count} 超出 1..{EdgePairFlawInspModel.MaxElementCount}");
				}
				stream.Position = 4 + (long)i * TrajectorySize;
				foreach (EdgePairFlawTrajectoryElement element in trajectory.Elements)
				{
					if (element.ElementType == EdgePairFlawTrajectoryElement.TypeLine)
					{
						writer.Write((float)element.StartX);
						writer.Write((float)element.StartY);
						writer.Write((float)element.EndX);
						writer.Write((float)element.EndY);
						writer.Write(0f);
					}
					else
					{
						writer.Write((float)element.CenterX);
						writer.Write((float)element.CenterY);
						writer.Write((float)element.Radius);
						writer.Write((float)element.StartAngleDeg);
						writer.Write((float)element.ExtentAngleDeg);
					}
					writer.Write(element.ElementType);
				}
				writer.Write(trajectory.Elements.Count);
			}
		}
		return buffer;
	}

	private sealed class CaliperSeed
	{
		public double CenterX;
		public double CenterY;
		public double AngleDeg;
	}
}
