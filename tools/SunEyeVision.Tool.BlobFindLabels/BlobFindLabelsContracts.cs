using System;
using System.Collections.Generic;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.BlobFindLabels;

/// <summary>
/// 一个检测区域条目（像素坐标），语义同斑点查找（RoiType 多条目流，RoiMaxNum=16）。
/// </summary>
public sealed class BlobLabelsRoi
{
	public bool IsAnnulus { get; init; }

	public bool IsPolygon { get; init; }

	public double CenterX { get; init; }

	public double CenterY { get; init; }

	public double Width { get; init; }

	public double Height { get; init; }

	public double AngleDegrees { get; init; }

	public double AnnulusCenterX { get; init; }

	public double AnnulusCenterY { get; init; }

	public double InnerRadius { get; init; }

	public double OuterRadius { get; init; }

	public double StartAngle { get; init; }

	public double AngleExtend { get; init; }

	public float[] PolygonXs { get; init; }

	public float[] PolygonYs { get; init; }
}

/// <summary>
/// 一个类别标签（原厂 InputItem ClassName + GrayValue 一一映射，帮助 GUID-30825B06...:96-101）。
/// 每类动态参数：Gray_&lt;name&gt;（灰度值）、Min_/Max_&lt;name&gt;（标签级面积范围）、Inverse_&lt;name&gt;（反选）。
/// </summary>
public sealed class BlobLabelsClass
{
	public string Name { get; init; }

	/// <summary>类别灰度值（输入 GrayValue，用于在灰度图上分割该类像素）。</summary>
	public int GrayValue { get; init; }

	/// <summary>是否配置了该类别的标签级面积范围（Min_/Max_ 参数存在）。</summary>
	public bool HasAreaRange { get; init; }

	public double MinArea { get; init; }

	public double MaxArea { get; init; }

	/// <summary>反选：仅输出面积在范围之外的该类 Blob（帮助 :119-122）。</summary>
	public bool Inverse { get; init; }
}

/// <summary>标签斑点查找运行参数（键名与 IMVSBlobFindLabelsModuAlgorithm.xml 逐字一致）。</summary>
public sealed class BlobLabelsOptions
{
	public int FindNum { get; set; } = 100;

	/// <summary>全局面积使能（Algorithm.xml:7-10 默认 False；与标签面积使能互斥）。</summary>
	public bool SelectByArea { get; set; }

	public int MinArea { get; set; } = 10;

	public int MaxArea { get; set; } = 999999999;

	/// <summary>标签级面积使能（AlgorithmTab.xml LabelWiseAreaSelectEnable 默认 False）。</summary>
	public bool LabelWiseAreaSelectEnable { get; set; }

	public bool SelectByPerimeter { get; set; }

	public int MinPerimeter { get; set; } = 10;

	public int MaxPerimeter { get; set; } = 999999999;

	public bool SelectByShortAxis { get; set; }

	public int MinShortAxis { get; set; } = 1;

	public int MaxShortAxis { get; set; } = 999999999;

	public bool SelectByLongAxis { get; set; }

	public int MinLongAxis { get; set; } = 10;

	public int MaxLongAxis { get; set; } = 999999999;

	public bool SelectByCircularuty { get; set; }

	public double MinCircularity { get; set; } = 0.1;

	public double MaxCircularity { get; set; } = 1;

	public bool SelectByRectangularity { get; set; }

	public double MinRectangularity { get; set; } = 0.1;

	public double MaxRectangularity { get; set; } = 1;

	public bool SelectByCentraBias { get; set; }

	public double MinCenterBias { get; set; }

	public double MaxCenterBias { get; set; } = 9999999.99;

	public bool AxisRatioEnable { get; set; }

	public double MinAxisRatio { get; set; } = 0.01;

	public double MaxAxisRatio { get; set; } = 1.0;

	public int SortFeature { get; set; } = 1;

	public int SortMode { get; set; } = 2;

	public int Connectivity { get; set; } = 8;

	/// <summary>最小重叠比例（Algorithm.xml:124-126 默认 0）；内核描述「VM431后废弃」，探针 0/10/50/100 输出一致，接受但不参与计算。</summary>
	public int OverlapRatio { get; set; }

	public bool MaxOutPixelNumEnable { get; set; }

	public int MaxOutPixelNum { get; set; }

	/// <summary>轮廓输出使能（Algorithm.xml:20-22 默认 False）。</summary>
	public bool BolbOutLineEnable { get; set; }

	public bool BolbImageEnable { get; set; } = true;

	public bool BlobNumLimitEnable { get; set; }

