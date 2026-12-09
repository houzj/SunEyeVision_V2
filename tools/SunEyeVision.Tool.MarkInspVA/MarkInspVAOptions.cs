using System;

namespace SunEyeVision.Tool.MarkInspVA;

/// <summary>
/// VA 字符缺陷检测参数快照。默认值全部取自
/// modules/DefectDetection/IMVSMarkInspModuVA/IMVSMarkInspModuVAAlgorithm.xml:3-166（真源）。
/// 枚举值域取自 IMVSMarkInspModuVAAlgorithmTab.xml：TextPolarity 0 暗字/亮底、1 亮字/暗底（:267-286）；
/// SegmentMode 0 按行 / 1 按词 / 2 按字符（:289-310）；FlawType 1 亮 / 2 暗 / 3 亮暗（:706-732）。
/// </summary>
public sealed class MarkInspVAOptions
{
	public int MinCharArea { get; set; } = 10;

	public int MinCharWidth { get; set; } = 10;

	public double BinarizeScale { get; set; } = 0.4;

	public int BinarizeWinSize { get; set; } = 15;

	public int HardThreshold { get; set; } = 128;

	public int TextPolarity { get; set; }

	public int SegmentMode { get; set; }

	public int PyramidScaleFlag { get; set; } = 1;

	public int PyramidScaleFine { get; set; } = 1;

	public int PyramidScaleRough { get; set; } = 3;

	public int EdgeThresholdFlag { get; set; } = 1;

	public int EdgeThreshold { get; set; } = 20;

	public int FlawType { get; set; } = 3;

	public int BrightThreshold { get; set; } = 20;

	public int DarkThreshold { get; set; } = 20;

	public double BrightVarScale { get; set; } = 0.1;

	public double DarkVarScale { get; set; } = 0.1;

	public double EdgeTolerance { get; set; }

	public double BlobMinArea { get; set; } = 12;

	public double ExactMatchMinScore { get; set; } = 0.5;

	public double ExactMatchAngleStart { get; set; } = -180;

	public double ExactMatchAngleEnd { get; set; } = 180;

	public double ExactMatchScaleXStart { get; set; } = 1;

	public double ExactMatchScaleXEnd { get; set; } = 1;

	public double ExactMatchScaleYStart { get; set; } = 1;

	public double ExactMatchScaleYEnd { get; set; } = 1;

	public int ExactMatchMatchThresholdFlag { get; set; }

	public double ExactMatchMatchThresholdHigh { get; set; } = 30;

	public bool ExactMatchCorrectFlag { get; set; } = true;

	public double ExactMatchToleranceX { get; set; } = 1.2;

	public double ExactMatchToleranceY { get; set; } = 1.2;

	public double RoughMatchMinScore { get; set; } = 0.4;

	public int RoughMatchPolarity { get; set; } = 1;

	public double RoughMatchAngleStart { get; set; } = -180;

	public double RoughMatchAngleEnd { get; set; } = 180;

	public double RoughMatchScaleXStart { get; set; } = 1;

	public double RoughMatchScaleXEnd { get; set; } = 1;

	public double RoughMatchScaleYStart { get; set; } = 1;

	public double RoughMatchScaleYEnd { get; set; } = 1;

	public int RoughMatchMatchThresholdFlag { get; set; }

	public double RoughMatchMatchThresholdHigh { get; set; } = 40;

	public void Validate()
	{
		if (FlawType < 1 || FlawType > 3)
		{
			throw new NotSupportedException($"VA 字符缺陷检测 FlawType={FlawType} 不在 1..3（亮/暗/亮暗缺陷）");
		}
		if (TextPolarity != 0 && TextPolarity != 1)
		{
			throw new NotSupportedException($"VA 字符缺陷检测 TextPolarity={TextPolarity} 不在 0/1");
		}
		if (SegmentMode < 0 || SegmentMode > 2)
		{
			throw new NotSupportedException($"VA 字符缺陷检测 SegmentMode={SegmentMode} 不在 0..2（按行/按词/按字符）");
		}
		if (!IsDefaultAngleRange(ExactMatchAngleStart, ExactMatchAngleEnd) || !IsDefaultAngleRange(RoughMatchAngleStart, RoughMatchAngleEnd))
		{
			throw new NotSupportedException(
				$"VA 字符缺陷检测的角度搜索（Rough {RoughMatchAngleStart}/{RoughMatchAngleEnd}、Exact {ExactMatchAngleStart}/{ExactMatchAngleEnd}）未迁移；" +
				"本实现只支持默认 -180/180（按不旋转处理）。");
		}
		if (Math.Abs(ExactMatchScaleXStart - 1) > 1e-9 || Math.Abs(ExactMatchScaleXEnd - 1) > 1e-9
			|| Math.Abs(ExactMatchScaleYStart - 1) > 1e-9 || Math.Abs(ExactMatchScaleYEnd - 1) > 1e-9
			|| Math.Abs(RoughMatchScaleXStart - 1) > 1e-9 || Math.Abs(RoughMatchScaleXEnd - 1) > 1e-9
			|| Math.Abs(RoughMatchScaleYStart - 1) > 1e-9 || Math.Abs(RoughMatchScaleYEnd - 1) > 1e-9)
		{
			throw new NotSupportedException("VA 字符缺陷检测的尺度搜索未迁移；本实现只支持 1/1（原厂默认值）");
		}
	}

	private static bool IsDefaultAngleRange(double start, double end)
	{
		return Math.Abs(start + 180) < 1e-9 && Math.Abs(end - 180) < 1e-9;
	}
}
