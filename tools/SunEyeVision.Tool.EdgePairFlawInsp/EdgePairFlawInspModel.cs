using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SunEyeVision.Tool.EdgePairFlawInsp;

/// <summary>检测轨迹元素（原厂 EDGEINSP_TRAJ 的 line/arc 联合体口径：elem_type 1 直线 / 2 圆弧）。</summary>
internal sealed class EdgePairFlawTrajectoryElement
{
	public const int TypeLine = 1;

	public const int TypeArc = 2;

	public int ElementType;

	// 直线：起点/终点（像素中心，X=列、Y=行）。
	public double StartX;
	public double StartY;
	public double EndX;
	public double EndY;

	// 圆弧：圆心/半径/起始角/扫掠角（度，图像坐标顺时针为正）。
	public double CenterX;
	public double CenterY;
	public double Radius;
	public double StartAngleDeg;
	public double ExtentAngleDeg;
}

/// <summary>一条检测轨迹（原厂 EDGEINSP_TRAJ：最多 2048 个元素，最多 10 条轨迹）。</summary>
internal sealed class EdgePairFlawTrajectory
{
	public List<EdgePairFlawTrajectoryElement> Elements = new List<EdgePairFlawTrajectoryElement>();
}

/// <summary>
/// 训练期卡尺（几何 + 同一卡尺内的两条参考边缘点）。
///
/// 与原厂 EdgeFlaw（单边）不同，边缘对检测每个卡尺有两条参考边：
/// <see cref="Reference0X"/> / <see cref="Reference1X"/> 对应原厂
/// <c>IEdgePairFlawPatternResult::GetEdge0Point</c> / <c>GetEdge1Point</c>
/// （EdgePairFlawInspCpp.h:159-174）；<see cref="Reference0Status"/> 对应
/// <c>EDGEINSP_EDGE_PAIR_PRC_RESULT.edge_pts_status</c>（EdgeflawAlgorithmDef.cs:104-129）。
/// 训练期未找到边缘对时两个状态都为 1（原厂结果端口口径 0 正常 / 1 缺陷，
/// EdgePairFlawInspCpp.h:498-513）。
/// </summary>
internal sealed class EdgePairFlawCaliper
{
	public double CenterX;
	public double CenterY;
	public double AngleDeg;
	public double Width;
	public double Height;

	public double Reference0X;
	public double Reference0Y;
	public int Reference0Status;

	public double Reference1X;
	public double Reference1Y;
	public int Reference1Status;

	/// <summary>
	/// 训练期边缘对连线上的平均灰度（模型灰度信息，用于气泡缺陷的
	/// 「灰度合格阈值」比较与「灰度辅助检测」评分；见 VM 手册 13.5.5 气泡缺陷检测）。
	/// </summary>
	public double ReferenceGray;

	/// <summary>模型边缘对连线上等距 5 点的灰度采样（邻域评分用，见 VM 手册 13.5.5）。</summary>
	public double[] ReferenceGraySamples = new double[5];

	public bool HasReferenceGray;
}

