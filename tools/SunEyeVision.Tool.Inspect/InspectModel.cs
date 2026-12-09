using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SunEyeVision.Tool.Inspect;

/// <summary>
/// 本工具的检测模型容器（**不复刻**原厂 <c>AddInspModelData</c> 的二进制，原厂那部分是 SDK 私有模型）。
///
/// 语义对齐训练面板（InspectPanel.xaml.cs:348-360 写 AddMatchModelData / SkipHpMatch / AddInspModelData /
/// SetFixPoint / SetROIData；FeaturepatMatchCompatible.cs:50-71 用托管 CreateModel 生成匹配模型）：
/// 缺陷模型 = 「定位模型（可选）+ 训练区域（ROI）+ 训练区域参考图 + 区域内的屏蔽掩膜」。
///
/// 字节布局（小端；double 为 IEEE-754 8 字节；字符串/像素均为 UTF-8 无关的裸字节）：
/// <code>
/// [8]   magic "SEVEINS1"
/// [4]   int32  容器版本 = 1
/// [4]   int32  训练图宽
/// [4]   int32  训练图高
/// [8*5] double 训练 ROI：centerX, centerY, width, height, angleDeg（训练图像素坐标）
/// [8*2] double 基准点：fixPointX, fixPointY（训练图像素坐标；无定位模型时为 ROI 中心）
/// [4]   int32  匹配模型字节数（0 = 无匹配模型，表示不做定位）
/// [n]   byte[] 匹配模型（HALCON serialize_ncc_model 的序列化项）
/// [8*4] double 匹配框几何：boxWidth, boxHeight, offsetRow, offsetColumn（相对基准点，未旋转）
/// [4]   int32  训练期匹配极性（0/1；NCC 的 metric 是建模期属性，运行页改值不改变已训练模型）
/// [4]   int32  参考图宽
/// [4]   int32  参考图高
/// [m]   byte[] 参考图像素（Mono8，按训练 ROI 旋转对齐后取出的轴对齐小块，宽×高）
/// [4]   int32  掩膜字节数（0 = 无掩膜；非 0 时必须等于 参考图宽×高）
/// [k]   byte[] 掩膜（非 0 = 参与检测，见 <see cref="InspectModel.Mask"/>）
/// </code>
/// </summary>
internal sealed class InspectModel
{
	public const string ContainerMagic = "SEVEINS1";

	public const int ContainerVersion = 1;

	public int TrainingWidth { get; set; }

	public int TrainingHeight { get; set; }

	public double RoiCenterX { get; set; }

	public double RoiCenterY { get; set; }

	public double RoiWidth { get; set; }

	public double RoiHeight { get; set; }

	public double RoiAngleDeg { get; set; }

	public double FixPointX { get; set; }

	public double FixPointY { get; set; }

	/// <summary>匹配模型（HALCON 序列化 NCC 模型）；null = 训练时未建定位模型。</summary>
	public byte[] MatchModel { get; set; }

	public double MatchBoxWidth { get; set; }

	public double MatchBoxHeight { get; set; }

	public double MatchOffsetRow { get; set; }

	public double MatchOffsetColumn { get; set; }

	public int MatchPolarity { get; set; } = 1;

	public int RefWidth { get; set; }

	public int RefHeight { get; set; }

	public byte[] RefPixels { get; set; } = Array.Empty<byte>();

	/// <summary>
	/// 训练区域掩膜（可选，长度 = RefWidth×RefHeight）。
	/// 口径：**非 0 = 参与检测**（掩膜为「检测区」而不是「屏蔽区」），与输入端口 InputMask 的合成见
	/// <see cref="InspectAlgorithm"/>。原厂该二进制布局未公开，本方按此口径实现并测试。
	/// </summary>
	public byte[] Mask { get; set; } = Array.Empty<byte>();

	public bool HasMatchModel => MatchModel != null && MatchModel.Length > 0;

	public static bool IsContainer(byte[] data)
	{
		if (data == null || data.Length < 8)
		{
			return false;
		}
		return Encoding.ASCII.GetString(data, 0, 8) == ContainerMagic;
	}

