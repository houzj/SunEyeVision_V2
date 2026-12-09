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
		foreach (CaliperSeed seed in seeds)
		{
			EdgePairHit hit = Measure(image, width, height, seed, caliperWidth, caliperHeight, options);
			model.Calipers.Add(new EdgePairFlawCaliper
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
			});
		}
		model.Validate();
		return model;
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

	private sealed class CaliperSeed
	{
		public double CenterX;
		public double CenterY;
		public double AngleDeg;
	}
}