/// <summary>
/// 本工具的模型容器（不考虑与原厂 ModelData 二进制兼容；与 EdgeFlaw 的 SEVEDG01 互不相通）。
///
/// 扩展口径（相对 SEVEDG01）：每个卡尺多带一条参考边（edge0/edge1 各一组坐标+状态），
/// 并追加宽度模型（理想宽度 + 上下限百分比）与气泡参数快照。
///
/// 字节布局（小端；所有 double 为 IEEE-754 8 字节）：
/// <code>
/// [8]  magic  "SEVEDG02"
/// [4]  int32  容器版本 = 1
/// [4]  int32  训练图宽
/// [4]  int32  训练图高
/// [4]  int32  轨迹条数 n（1..10）
/// n × 轨迹：
///      [4] int32 元素个数 m（1..2048）
///      m × 元素：
///          [4] int32 elem_type（1 直线 / 2 圆弧）
///          直线：[8] startX [8] startY [8] endX [8] endY
///          圆弧：[8] centerX [8] centerY [8] radius [8] startAngleDeg [8] extentAngleDeg
/// [4]  int32  卡尺个数 k（0..100000）
/// k × 卡尺：
///      [8] centerX [8] centerY [8] angleDeg [8] width [8] height
///      [8] reference0X [8] reference0Y [4] int32 reference0Status
///      [8] reference1X [8] reference1Y [4] int32 reference1Status
/// [8]  double 理想宽度（训练期 ModEdgePairIdealWidth）
/// [4]  int32  宽度下限百分比（训练期快照，判据口径见 Cs.xml:121-125）
/// [4]  int32  宽度上限百分比（Cs.xml:126-130）
/// [4]  int32  气泡灰度上限比例 / 下限比例 / 突变阈值 / 长度阈值 / 突变最大次数
/// [4]  int32  掩膜宽（0 = 无掩膜）
/// [4]  int32  掩膜高
/// [4]  int32  掩膜字节数
/// [n]  byte[] 掩膜（行优先，宽×高）
/// [4]  int32  灰度条数 = 卡尺个数（v2 起）
/// 每条：[4] int32 hasGray [8] 连线平均灰度 [8]×5 连线等距采样灰度
/// </code>
/// </summary>
internal sealed class EdgePairFlawInspModel
{
	public const string ContainerMagic = "SEVEDG02";

	public const int MaxTrajectoryCount = 10;

	public const int MaxElementCount = 2048;

	public const int MaxCaliperCount = 100000;

	private const int ContainerVersion = 2;

	public int TrainingWidth { get; set; }

	public int TrainingHeight { get; set; }

	public List<EdgePairFlawTrajectory> Trajectories { get; } = new List<EdgePairFlawTrajectory>();

	public List<EdgePairFlawCaliper> Calipers { get; } = new List<EdgePairFlawCaliper>();

	/// <summary>训练期理想宽度（原厂 ModEdgePairIdealWidth，Algorithm.xml:137-139）。</summary>
	public double IdealWidth { get; set; } = 30;

	/// <summary>宽度下限百分比（原厂 WidthLowOffset，Algorithm.xml:53-56；语义取 CHM 参数表「最小胶体宽度百分比」）。</summary>
	public int WidthLowPercent { get; set; } = 50;

	/// <summary>宽度上限百分比（原厂 WidthHighOffset，Algorithm.xml:57-58；语义取 CHM 参数表「最大胶体宽度百分比」）。</summary>
	public int WidthHighPercent { get; set; } = 150;

	public int BubbleHighOffset { get; set; } = 150;

	public int BubbleLowOffset { get; set; } = 75;

	public int BubbleChangeThresh { get; set; } = 25;

	public int BubbleLen { get; set; }

	public int BubbleGrayChangeNum { get; set; }

	public byte[] Mask { get; set; } = Array.Empty<byte>();

	public int MaskWidth { get; set; }

	public int MaskHeight { get; set; }

	public static bool IsContainer(byte[] data)
	{
		if (data == null || data.Length < 8)
		{
			return false;
		}
		return Encoding.ASCII.GetString(data, 0, 8) == ContainerMagic;
	}

