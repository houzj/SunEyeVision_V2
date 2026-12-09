using System;
using System.Collections.Generic;
using System.IO;
using HalconDotNet;

namespace SunEyeVision.Tool.EdgeFlawInsp;

/// <summary>训练期参数（原厂 Algorithm.xml 的 Mod* 组，行号见各字段注释）。</summary>
internal sealed class EdgeFlawTrainOptions
{
	/// <summary>ModEdgePointEdgePolarity=3:58-61（1 黑到白 / 2 白到黑 / 3 任意）。</summary>
	public int EdgePolarity = 3;

	/// <summary>ModEdgeStrength=25:62-64。</summary>
	public int EdgeStrength = 25;

	/// <summary>ModCaliperHeight=50:65-67。</summary>
	public int CaliperHeight = 50;

	/// <summary>ModCaliperWidth=5:68-70。</summary>
	public int CaliperWidth = 5;

	/// <summary>ModCaliperDist=3:71-73（相邻卡尺中心距，像素）。</summary>
	public int CaliperDistance = 3;

	/// <summary>ModHalfKernelSize=1:74-76。</summary>
	public int HalfKernelSize = 1;

	/// <summary>ModEdgePointFindMode 仅出现在原厂 GetParam/SetParam（0x18001eb90.c:178-181），
	/// Algorithm.xml 未声明；缺省按最强边缘（1）。</summary>
	public int EdgePointFindMode = 1;

	/// <summary>
	/// ModFineEdgeEnable=是否进行边缘精细检测（原厂 Algorithm.xml:24-27 / VM 手册 13.5.4）：
	/// 开启后先用绘制轨迹布卡尺取边缘点，再用这些边缘点组成新轨迹重新布卡尺取一次边缘点。
	/// </summary>
	public bool FineEdgeEnable;
}

/// <summary>
/// 训练→模型容器的落地层：沿训练轨迹布置卡尺，在训练图上取参考边缘点，产出本方容器。
///
/// 轨迹结构来自原厂 <c>EDGEINSP_TRAJ_LIST</c>（EdgeflawAlgorithmDef.cs:43-73：
/// 最多 10 条轨迹、每条最多 2048 段、段类型 1 直线 / 2 圆弧）。训练面板
/// <c>Panel_EdgepatMatch.ConvertToAlgoStruct</c>（:446-475）只写直线段，圆弧段仍按同一容器布局支持。
/// </summary>
internal static class EdgeFlawInspTrainer
{
	private const int ElementSize = 24;

	private const int TrajectorySize = 4 + EdgeFlawInspModel.MaxElementCount * ElementSize;

	/// <summary>
	/// 原厂 <c>EDGEINSP_TRAJ_LIST</c> 的字节长度（4 + 10×49156）。
	/// 布局按 Panel_EdgepatMatch 里 Marshal.StructureToPtr 的托管结构推算：段 24 字节
	/// （联合体 20 + elem_type 4），轨迹 49156 字节（2048×24 + elem_num 4），列表 4 + 10×49156。
	/// </summary>
	public const int TrajectoryListLength = 4 + EdgeFlawInspModel.MaxTrajectoryCount * TrajectorySize;

