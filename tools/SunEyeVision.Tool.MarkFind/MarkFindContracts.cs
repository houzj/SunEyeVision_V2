using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.MarkFind;

/// <summary>匹配极性（原厂 IVmMarkFind.h:23-32 PolarityEnum，逐字照搬枚举值）。</summary>
public enum PolarityEnum
{
	Polarity_No = 0x0,
	Polarity_Yes = 0x1
}

/// <summary>定位类型（原厂 IVmMarkFind.h:34-43 MarkLocationTypeEnum）。</summary>
public enum MarkLocationTypeEnum
{
	MarkLocationType_No = 0x0,
	MarkLocationType_Yes = 0x1
}

/// <summary>排序类型（原厂 IVmMarkFind.h:45-66 SortTypeEnum）。</summary>
public enum SortTypeEnum
{
	SortType_Score = 0x2,
	SortType_Angle = 0x3,
	SortType_X = 0x4,
	SortType_Y = 0x5,
	SortType_XY = 0x6,
	SortType_YX = 0x7
}

/// <summary>阈值类型（原厂 IVmMarkFind.h:68-80 MatchThresholdFlagEnum）。</summary>
public enum MatchThresholdFlagEnum
{
	MatchThresholdFlag_Auto = 0x0,
	MatchThresholdFlag_Model = 0x1,
	MatchThresholdFlag_Manual = 0x2
}

/// <summary>
/// 图形定位运行参数载体。键名逐字对齐原厂 IMVSMarkFindModuAlgorithm.xml / IVmMarkFind.h:104-446，
/// 缺省值取 Algorithm.xml（与卡库 parameters.json 一致）。
/// </summary>
public sealed class MarkFindOptions
{
	public double MinScore { get; set; } = 0.5;
	public int MaxMatchNum { get; set; } = 1;
	public PolarityEnum Polarity { get; set; } = PolarityEnum.Polarity_Yes;
	public int AngleStart { get; set; } = -45;
	public int AngleEnd { get; set; } = 45;
	public double ScaleStart { get; set; } = 1;
	public double ScaleEnd { get; set; } = 1;
	public double ScaleXStart { get; set; } = 1;
	public double ScaleXEnd { get; set; } = 1;
	public double ScaleYStart { get; set; } = 1;
	public double ScaleYEnd { get; set; } = 1;
	public MarkLocationTypeEnum MarkLocationType { get; set; } = MarkLocationTypeEnum.MarkLocationType_No;
	public int MaxOverlap { get; set; } = 80;
	public SortTypeEnum SortType { get; set; } = SortTypeEnum.SortType_Score;
	public MatchThresholdFlagEnum MatchThresholdFlag { get; set; } = MatchThresholdFlagEnum.MatchThresholdFlag_Auto;
	public int MatchThresholdHigh { get; set; } = 40;
	public bool SpotterFlag { get; set; } = false;
	public int MatchExtentRate { get; set; } = 0;
	public int TimeOut { get; set; } = 0;
	public bool OutLineEnable { get; set; } = true;
	public bool NumLimitEnable { get; set; } = false;
	public int NumLimitLow { get; set; } = 0;
	public int NumLimitHigh { get; set; } = 99999;
	public bool AngleLimitEnable { get; set; } = false;
	public double AngleLimitLow { get; set; } = -180;
	public double AngleLimitHigh { get; set; } = 180;
	public bool ScaleXLimitEnable { get; set; } = false;
	public double ScaleXLimitLow { get; set; } = 0.1;
	public double ScaleXLimitHigh { get; set; } = 10;
	public bool ScaleYLimitEnable { get; set; } = false;
	public double ScaleYLimitLow { get; set; } = 0.1;
	public double ScaleYLimitHigh { get; set; } = 10;
	public bool ScoreLimitEnable { get; set; } = false;
	public double ScoreLimitLow { get; set; } = 0;
	public double ScoreLimitHigh { get; set; } = 1;
	public bool MatchPointXLimitEnable { get; set; } = false;
	public double MatchPointXLimitLow { get; set; } = -99999;
	public double MatchPointXLimitHigh { get; set; } = 99999;
	public bool MatchPointYLimitEnable { get; set; } = false;
	public double MatchPointYLimitLow { get; set; } = -99999;
	public double MatchPointYLimitHigh { get; set; } = 99999;
	public bool BoxPointXLimitEnable { get; set; } = false;
	public double BoxPointXLimitLow { get; set; } = -99999;
	public double BoxPointXLimitHigh { get; set; } = 99999;
	public bool BoxPointYLimitEnable { get; set; } = false;
	public double BoxPointYLimitLow { get; set; } = -99999;
	public double BoxPointYLimitHigh { get; set; } = 99999;
}