	public byte[] Serialize()
	{
		Validate();
		using MemoryStream stream = new MemoryStream();
		using (BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
		{
			writer.Write(Encoding.ASCII.GetBytes(ContainerMagic));
			writer.Write(ContainerVersion);
			writer.Write(TrainingWidth);
			writer.Write(TrainingHeight);
			writer.Write(Trajectories.Count);
			foreach (EdgePairFlawTrajectory trajectory in Trajectories)
			{
				writer.Write(trajectory.Elements.Count);
				foreach (EdgePairFlawTrajectoryElement element in trajectory.Elements)
				{
					writer.Write(element.ElementType);
					if (element.ElementType == EdgePairFlawTrajectoryElement.TypeLine)
					{
						writer.Write(element.StartX);
						writer.Write(element.StartY);
						writer.Write(element.EndX);
						writer.Write(element.EndY);
					}
					else
					{
						writer.Write(element.CenterX);
						writer.Write(element.CenterY);
						writer.Write(element.Radius);
						writer.Write(element.StartAngleDeg);
						writer.Write(element.ExtentAngleDeg);
					}
				}
			}
			writer.Write(Calipers.Count);
			foreach (EdgePairFlawCaliper caliper in Calipers)
			{
				writer.Write(caliper.CenterX);
				writer.Write(caliper.CenterY);
				writer.Write(caliper.AngleDeg);
				writer.Write(caliper.Width);
				writer.Write(caliper.Height);
				writer.Write(caliper.Reference0X);
				writer.Write(caliper.Reference0Y);
				writer.Write(caliper.Reference0Status);
				writer.Write(caliper.Reference1X);
				writer.Write(caliper.Reference1Y);
				writer.Write(caliper.Reference1Status);
			}
			writer.Write(IdealWidth);
			writer.Write(WidthLowPercent);
			writer.Write(WidthHighPercent);
			writer.Write(BubbleHighOffset);
			writer.Write(BubbleLowOffset);
			writer.Write(BubbleChangeThresh);
			writer.Write(BubbleLen);
			writer.Write(BubbleGrayChangeNum);
			writer.Write(MaskWidth);
			writer.Write(MaskHeight);
			writer.Write(Mask?.Length ?? 0);
			if (Mask != null && Mask.Length > 0)
			{
				writer.Write(Mask);
			}
			// v2：逐卡尺模型边缘对平均灰度（气泡判据 / 灰度辅助检测用）。
			writer.Write(Calipers.Count);
			foreach (EdgePairFlawCaliper caliper in Calipers)
			{
				writer.Write(caliper.HasReferenceGray ? 1 : 0);
				writer.Write(caliper.HasReferenceGray ? caliper.ReferenceGray : 0d);
				for (int at = 0; at < 5; at++)
				{
					writer.Write(caliper.HasReferenceGray ? caliper.ReferenceGraySamples[at] : 0d);
				}
			}
		}
		return stream.ToArray();
	}

	public static EdgePairFlawInspModel Deserialize(byte[] data)
	{
		if (!IsContainer(data))
		{
			throw new InvalidOperationException(
				"模型字节不是边缘对模型缺陷检测容器（缺少 SEVEDG02 魔数；SEVEDG01 属边缘模型缺陷检测）");
		}
		EdgePairFlawInspModel model = new EdgePairFlawInspModel();
		using MemoryStream stream = new MemoryStream(data, writable: false);
		using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
		reader.ReadBytes(8);
		int version = reader.ReadInt32();
		if (version != ContainerVersion && version != 1)
		{
			throw new InvalidOperationException($"边缘对模型缺陷检测模型版本 {version} 不受支持（当前 {ContainerVersion}）");
		}
		model.TrainingWidth = reader.ReadInt32();
		model.TrainingHeight = reader.ReadInt32();
		if (model.TrainingWidth <= 0 || model.TrainingHeight <= 0)
		{
			throw new InvalidOperationException($"模型训练图尺寸无效：{model.TrainingWidth}x{model.TrainingHeight}");
		}
		int trajectoryCount = reader.ReadInt32();
		if (trajectoryCount < 1 || trajectoryCount > MaxTrajectoryCount)
		{
			throw new InvalidOperationException($"模型轨迹条数 {trajectoryCount} 超出范围 1..{MaxTrajectoryCount}");
		}
		for (int i = 0; i < trajectoryCount; i++)
		{
			EdgePairFlawTrajectory trajectory = new EdgePairFlawTrajectory();
			int elementCount = reader.ReadInt32();
			if (elementCount < 1 || elementCount > MaxElementCount)
			{
				throw new InvalidOperationException($"模型第 {i} 条轨迹的元素个数 {elementCount} 超出范围 1..{MaxElementCount}");
			}
			for (int j = 0; j < elementCount; j++)
			{
				EdgePairFlawTrajectoryElement element = new EdgePairFlawTrajectoryElement
				{
					ElementType = reader.ReadInt32()
				};
				if (element.ElementType == EdgePairFlawTrajectoryElement.TypeLine)
				{
					element.StartX = reader.ReadDouble();
					element.StartY = reader.ReadDouble();
					element.EndX = reader.ReadDouble();
					element.EndY = reader.ReadDouble();
				}
				else if (element.ElementType == EdgePairFlawTrajectoryElement.TypeArc)
				{
					element.CenterX = reader.ReadDouble();
					element.CenterY = reader.ReadDouble();
					element.Radius = reader.ReadDouble();
					element.StartAngleDeg = reader.ReadDouble();
					element.ExtentAngleDeg = reader.ReadDouble();
				}
				else
				{
					throw new InvalidOperationException($"模型轨迹元素类型 {element.ElementType} 不受支持（1 直线 / 2 圆弧）");
				}
				trajectory.Elements.Add(element);
			}
			model.Trajectories.Add(trajectory);
		}
		int caliperCount = reader.ReadInt32();
		if (caliperCount < 0 || caliperCount > MaxCaliperCount)
		{
			throw new InvalidOperationException($"模型卡尺个数 {caliperCount} 超出范围 0..{MaxCaliperCount}");
		}
		for (int i = 0; i < caliperCount; i++)
		{
			model.Calipers.Add(new EdgePairFlawCaliper
			{
				CenterX = reader.ReadDouble(),
				CenterY = reader.ReadDouble(),
				AngleDeg = reader.ReadDouble(),
				Width = reader.ReadDouble(),
				Height = reader.ReadDouble(),
				Reference0X = reader.ReadDouble(),
				Reference0Y = reader.ReadDouble(),
				Reference0Status = reader.ReadInt32(),
				Reference1X = reader.ReadDouble(),
				Reference1Y = reader.ReadDouble(),
				Reference1Status = reader.ReadInt32()
			});
		}
		model.IdealWidth = reader.ReadDouble();
		model.WidthLowPercent = reader.ReadInt32();
		model.WidthHighPercent = reader.ReadInt32();
		model.BubbleHighOffset = reader.ReadInt32();
		model.BubbleLowOffset = reader.ReadInt32();
		model.BubbleChangeThresh = reader.ReadInt32();
		model.BubbleLen = reader.ReadInt32();
		model.BubbleGrayChangeNum = reader.ReadInt32();
		model.MaskWidth = reader.ReadInt32();
		model.MaskHeight = reader.ReadInt32();
		int maskLength = reader.ReadInt32();
		if (maskLength < 0)
		{
			throw new InvalidOperationException($"模型掩膜长度 {maskLength} 无效");
		}
		if (maskLength > 0)
		{
			model.Mask = reader.ReadBytes(maskLength);
			if (model.Mask.Length != maskLength)
			{
				throw new InvalidOperationException("模型掩膜字节被截断");
			}
		}
		if (version >= 2)
		{
			int grayCount = reader.ReadInt32();
			if (grayCount != model.Calipers.Count)
			{
				throw new InvalidOperationException(
					$"模型灰度条数 {grayCount} 与卡尺个数 {model.Calipers.Count} 不一致");
			}
			for (int i = 0; i < grayCount; i++)
			{
				EdgePairFlawCaliper caliper = model.Calipers[i];
				caliper.HasReferenceGray = reader.ReadInt32() != 0;
				caliper.ReferenceGray = reader.ReadDouble();
				for (int at = 0; at < 5; at++)
				{
					caliper.ReferenceGraySamples[at] = reader.ReadDouble();
				}
			}
		}
		if (stream.Position != stream.Length)
		{
			throw new InvalidOperationException("模型容器尾部存在未消费字节，拒绝按旧格式解释");
		}
		model.Validate();
		return model;
	}

	public void Validate()
	{
		if (TrainingWidth <= 0 || TrainingHeight <= 0)
		{
			throw new InvalidOperationException($"模型训练图尺寸无效：{TrainingWidth}x{TrainingHeight}");
		}
		if (Trajectories.Count < 1 || Trajectories.Count > MaxTrajectoryCount)
		{
			throw new InvalidOperationException($"模型轨迹条数 {Trajectories.Count} 超出范围 1..{MaxTrajectoryCount}");
		}
		foreach (EdgePairFlawTrajectory trajectory in Trajectories)
		{
			if (trajectory.Elements.Count < 1 || trajectory.Elements.Count > MaxElementCount)
			{
				throw new InvalidOperationException($"模型轨迹元素个数 {trajectory.Elements.Count} 超出范围 1..{MaxElementCount}");
			}
			foreach (EdgePairFlawTrajectoryElement element in trajectory.Elements)
			{
				if (element.ElementType == EdgePairFlawTrajectoryElement.TypeLine)
				{
					RequireFinite(element.StartX, "轨迹起点 X");
					RequireFinite(element.StartY, "轨迹起点 Y");
					RequireFinite(element.EndX, "轨迹终点 X");
					RequireFinite(element.EndY, "轨迹终点 Y");
				}
				else
				{
					RequireFinite(element.CenterX, "圆弧圆心 X");
					RequireFinite(element.CenterY, "圆弧圆心 Y");
					RequireFinite(element.Radius, "圆弧半径");
					RequireFinite(element.StartAngleDeg, "圆弧起始角");
					RequireFinite(element.ExtentAngleDeg, "圆弧扫掠角");
				}
			}
		}
		foreach (EdgePairFlawCaliper caliper in Calipers)
		{
			RequireFinite(caliper.CenterX, "卡尺中心 X");
			RequireFinite(caliper.CenterY, "卡尺中心 Y");
			RequireFinite(caliper.AngleDeg, "卡尺角度");
			RequireFinite(caliper.Width, "卡尺宽");
			RequireFinite(caliper.Height, "卡尺高");
			RequireFinite(caliper.Reference0X, "参考边0 X");
			RequireFinite(caliper.Reference0Y, "参考边0 Y");
			RequireFinite(caliper.Reference1X, "参考边1 X");
			RequireFinite(caliper.Reference1Y, "参考边1 Y");
			if (caliper.Width <= 0 || caliper.Height <= 0)
			{
				throw new InvalidOperationException($"模型卡尺尺寸非正：{caliper.Width}x{caliper.Height}");
			}
			if (caliper.Reference0Status != 0 && caliper.Reference0Status != 1)
			{
				throw new InvalidOperationException($"模型参考边0状态 {caliper.Reference0Status} 不是 0/1");
			}
			if (caliper.Reference1Status != 0 && caliper.Reference1Status != 1)
			{
				throw new InvalidOperationException($"模型参考边1状态 {caliper.Reference1Status} 不是 0/1");
			}
		}
		if (Calipers.Count > MaxCaliperCount)
		{
			throw new InvalidOperationException($"模型卡尺个数 {Calipers.Count} 超过上限 {MaxCaliperCount}");
		}
		RequireFinite(IdealWidth, "理想宽度");
		if (IdealWidth <= 0)
		{
			throw new InvalidOperationException($"模型理想宽度非正：{IdealWidth}");
		}
		if (Mask != null && Mask.Length > 0 && MaskWidth > 0 &&
			(MaskHeight <= 0 || MaskWidth * MaskHeight != Mask.Length))
		{
			throw new InvalidOperationException(
				$"模型掩膜尺寸与字节数不一致：{MaskWidth}x{MaskHeight}，{Mask.Length} 字节");
		}
	}

	private static void RequireFinite(double value, string name)
	{
		if (double.IsNaN(value) || double.IsInfinity(value))
		{
			throw new InvalidOperationException($"模型字段 {name} 不是有限数：{value}");
		}
	}
}