	public static List<EdgeFlawTrajectory> ParseTrajectoryList(byte[] data)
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
		if (count < 0 || count > EdgeFlawInspModel.MaxTrajectoryCount)
		{
			throw new InvalidOperationException($"训练轨迹条数 {count} 超出原厂上限 {EdgeFlawInspModel.MaxTrajectoryCount}");
		}
		List<EdgeFlawTrajectory> trajectories = new List<EdgeFlawTrajectory>(count);
		for (int i = 0; i < count; i++)
		{
			stream.Position = 4 + (long)i * TrajectorySize;
			int elementCount = ReadInt32At(data, (int)stream.Position + EdgeFlawInspModel.MaxElementCount * ElementSize);
			if (elementCount < 0 || elementCount > EdgeFlawInspModel.MaxElementCount)
			{
				throw new InvalidOperationException(
					$"训练轨迹第 {i} 条的元素个数 {elementCount} 超出原厂上限 {EdgeFlawInspModel.MaxElementCount}");
			}
			EdgeFlawTrajectory trajectory = new EdgeFlawTrajectory();
			for (int j = 0; j < elementCount; j++)
			{
				int offset = (int)stream.Position + j * ElementSize;
				int type = ReadInt32At(data, offset + 20);
				EdgeFlawTrajectoryElement element = new EdgeFlawTrajectoryElement { ElementType = type };
				if (type == EdgeFlawTrajectoryElement.TypeLine)
				{
					// HKA_POINT_F 是 float（EdgeflawAlgorithmDef.cs:15-20），不是 double。
					element.StartX = ReadFloatAt(data, offset);
					element.StartY = ReadFloatAt(data, offset + 4);
					element.EndX = ReadFloatAt(data, offset + 8);
					element.EndY = ReadFloatAt(data, offset + 12);
				}
				else if (type == EdgeFlawTrajectoryElement.TypeArc)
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
	/// 沿轨迹布置卡尺并取参考边缘点，产出容器模型。
	/// 训练图必须是 Mono8（与执行口径一致），轨迹/训练图/掩膜缺一即报错。
	/// </summary>
	public static EdgeFlawInspModel Build(byte[] imageBuffer, int width, int height,
		IReadOnlyList<EdgeFlawTrajectory> trajectories, byte[] mask, int maskWidth, int maskHeight,
		EdgeFlawTrainOptions options)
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

		int caliperWidth = Math.Clamp(options.CaliperWidth, 1, 500);
		int caliperHeight = Math.Clamp(options.CaliperHeight, 3, 1500);
		int spacing = Math.Clamp(options.CaliperDistance, 1, 1000);

		EdgeFlawInspModel model = new EdgeFlawInspModel
		{
			TrainingWidth = width,
			TrainingHeight = height,
			Mask = mask ?? Array.Empty<byte>(),
			MaskWidth = maskWidth,
			MaskHeight = maskHeight
		};
		foreach (EdgeFlawTrajectory trajectory in trajectories)
		{
			model.Trajectories.Add(trajectory);
		}

		List<CaliperSeed> seeds = new List<CaliperSeed>();
		foreach (EdgeFlawTrajectory trajectory in trajectories)
		{
			foreach (EdgeFlawTrajectoryElement element in trajectory.Elements)
			{
				if (element.ElementType == EdgeFlawTrajectoryElement.TypeLine)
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
		List<EdgeFlawHit> hits = new List<EdgeFlawHit>(seeds.Count);
		foreach (CaliperSeed seed in seeds)
		{
			hits.Add(Measure(image, width, height, seed, caliperWidth, caliperHeight, options));
		}

		if (options.FineEdgeEnable)
		{
			// 原厂「边缘精细检测」：用第一遍边缘点组成新轨迹，再布卡尺取第二遍（VM 手册 13.5.4）。
			List<CaliperSeed> refined = ResampleFromHits(hits, caliperWidth, spacing);
			if (refined.Count > 0)
			{
				seeds = refined;
				hits = new List<EdgeFlawHit>(seeds.Count);
				foreach (CaliperSeed seed in seeds)
				{
					hits.Add(Measure(image, width, height, seed, caliperWidth, caliperHeight, options));
				}
			}
		}

		for (int index = 0; index < seeds.Count; index++)
		{
			CaliperSeed seed = seeds[index];
			EdgeFlawHit hit = hits[index];
			EdgeFlawCaliper caliper = new EdgeFlawCaliper
			{
				CenterX = seed.CenterX,
				CenterY = seed.CenterY,
				AngleDeg = seed.AngleDeg,
				Width = caliperWidth,
				Height = caliperHeight,
				ReferenceX = hit.X,
				ReferenceY = hit.Y,
				ReferenceStatus = hit.Found ? 1 : 0
			};
			if (hit.Found && hit.Gray != null)
			{
				Array.Copy(hit.Gray, caliper.ReferenceGray, 4);
				caliper.HasReferenceGray = true;
			}
			model.Calipers.Add(caliper);
		}
		model.Validate();
		return model;
	}

	/// <summary>
	/// 用第一遍边缘点按原卡尺间距重新采样出卡尺位置（精细检测第二遍轨迹）。
	/// 连续找到的点构成折线；每段独立累加弧长，按 <paramref name="spacing"/> 步进，
	/// 卡尺角度取所在折线段的切向（与原厂「使用边缘点形成新的轨迹」口径一致）。
	/// </summary>
	private static List<CaliperSeed> ResampleFromHits(List<EdgeFlawHit> hits, int caliperWidth, int spacing)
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
				// 折线总长
				double length = 0;
				for (int index = start; index < end; index++)
				{
					double dx = hits[index + 1].X - hits[index].X;
					double dy = hits[index + 1].Y - hits[index].Y;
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
						double dx = hits[index + 1].X - hits[index].X;
						double dy = hits[index + 1].Y - hits[index].Y;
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
								CenterX = hits[index].X + dx * ratio,
								CenterY = hits[index].Y + dy * ratio,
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

	private static void SeedLine(EdgeFlawTrajectoryElement element, int caliperWidth, int spacing,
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

	private static void SeedArc(EdgeFlawTrajectoryElement element, int caliperWidth, int spacing,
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

	private static EdgeFlawHit Measure(HObject image, int width, int height, CaliperSeed seed,
		int caliperWidth, int caliperHeight, EdgeFlawTrainOptions options)
	{
		string transition = options.EdgePolarity switch
		{
			1 => "positive",
			2 => "negative",
			3 => "all",
			_ => throw new NotSupportedException(
				$"训练边缘极性 {options.EdgePolarity} 不受支持（原厂 1 黑到白 / 2 白到黑 / 3 任意）")
		};
		double threshold = Math.Clamp(options.EdgeStrength, 1, 255);
		double phi = -(seed.AngleDeg + 90d) * Math.PI / 180d;
		double sigma = Math.Clamp(Math.Max(0.4, options.HalfKernelSize), 0.4,
			Math.Max(0.4, (caliperHeight - 1) / 6d));
		HOperatorSet.GenMeasureRectangle2(seed.CenterY, seed.CenterX, phi,
			caliperHeight / 2d, caliperWidth / 2d, width, height, "bilinear", out HTuple measure);
		try
		{
			HOperatorSet.MeasurePos(image, measure, sigma, threshold, transition, "all",
				out HTuple rows, out HTuple columns, out HTuple amplitudes, out HTuple distances);
			using (rows)
			using (columns)
			using (amplitudes)
			using (distances)
			{
				if (rows.Length == 0)
				{
					return new EdgeFlawHit(0, seed.CenterX, seed.CenterY, 0, false);
				}
				int pick = PickEdge(options.EdgePointFindMode, amplitudes.DArr, rows.Length);
				double hitX = columns.DArr[pick];
				double hitY = rows.DArr[pick];
				double radians = seed.AngleDeg * Math.PI / 180d;
				double[] gray = EdgeFlawGraySampler.Sample(image, width, height, hitX, hitY,
					-Math.Sin(radians), Math.Cos(radians));
				return new EdgeFlawHit(0, hitX, hitY, 0, true, gray);
			}
		}
		finally
		{
			HOperatorSet.CloseMeasure(measure);
			measure.Dispose();
		}
	}

	private static int PickEdge(int findMode, double[] amplitudes, int count)
	{
		switch (findMode)
		{
			case 1:
				int best = 0;
				for (int at = 1; at < count; at++)
				{
					if (Math.Abs(amplitudes[at]) > Math.Abs(amplitudes[best]))
					{
						best = at;
					}
				}
				return best;
			case 2:
				return 0;
			case 3:
				return count - 1;
			default:
				throw new NotSupportedException($"训练边缘类型 {findMode} 不受支持（原厂 1 最强 / 2 第一条 / 3 最后一条）");
		}
	}

	/// <summary>
	/// 生成原厂 <c>EDGEINSP_EDGE_POINT_PRC_RESULT</c> 结构的字节（供训练面板
	/// <c>Panel_EdgepatMatch.GetModelOutine</c>（:390-444）读取参考点/卡尺框）。
	/// 布局来自 EdgeflawAlgorithmDef.cs:75-102；总长 5,200,016 字节。
	/// </summary>
	public static byte[] BuildModelProcessResult(EdgeFlawInspModel model)
	{
		const int MaxPoints = 100000;
		const int PointCountSize = 4 + MaxPoints * 8 + MaxPoints * 4 + 4
			+ MaxPoints * 8 + MaxPoints * 4 + 4
			+ MaxPoints * 20 + MaxPoints * 8 + 4;
		byte[] data = new byte[PointCountSize];
		using MemoryStream stream = new MemoryStream(data, writable: true);
		using BinaryWriter writer = new BinaryWriter(stream);
		int count = Math.Min(model.Calipers.Count, MaxPoints);
		writer.Write(MaxPoints);
		writer.Write(new byte[MaxPoints * 8]);
		writer.Write(new byte[MaxPoints * 4]);
		writer.Write(count);
		writer.Write(new byte[MaxPoints * 8]);
		writer.Write(new byte[MaxPoints * 4]);
		writer.Write(0);
		stream.Position = 4 + MaxPoints * 8 + MaxPoints * 4 + 4 + MaxPoints * 8 + MaxPoints * 4 + 4;
		for (int i = 0; i < count; i++)
		{
			EdgeFlawCaliper caliper = model.Calipers[i];
			writer.Write((float)caliper.CenterX);
			writer.Write((float)caliper.CenterY);
			writer.Write((float)caliper.Width);
			writer.Write((float)caliper.Height);
			writer.Write((float)NormalizeAngle(caliper.AngleDeg));
		}
		stream.Position = 4 + MaxPoints * 8 + MaxPoints * 4 + 4 + MaxPoints * 8 + MaxPoints * 4 + 4
			+ MaxPoints * 20;
		for (int i = 0; i < count; i++)
		{
			writer.Write((float)model.Calipers[i].CenterX);
			writer.Write((float)model.Calipers[i].CenterY);
		}
		writer.Write(count);

		stream.Position = 4;
		for (int i = 0; i < count; i++)
		{
			EdgeFlawCaliper caliper = model.Calipers[i];
			double x = caliper.ReferenceStatus == 1 ? caliper.ReferenceX : caliper.CenterX;
			double y = caliper.ReferenceStatus == 1 ? caliper.ReferenceY : caliper.CenterY;
			writer.Write((float)x);
			writer.Write((float)y);
		}
		stream.Position = 4 + MaxPoints * 8;
		for (int i = 0; i < count; i++)
		{
			writer.Write(model.Calipers[i].ReferenceStatus);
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
			System.Runtime.InteropServices.GCHandle.Alloc(buffer, System.Runtime.InteropServices.GCHandleType.Pinned);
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