	public int BlobNumLimitLow { get; set; } = 1;

	public int BlobNumLimitHigh { get; set; } = 99999;

	public bool BlobAreaLimitEnable { get; set; }

	public double BlobAreaLimitLow { get; set; } = 1;

	public double BlobAreaLimitHigh { get; set; } = 999999999;

	public bool BlobTotalAreaLimitEnable { get; set; }

	public double BlobTotalAreaLimitLow { get; set; } = 1;

	public double BlobTotalAreaLimitHigh { get; set; } = 999999999;

	public bool CentroidXLimitEnable { get; set; }

	public double CentroidXLimitLow { get; set; } = -99999;

	public double CentroidXLimitHigh { get; set; } = 99999;

	public bool CentroidYLimitEnable { get; set; }

	public double CentroidYLimitLow { get; set; } = -99999;

	public double CentroidYLimitHigh { get; set; } = 99999;

	public bool AngleLimitEnable { get; set; }

	public double AngleLimitLow { get; set; } = -180;

	public double AngleLimitHigh { get; set; } = 180;

	public bool CenterXLimitEnable { get; set; }

	public double CenterXLimitLow { get; set; } = -99999;

	public double CenterXLimitHigh { get; set; } = 99999;

	public bool CenterYLimitEnable { get; set; }

	public double CenterYLimitLow { get; set; } = -99999;

	public double CenterYLimitHigh { get; set; } = 99999;

	public bool BoxHeightLimitEnable { get; set; }

	public double BoxHeightLimitLow { get; set; } = 1;

	public double BoxHeightLimitHigh { get; set; } = 99999;

	public bool BoxWidthLimitEnable { get; set; }

	public double BoxWidthLimitLow { get; set; } = 1;

	public double BoxWidthLimitHigh { get; set; } = 99999;

	public bool PerimeterLimitEnable { get; set; }

	public double PerimeterLimitLow { get; set; } = 1;

	public double PerimeterLimitHigh { get; set; } = 999999999;

	public bool LongAxisLimitEnable { get; set; }

	public double LongAxisLimitLow { get; set; } = 1;

	public double LongAxisLimitHigh { get; set; } = 999999999;

	public bool ShortAxisLimitEnable { get; set; }

	public double ShortAxisLimitLow { get; set; } = 1;

	public double ShortAxisLimitHigh { get; set; } = 999999999;

	public bool CircularityLimitEnable { get; set; }

	public double CircularityLimitLow { get; set; }

	public double CircularityLimitHigh { get; set; } = 1;

	public bool RectangularityLimitEnable { get; set; }

	public double RectangularityLimitLow { get; set; }

	public double RectangularityLimitHigh { get; set; } = 1;
}

/// <summary>一个已通过筛选的标签 Blob（字段对应原厂 BlobFindLabelsResult）。</summary>
public sealed class BlobLabelsItem
{
	public double Area { get; set; }

	public double CentroidX { get; set; }

	public double CentroidY { get; set; }

	public double BoxCenterX { get; set; }

	public double BoxCenterY { get; set; }

	public double BoxWidth { get; set; }

	public double BoxHeight { get; set; }

	public double BoxAngle { get; set; }

	/// <summary>轴对齐包围盒左上角（原厂 SortFeature RectX/RectY 排序用，无独立输出端口）。</summary>
	public double RectLeft { get; set; }

	public double RectTop { get; set; }

	public double Perimeter { get; set; }

	public double LongAxis { get; set; }

	public double ShortAxis { get; set; }

	public double Circularity { get; set; }

	public double Rectangularity { get; set; }

	public double CenterBias { get; set; }

	public double AxisRatio { get; set; }

	public double AxisAngle { get; set; }

	public double Score { get; set; }

	public string ClassLabel { get; set; } = string.Empty;

	public int LabelValue { get; set; }

	public List<(double X, double Y)> Contour { get; } = new List<(double X, double Y)>();
}

/// <summary>一次标签斑点查找结果。</summary>
public sealed class BlobLabelsOutcome
{
	public List<BlobLabelsItem> Blobs { get; } = new List<BlobLabelsItem>();

	public double TotalArea { get; set; }

	public int ModuStatus { get; set; }

	public ImageData OutputMask { get; set; }

	/// <summary>二值化图（各类别灰度区域的并集，0/255）。</summary>
	public ImageData BinaryImage { get; set; }

	/// <summary>Blob 图像（输入图上把命中 Blob 像素置为其类别灰度值）。</summary>
	public ImageData BlobImage { get; set; }
}
