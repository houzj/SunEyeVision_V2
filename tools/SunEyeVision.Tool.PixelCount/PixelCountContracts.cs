using System.Collections.Generic;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.PixelCount;

/// <summary>像素统计检测区域（像素坐标）。矩形（可带角度）或环形/扇形环二选一。</summary>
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

/// <summary>
/// 一次像素统计的结果（字段与 IVmPixelCount.h PixelCountResults 对齐）：
/// GetPixelCount/GetRatio、GetROI/GetROIAnnulus、GetOutputMask、GetOutputImage。
/// </summary>
internal sealed class PixelCountOutcome
{
	/// <summary>像素个数（GetPixelCount，低阈值≤灰度≤高阈值且落在 ROI 内）。</summary>
	public int PixelCount { get; set; }

	/// <summary>比率（GetRatio = 命中像素数 / ROI 面积）。</summary>
	public double Ratio { get; set; }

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

	/// <summary>输出掩膜（0/255 图，命中区域）。</summary>
	public ImageData OutputMask { get; set; }

	/// <summary>输出图像（BinaryEnable=True 时按 ROI 二值化叠加，其余原样）。</summary>
	public ImageData OutputImage { get; set; }

	public bool Passed { get; set; }
}
