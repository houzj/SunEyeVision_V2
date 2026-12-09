using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SunEyeVision.Tool.EdgeFlawInsp;

/// <summary>检测轨迹元素（原厂 EDGEINSP_TRAJ 的 line/arc 联合体口径：elem_type 1 直线 / 2 圆弧）。</summary>
internal sealed class EdgeFlawTrajectoryElement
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
internal sealed class EdgeFlawTrajectory
{
	public List<EdgeFlawTrajectoryElement> Elements = new List<EdgeFlawTrajectoryElement>();
}

/// <summary>
/// 训练期卡尺（几何 + 参考边缘点）。执行期直接沿用该卡尺几何重新求边，
/// 因此原厂 CaliperBox / CaliperIdeaPoint 的输出与训练位置一一对应，
/// DefectCaliperStart/End 也是该列表的下标（IMVSEdgeFlawInspModu.xml:91-108）。
/// </summary>
internal sealed class EdgeFlawCaliper
{
	public double CenterX;
	public double CenterY;
	public double AngleDeg;
	public double Width;
	public double Height;

	/// <summary>训练参考边缘点；<see cref="ReferenceStatus"/>=0 时该点不可用（训练未找到边缘）。</summary>
	public double ReferenceX;
	public double ReferenceY;
	public int ReferenceStatus;

	/// <summary>
	/// 训练参考边两侧灰度采样（沿轨迹法向）：[0]=-1px [1]=-2px [2]=+1px [3]=+2px。
	/// 原厂「灰度辅助检测」用建模时的理想边缘灰度信息给候选边评分
	/// （VM 用户手册 13.5.4「灰度辅助检测」：平均灰度与灰度邻域评分各占 0.5 权重）。
	/// <see cref="HasReferenceGray"/>=false 时（旧版模型）不做灰度评分。
	/// </summary>
	public double[] ReferenceGray = new double[4];

	public bool HasReferenceGray;
}

/// <summary>
/// 本工具的模型容器（不考虑与原厂 ModelData 二进制兼容）。
///
/// 字节布局（小端；所有 double 为 IEEE-754 8 字节）：
/// <code>
/// [8]  magic  "SEVEDG01"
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
///      [8] referenceX [8] referenceY [4] int32 referenceStatus
/// [4]  int32  掩膜宽（0 = 无掩膜）
/// [4]  int32  掩膜高
/// [4]  int32  掩膜字节数
/// [n]  byte[] 掩膜（行优先，宽×高）
/// [4]  int32  灰度采样条数 = 卡尺个数（v2 起）
/// 每条：[4] int32 hasGray [8] g[-1px] [8] g[-2px] [8] g[+1px] [8] g[+2px]
/// </code>
/// </summary>
internal sealed class EdgeFlawInspModel
{
	public const string ContainerMagic = "SEVEDG01";

	public const int MaxTrajectoryCount = 10;

	public const int MaxElementCount = 2048;

	public const int MaxCaliperCount = 100000;

	private const int ContainerVersion = 2;

	public int TrainingWidth { get; set; }

	public int TrainingHeight { get; set; }

	public List<EdgeFlawTrajectory> Trajectories { get; } = new List<EdgeFlawTrajectory>();

	public List<EdgeFlawCaliper> Calipers { get; } = new List<EdgeFlawCaliper>();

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
			byte[] magic = Encoding.ASCII.GetBytes(ContainerMagic);
			writer.Write(magic);
			writer.Write(ContainerVersion);
			writer.Write(TrainingWidth);
			writer.Write(TrainingHeight);
			writer.Write(Trajectories.Count);
			foreach (EdgeFlawTrajectory trajectory in Trajectories)
			{
				writer.Write(trajectory.Elements.Count);
				foreach (EdgeFlawTrajectoryElement element in trajectory.Elements)
				{
					writer.Write(element.ElementType);
					if (element.ElementType == EdgeFlawTrajectoryElement.TypeLine)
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
			foreach (EdgeFlawCaliper caliper in Calipers)
			{
				writer.Write(caliper.CenterX);
				writer.Write(caliper.CenterY);
				writer.Write(caliper.AngleDeg);
				writer.Write(caliper.Width);
				writer.Write(caliper.Height);
				writer.Write(caliper.ReferenceX);
				writer.Write(caliper.ReferenceY);
				writer.Write(caliper.ReferenceStatus);
			}
			writer.Write(MaskWidth);
			writer.Write(MaskHeight);
			writer.Write(Mask?.Length ?? 0);
			if (Mask != null && Mask.Length > 0)
			{
				writer.Write(Mask);
			}
			// v2：逐卡尺参考边灰度采样（原厂「灰度辅助检测」建模灰度信息）。
			writer.Write(Calipers.Count);
			foreach (EdgeFlawCaliper caliper in Calipers)
			{
				writer.Write(caliper.HasReferenceGray ? 1 : 0);
				for (int at = 0; at < 4; at++)
				{
					writer.Write(caliper.HasReferenceGray ? caliper.ReferenceGray[at] : 0d);
				}
			}
		}
		return stream.ToArray();
	}

