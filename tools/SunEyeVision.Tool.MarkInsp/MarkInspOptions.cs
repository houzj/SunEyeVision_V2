using System;

namespace SunEyeVision.Tool.MarkInsp;

/// <summary>
/// 旧版字符缺陷检测参数快照。默认值全部取自
/// modules/DefectDetection/IMVSMarkInspModu/IMVSMarkInspModuAlgorithm.xml:3-202（真源）。
/// 枚举值域取自 IMVSMarkInspModuAlgorithmTab.xml：
///   MarkPolar 1=亮字符/暗背景，2=暗字符/亮背景（:79-99）；
///   FlawType 1=亮缺陷，2=暗缺陷，3=亮暗缺陷（:860-888）；
///   MarkModelType 1=均值标准差，2=相关法（:761-774）；
///   NormlizeType 0..3（:559-600）。
/// </summary>
public sealed class MarkInspOptions
{
	public int MarkAreaMin { get; set; } = 5;

	public int GrayThresh { get; set; } = 128;

	public int MarkPolar { get; set; } = 2;

	public int MarkWidthMin { get; set; } = 10;

	public int MarkWidthMax { get; set; } = 100;

	public int MarkHeighthMin { get; set; } = 15;

	public int MarkHeighthMax { get; set; } = 150;

	public bool MarkMergeFlag { get; set; }

	public int WidthIncVal { get; set; } = 5;

	public int HeightIncVal { get; set; } = 5;

	public int PyramidscaleFlag { get; set; } = 1;

	public int PyramidscaleFine { get; set; } = 1;

	public int PyramidscaleRough { get; set; } = 3;

	public int ModelThresholdFlag { get; set; } = 1;

	public int ModelThreshold { get; set; }

	public int MatchPolarity { get; set; } = 1;

	public double MatchAngleStart { get; set; } = -180;

	public double MatchAngleEnd { get; set; } = 180;

	public double MatchScaleStart { get; set; } = 1;

	public double MatchScaleEnd { get; set; } = 1;

	public double MatchMinScore { get; set; } = 0.4;

	public int MatchThresholdFlag { get; set; }

	public double MatchThreshold { get; set; }

	public bool MatchRoughFlag { get; set; }

	public double MatchRoughThresh { get; set; } = 0.3;

	public int MarkModelType { get; set; } = 1;

	public double CorreScore { get; set; } = 90;

	public int BlockNumX { get; set; } = 1;

	public int BlockNumY { get; set; } = 1;

	public double HighScale { get; set; } = 3.5;

	public double HighOffset { get; set; } = 50;

	public double LowScale { get; set; } = 3;

	public double LowOffset { get; set; } = 30;

	public double AreaThresh { get; set; } = 12;

	public int FlawType { get; set; } = 3;

	public bool ToleranceFlag { get; set; }

	public double ToleranceValue { get; set; } = 2;

	public int NormlizeType { get; set; } = 3;

	public double NormLeftPercent { get; set; } = 0.1;

	public double NormRightPercent { get; set; } = 0.1;

	public double MatchMarkMinScore { get; set; } = 0.5;

	public double MatchMarkAngleStart { get; set; } = -10;

	public double MatchMarkAngleEnd { get; set; } = 10;

	public bool MatchMarkRoughFlag { get; set; }

	public double MatchMarkRoughThresh { get; set; } = 0.3;

	public bool MatchCorrectFlag { get; set; }

	public double MatchToleranceX { get; set; } = 10;

	public double MatchToleranceY { get; set; } = 10;

	public int ExactThresholdFlag { get; set; }

	public int ExactThreshold { get; set; } = 30;

	public void Validate()
	{
		if (MarkPolar != 1 && MarkPolar != 2)
		{
			throw new NotSupportedException($"字符缺陷检测 MarkPolar={MarkPolar} 不在 1/2（亮字符/暗字符）");
		}
		if (FlawType < 1 || FlawType > 3)
		{
			throw new NotSupportedException($"字符缺陷检测 FlawType={FlawType} 不在 1..3（亮/暗/亮暗缺陷）");
		}
		if (MarkModelType != 1 && MarkModelType != 2)
		{
			throw new NotSupportedException($"字符缺陷检测 MarkModelType={MarkModelType} 不在 1/2（均值标准差/相关法）");
		}
		if (NormlizeType < 0 || NormlizeType > 3)
		{
			throw new NotSupportedException($"字符缺陷检测 NormlizeType={NormlizeType} 不在 0..3");
		}
		if (BlockNumX < 1 || BlockNumX > 5 || BlockNumY < 1 || BlockNumY > 5)
		{
			throw new NotSupportedException($"字符缺陷检测 BlockNumX/Y={BlockNumX}/{BlockNumY} 不在 1..5");
		}
	}
}