/// <summary>
/// 图形定位模板（原厂 MarkFindCpp.h:275-426 IMarkFindPattern）。
/// 本仓用不透明字节承载序列化模板（原厂 ImportPattern/ExportPattern/GetPatternBuffer 口径），
/// 二进制格式未取证（CURRENT_TASK.md:270 T70），不自研解析；模板随 GetModel/ImportModel 持久化。
/// </summary>
public sealed class MarkFindPattern
{
	/// <summary>模板 magic（本仓容器标识，非原厂格式）。</summary>
	public const uint Magic = 0x4B464D53u; // "SMFK"

	public float CenterX { get; set; }

	public float CenterY { get; set; }

	public int TemplateWidth { get; set; }

	public int TemplateHeight { get; set; }

	/// <summary>MONO8 模板像素。</summary>
	public byte[] Pixels { get; set; }

	public PolarityEnum PatternPolarity { get; set; } = PolarityEnum.Polarity_Yes;

	public byte[] Serialize()
	{
		byte[] pixels = Pixels ?? Array.Empty<byte>();
		using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
		using (System.IO.BinaryWriter bw = new System.IO.BinaryWriter(ms))
		{
			bw.Write(Magic);
			bw.Write(CenterX);
			bw.Write(CenterY);
			bw.Write(TemplateWidth);
			bw.Write(TemplateHeight);
			bw.Write((int)PatternPolarity);
			bw.Write(pixels.Length);
			bw.Write(pixels);
			bw.Flush();
			return ms.ToArray();
		}
	}

	public static MarkFindPattern Deserialize(byte[] data)
	{
		if (data == null || data.Length < 24)
		{
			throw new ArgumentException("图形定位模板为空或过短", nameof(data));
		}
		using (System.IO.MemoryStream ms = new System.IO.MemoryStream(data))
		using (System.IO.BinaryReader br = new System.IO.BinaryReader(ms))
		{
			uint magic = br.ReadUInt32();
			if (magic != Magic)
			{
				throw new NotSupportedException($"图形定位模板格式不支持：0x{magic:X8}（原厂模型格式待补证，T70）");
			}
			MarkFindPattern pattern = new MarkFindPattern
			{
				CenterX = br.ReadSingle(),
				CenterY = br.ReadSingle(),
				TemplateWidth = br.ReadInt32(),
				TemplateHeight = br.ReadInt32(),
				PatternPolarity = (PolarityEnum)br.ReadInt32()
			};
			int length = br.ReadInt32();
			if (length < 0 || length > ms.Length - ms.Position)
			{
				throw new InvalidOperationException("图形定位模板像素长度非法");
			}
			pattern.Pixels = br.ReadBytes(length);
			return pattern;
		}
	}
}

/// <summary>单个匹配结果（原厂 IVmMarkFind.h:504-539 / MarkFindCpp.h:468-523 IMarkFindResultInfo）。</summary>
public sealed class MarkFindMatch
{
	public int Status { get; set; } = 1;
	public float CenterX { get; set; }
	public float CenterY { get; set; }
	public float Width { get; set; }
	public float Height { get; set; }
	public float Angle { get; set; }
	public float MatchPointX { get; set; }
	public float MatchPointY { get; set; }
	public float Score { get; set; }
	public float ScaleX { get; set; } = 1f;
	public float ScaleY { get; set; } = 1f;
	public float LineStartX { get; set; }
	public float LineStartY { get; set; }
	public float LineEndX { get; set; }
	public float LineEndY { get; set; }
	public float LineAngle { get; set; }
}

/// <summary>图形定位执行结果载体。</summary>
public sealed class MarkFindResult
{
	public int ModuStatus { get; set; }
	public int MatchNum { get; set; }
	public readonly List<MarkFindMatch> Matches = new List<MarkFindMatch>();
	public float RoiCenterX { get; set; }
	public float RoiCenterY { get; set; }
	public float RoiWidth { get; set; }
	public float RoiHeight { get; set; }
	public float RoiAngle { get; set; }
}