	public static EdgeFlawInspModel Deserialize(byte[] data)
	{
		if (!IsContainer(data))
		{
			throw new InvalidOperationException("模型字节不是边缘模型缺陷检测容器（缺少 SEVEDG01 魔数）");
		}
		EdgeFlawInspModel model = new EdgeFlawInspModel();
		using MemoryStream stream = new MemoryStream(data, writable: false);
		using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
		reader.ReadBytes(8);
		int version = reader.ReadInt32();
		if (version != ContainerVersion && version != 1)
		{
			throw new InvalidOperationException($"边缘模型缺陷检测模型版本 {version} 不受支持（当前 {ContainerVersion}）");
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
			EdgeFlawTrajectory trajectory = new EdgeFlawTrajectory();
			int elementCount = reader.ReadInt32();
			if (elementCount < 1 || elementCount > MaxElementCount)
			{
				throw new InvalidOperationException($"模型第 {i} 条轨迹的元素个数 {elementCount} 超出范围 1..{MaxElementCount}");
			}
			for (int j = 0; j < elementCount; j++)
			{
				EdgeFlawTrajectoryElement element = new EdgeFlawTrajectoryElement
				{
					ElementType = reader.ReadInt32()
				};
				if (element.ElementType == EdgeFlawTrajectoryElement.TypeLine)
				{
					element.StartX = reader.ReadDouble();
					element.StartY = reader.ReadDouble();
					element.EndX = reader.ReadDouble();
					element.EndY = reader.ReadDouble();
				}
				else if (element.ElementType == EdgeFlawTrajectoryElement.TypeArc)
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
			model.Calipers.Add(new EdgeFlawCaliper
			{
				CenterX = reader.ReadDouble(),
				CenterY = reader.ReadDouble(),
				AngleDeg = reader.ReadDouble(),
				Width = reader.ReadDouble(),
				Height = reader.ReadDouble(),
				ReferenceX = reader.ReadDouble(),
				ReferenceY = reader.ReadDouble(),
				ReferenceStatus = reader.ReadInt32()
			});
		}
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
					$"模型灰度采样条数 {grayCount} 与卡尺个数 {model.Calipers.Count} 不一致");
			}
			for (int i = 0; i < grayCount; i++)
			{
				EdgeFlawCaliper caliper = model.Calipers[i];
				caliper.HasReferenceGray = reader.ReadInt32() != 0;
				for (int at = 0; at < 4; at++)
				{
					caliper.ReferenceGray[at] = reader.ReadDouble();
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
		foreach (EdgeFlawTrajectory trajectory in Trajectories)
		{
			if (trajectory.Elements.Count < 1 || trajectory.Elements.Count > MaxElementCount)
			{
				throw new InvalidOperationException($"模型轨迹元素个数 {trajectory.Elements.Count} 超出范围 1..{MaxElementCount}");
			}
			foreach (EdgeFlawTrajectoryElement element in trajectory.Elements)
			{
				if (element.ElementType == EdgeFlawTrajectoryElement.TypeLine)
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
		foreach (EdgeFlawCaliper caliper in Calipers)
		{
			RequireFinite(caliper.CenterX, "卡尺中心 X");
			RequireFinite(caliper.CenterY, "卡尺中心 Y");
			RequireFinite(caliper.AngleDeg, "卡尺角度");
			RequireFinite(caliper.Width, "卡尺宽");
			RequireFinite(caliper.Height, "卡尺高");
			RequireFinite(caliper.ReferenceX, "参考边 X");
			RequireFinite(caliper.ReferenceY, "参考边 Y");
			if (caliper.Width <= 0 || caliper.Height <= 0)
			{
				throw new InvalidOperationException($"模型卡尺尺寸非正：{caliper.Width}x{caliper.Height}");
			}
			if (caliper.ReferenceStatus != 0 && caliper.ReferenceStatus != 1)
			{
				throw new InvalidOperationException($"模型参考边状态 {caliper.ReferenceStatus} 不是 0/1");
			}
		}
		if (Calipers.Count > MaxCaliperCount)
		{
			throw new InvalidOperationException($"模型卡尺个数 {Calipers.Count} 超过上限 {MaxCaliperCount}");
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