	public void Validate()
	{
		if (TrainingWidth <= 0 || TrainingHeight <= 0)
		{
			throw new InvalidOperationException($"缺陷检测模型训练图尺寸无效：{TrainingWidth}×{TrainingHeight}");
		}
		if (!(RoiWidth >= 1) || !(RoiHeight >= 1))
		{
			throw new InvalidOperationException($"缺陷检测模型训练区域无效：{RoiWidth}×{RoiHeight}");
		}
		if (RefWidth <= 0 || RefHeight <= 0)
		{
			throw new InvalidOperationException($"缺陷检测模型参考图尺寸无效：{RefWidth}×{RefHeight}");
		}
		if (RefPixels == null || RefPixels.Length != RefWidth * RefHeight)
		{
			throw new InvalidOperationException(
				$"缺陷检测模型参考图字节数不匹配：期望 {RefWidth * RefHeight}，实际 {RefPixels?.Length ?? 0}");
		}
		if (Mask != null && Mask.Length != 0 && Mask.Length != RefWidth * RefHeight)
		{
			throw new InvalidOperationException(
				$"缺陷检测模型掩膜字节数不匹配：期望 {RefWidth * RefHeight}，实际 {Mask.Length}");
		}
		if (HasMatchModel && (MatchBoxWidth <= 0 || MatchBoxHeight <= 0))
		{
			throw new InvalidOperationException("缺陷检测模型带定位模型，但匹配框尺寸无效");
		}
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
			writer.Write(RoiCenterX);
			writer.Write(RoiCenterY);
			writer.Write(RoiWidth);
			writer.Write(RoiHeight);
			writer.Write(RoiAngleDeg);
			writer.Write(FixPointX);
			writer.Write(FixPointY);
			writer.Write(MatchModel?.Length ?? 0);
			if (MatchModel != null && MatchModel.Length != 0)
			{
				writer.Write(MatchModel);
			}
			writer.Write(MatchBoxWidth);
			writer.Write(MatchBoxHeight);
			writer.Write(MatchOffsetRow);
			writer.Write(MatchOffsetColumn);
			writer.Write(MatchPolarity);
			writer.Write(RefWidth);
			writer.Write(RefHeight);
			writer.Write(RefPixels);
			writer.Write(Mask?.Length ?? 0);
			if (Mask != null && Mask.Length != 0)
			{
				writer.Write(Mask);
			}
		}
		return stream.ToArray();
	}

	public static InspectModel Deserialize(byte[] data)
	{
		if (!IsContainer(data))
		{
			throw new InvalidOperationException("模型字节不是本方缺陷检测容器（缺少 SEVEINS1 头），请重新训练模型");
		}
		using MemoryStream stream = new MemoryStream(data, writable: false);
		using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8);
		try
		{
			reader.ReadBytes(8);
			int version = reader.ReadInt32();
			if (version != ContainerVersion)
			{
				throw new InvalidOperationException(
					$"缺陷检测模型容器版本不支持：{version}（本方只支持 {ContainerVersion}）");
			}
			InspectModel model = new InspectModel
			{
				TrainingWidth = reader.ReadInt32(),
				TrainingHeight = reader.ReadInt32(),
				RoiCenterX = reader.ReadDouble(),
				RoiCenterY = reader.ReadDouble(),
				RoiWidth = reader.ReadDouble(),
				RoiHeight = reader.ReadDouble(),
				RoiAngleDeg = reader.ReadDouble(),
				FixPointX = reader.ReadDouble(),
				FixPointY = reader.ReadDouble()
			};
			int matchLength = reader.ReadInt32();
			if (matchLength < 0 || stream.Position + matchLength > data.Length)
			{
				throw new InvalidOperationException($"缺陷检测模型匹配模型长度越界：{matchLength}");
			}
			model.MatchModel = matchLength == 0 ? null : reader.ReadBytes(matchLength);
			model.MatchBoxWidth = reader.ReadDouble();
			model.MatchBoxHeight = reader.ReadDouble();
			model.MatchOffsetRow = reader.ReadDouble();
			model.MatchOffsetColumn = reader.ReadDouble();
			model.MatchPolarity = reader.ReadInt32();
			model.RefWidth = reader.ReadInt32();
			model.RefHeight = reader.ReadInt32();
			int refLength = checked(model.RefWidth * model.RefHeight);
			if (refLength <= 0 || stream.Position + refLength > data.Length)
			{
				throw new InvalidOperationException($"缺陷检测模型参考图长度越界：{refLength}");
			}
			model.RefPixels = reader.ReadBytes(refLength);
			int maskLength = reader.ReadInt32();
			if (maskLength < 0 || stream.Position + maskLength > data.Length)
			{
				throw new InvalidOperationException($"缺陷检测模型掩膜长度越界：{maskLength}");
			}
			model.Mask = maskLength == 0 ? Array.Empty<byte>() : reader.ReadBytes(maskLength);
			model.Validate();
			return model;
		}
		catch (EndOfStreamException ex)
		{
			throw new InvalidOperationException("缺陷检测模型容器被截断，无法解析", ex);
		}
	}
}

