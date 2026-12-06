using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.PixelCountVA;

/// <summary>像素统计检测区域（像素坐标）。矩形或环形/扇形环二选一。</summary>
internal sealed class CountRegion
{
	public bool IsAnnulus { get; init; }

	// 矩形
	public double CenterX { get; init; }

	public double CenterY { get; init; }

	public double Width { get; init; }

	public double Height { get; init; }

	public double AngleDegrees { get; init; }

	// 环形/扇形环
	public double AnnulusCenterX { get; init; }

	public double AnnulusCenterY { get; init; }

	public double InnerRadius { get; init; }

	public double OuterRadius { get; init; }

	public double StartAngle { get; init; }

	public double AngleExtend { get; init; }
}

/// <summary>一个阈值范围条目（min ≤ 灰度 ≤ max）。</summary>
internal readonly struct ThresholdRange
{
	public ThresholdRange(int min, int max, int index)
	{
		Min = min;
		Max = max;
		Index = index;
	}

	public int Min { get; }

	public int Max { get; }

	public int Index { get; }
}

/// <summary>一次像素统计的结果（字段与 PixelCountVAResult.cs 对齐）。</summary>
internal sealed class PixelCountOutcome
{
	public List<int> Count { get; } = new List<int>();

	public List<double> Ratio { get; } = new List<double>();

	public double DetectCenterX { get; set; }

	public double DetectCenterY { get; set; }

	public double DetectWidth { get; set; }

	public double DetectHeight { get; set; }

	public double DetectAngle { get; set; }

	public double DetectAnnulusCenterX { get; set; }

	public double DetectAnnulusCenterY { get; set; }

	public double DetectAnnulusInnerRadius { get; set; }

	public double DetectAnnulusOuterRadius { get; set; }

	public double DetectAnnulusStartAngle { get; set; }

	public double DetectAnnulusAngleExtend { get; set; }

	/// <summary>掩膜（0/255 图，区域为各阈值范围命中像素的并集）；null = 无命中。</summary>
	public ImageData OutputMask { get; set; }

	public bool Passed { get; set; }
}