/// <summary>
/// 训练图列表容器（训练面板 → 模块的输入，对应原厂 <c>AddInspModelData</c> 槽位）。
///
/// 原厂的 AddInspModelData 是 SDK 训练出来的检测模型（二进制格式未公开），本方改为传「训练图 + 尺寸」，
/// 由工具在 <see cref="InspectTrainer"/> 里按同一算法口径建模型 —— 这样批量训练页选多少张 OK 图，
/// 参考块就按同样多的图做统计，训练口径没有藏在二进制里。
///
/// 字节布局（小端）：
/// <code>
/// [8] magic "SEVEITR1"
/// [4] int32 版本 = 1
/// [4] int32 图像张数 n（1..1000）
/// n × { [4] 宽 [4] 高 [4] 像素格式（0 = Mono8，其它拒绝）[4] 字节数 [m] 像素 }
/// </code>
/// </summary>
internal sealed class InspectTrainImages
{
	public const string ContainerMagic = "SEVEITR1";

	public const int ContainerVersion = 1;

	public const int MaxImageCount = 1000;

	public sealed class Frame
	{
		public int Width;
		public int Height;
		public byte[] Pixels;
	}

	public List<Frame> Frames { get; } = new List<Frame>();

	public byte[] Serialize()
	{
		Validate();
		using MemoryStream stream = new MemoryStream();
		using (BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
		{
			writer.Write(Encoding.ASCII.GetBytes(ContainerMagic));
			writer.Write(ContainerVersion);
			writer.Write(Frames.Count);
			foreach (Frame frame in Frames)
			{
				writer.Write(frame.Width);
				writer.Write(frame.Height);
				writer.Write(0);
				writer.Write(frame.Pixels.Length);
				writer.Write(frame.Pixels);
			}
		}
		return stream.ToArray();
	}

	public void Validate()
	{
		if (Frames.Count == 0)
		{
			throw new InvalidOperationException("缺陷检测训练图列表为空");
		}
		if (Frames.Count > MaxImageCount)
		{
			throw new InvalidOperationException($"缺陷检测训练图数量 {Frames.Count} 超出上限 {MaxImageCount}");
		}
		foreach (Frame frame in Frames)
		{
			if (frame.Width <= 0 || frame.Height <= 0)
			{
				throw new InvalidOperationException($"缺陷检测训练图尺寸无效：{frame.Width}×{frame.Height}");
			}
			if (frame.Pixels == null || frame.Pixels.Length != frame.Width * frame.Height)
			{
				throw new InvalidOperationException(
					$"缺陷检测训练图像素数不匹配：期望 {frame.Width * frame.Height}，实际 {frame.Pixels?.Length ?? 0}");
			}
		}
	}

	public static bool IsContainer(byte[] data)
	{
		if (data == null || data.Length < 8)
		{
			return false;
		}
		return Encoding.ASCII.GetString(data, 0, 8) == ContainerMagic;
	}

	public static InspectTrainImages Deserialize(byte[] data)
	{
		if (!IsContainer(data))
		{
			throw new InvalidOperationException(
				"训练图字节不是本方容器（缺少 SEVEITR1 头）：请重新在训练页创建模型");
		}
		using MemoryStream stream = new MemoryStream(data, writable: false);
		using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8);
		InspectTrainImages images = new InspectTrainImages();
		try
		{
			reader.ReadBytes(8);
			int version = reader.ReadInt32();
			if (version != ContainerVersion)
			{
				throw new InvalidOperationException($"训练图容器版本不支持：{version}");
			}
			int count = reader.ReadInt32();
			if (count <= 0 || count > MaxImageCount)
			{
				throw new InvalidOperationException($"训练图张数无效：{count}");
			}
			for (int index = 0; index < count; index++)
			{
				Frame frame = new Frame
				{
					Width = reader.ReadInt32(),
					Height = reader.ReadInt32()
				};
				int pixelFormat = reader.ReadInt32();
				if (pixelFormat != 0)
				{
					throw new InvalidOperationException($"训练图第 {index + 1} 张不是 Mono8（像素格式 {pixelFormat}）");
				}
				int length = reader.ReadInt32();
				if (length <= 0 || stream.Position + length > data.Length)
				{
					throw new InvalidOperationException($"训练图第 {index + 1} 张字节数越界：{length}");
				}
				frame.Pixels = reader.ReadBytes(length);
				images.Frames.Add(frame);
			}
			images.Validate();
			return images;
		}
		catch (EndOfStreamException ex)
		{
			throw new InvalidOperationException("训练图容器被截断，无法解析", ex);
		}
	}
}
