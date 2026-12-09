using System;
using System.Collections.Generic;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.BlobFind;

/// <summary>
/// 一个检测区域条目（像素坐标）。矩形/环形扇区/多边形三选一。
/// 原厂 RoiType 参数为多 ROI 条目流（RoiMaxNum=16，IMVSBlobFindModuAlgorithmTab.xml:99-110），
/// 由 <see cref="SunEyeVision.PlatformSDKCS.SevRoiCodec.ParseEntries"/> 解析后按条目类型填充本结构。
/// </summary>
public sealed class BlobRoi
{
	public bool IsAnnulus { get; init; }

	public bool IsPolygon { get; init; }

	// 矩形 / 最小外接框（像素）
	public double CenterX { get; init; }

	public double CenterY { get; init; }

	public double Width { get; init; }

	public double Height { get; init; }

	public double AngleDegrees { get; init; }

	// 环形扇区（像素）
	public double AnnulusCenterX { get; init; }

	public double AnnulusCenterY { get; init; }

	public double InnerRadius { get; init; }

	public double OuterRadius { get; init; }

	public double StartAngle { get; init; }

	public double AngleExtend { get; init; }

	// 多边形（像素坐标，顺序为顶点顺序）
	public float[] PolygonXs { get; init; }

	public float[] PolygonYs { get; init; }
}

/// <summary>
/// 斑点查找运行参数（键名与 modules/Location/IMVSBlobFindModu/IMVSBlobFindModuAlgorithm.xml 逐字一致）。
/// </summary>
public sealed class BlobFindOptions
{
	/// <summary>阈值方式：1 已二值化 / 2 单阈值 / 3 双阈值 / 4 自动阈值 / 5 固定软阈值 / 6 相对软阈值
	/// （IMVSBlobFindModuAlgorithm.xml:3-6 默认 2；枚举值见 AlgorithmTab.xml ThresholdType）。</summary>
	public int ThresholdType { get; set; } = 2;

	/// <summary>极性：0 亮于背景 / 1 暗于背景（Algorithm.xml:7-10 默认 0）。</summary>
	public int Polarity { get; set; }

	public int LowThreshold { get; set; } = 100;

	public int HightThreshold { get; set; } = 150;

	public int LowSoftThreshold { get; set; } = 100;

	public int HightSoftThreshold { get; set; } = 150;

	public int Softness { get; set; } = 254;

	public int SoftLeftRatio { get; set; } = 5;

	public int SoftRightRatio { get; set; } = 5;

	public int SoftLowRatio { get; set; } = 40;

	public int SoftHighRatio { get; set; } = 60;

	public int FindNum { get; set; } = 100;

	/// <summary>孔洞填充阈值：孔洞面积 ≤ 该值时并入 Blob（Algorithm.xml:339-342 默认 0）。</summary>
	public int HoleMinArea { get; set; }

	public bool SelectByArea { get; set; } = true;

	public int MinArea { get; set; } = 10;

	public int MaxArea { get; set; } = 999999999;

	public bool SelectByPerimeter { get; set; }

	public int MinPerimeter { get; set; } = 10;

	public int MaxPerimeter { get; set; } = 999999999;

	public bool SelectByShortAxis { get; set; }

	public int MinShortAxis { get; set; } = 1;

	public int MaxShortAxis { get; set; } = 999999999;

	public bool SelectByLongAxis { get; set; }

	public int MinLongAxis { get; set; } = 10;

	public int MaxLongAxis { get; set; } = 999999999;

	/// <summary>圆形度筛选（Algorithm.xml:111-114 默认 False）。</summary>
	public bool SelectByCircularuty { get; set; }

	public double MinCircularity { get; set; } = 0.1;

	public double MaxCircularity { get; set; } = 1;

	public bool SelectByRectangularity { get; set; }

	public double MinRectangularity { get; set; } = 0.1;

	public double MaxRectangularity { get; set; } = 1;

	public bool SelectByCentraBias { get; set; }

	public double MinCenterBias { get; set; }

	public double MaxCenterBias { get; set; } = 9999999.99;

	/// <summary>轴比（短轴/长轴）筛选（Algorithm.xml:343-354 默认 False / 0.01 / 1.0）。</summary>
	public bool AxisRatioEnable { get; set; }

	public double MinAxisRatio { get; set; } = 0.01;

	public double MaxAxisRatio { get; set; } = 1.0;

	/// <summary>排序特征：1 面积 ... 0xD 轴比（AlgorithmTab.xml SortFeature 枚举，默认 1）。</summary>
	public int SortFeature { get; set; } = 1;

	/// <summary>排序方式：1 升序 / 2 降序 / 3 不排序（默认 2）。</summary>
	public int SortMode { get; set; } = 2;

	/// <summary>连通性：8 或 4（Algorithm.xml:107-110 默认 8）。</summary>
	public int Connectivity { get; set; } = 8;

	public bool SelectByBoxAngle { get; set; }

	public double MinBoxAngle { get; set; } = -9000;

	public double MaxBoxAngle { get; set; } = 9000;

	public bool SelectByRectWidth { get; set; }

	public double MinRectWidth { get; set; } = 100;

	public double MaxRectWidth { get; set; } = 200;

	public bool SelectByRectHeight { get; set; }

	public double MinRectHeight { get; set; } = 100;

	public double MaxRectHeight { get; set; } = 200;

	/// <summary>直方图信息输出开关（Algorithm.xml:427-430 默认 False）。
	/// 原厂语义为「是否输出直方图信息」：true 时逐 Blob 计算 MinGray/MaxGray/GrayContrast，
	/// false 时三者恒 0（不参与筛选；探针 MaxAreaInnerRectNum 同批验证，见 artifacts/vm-evidence/blob-probe）。</summary>
	public bool SelectByHistInfo { get; set; }

	/// <summary>最大内接矩形输出数量（Algorithm.xml:431-434 默认 0，范围 0..10）。
	/// 原厂语义：仅对排序后的前 N 个 Blob 计算最大面积内接矩形，不是筛选条件。</summary>
	public int MaxAreaInnerRectNum { get; set; }

	/// <summary>最小重叠率（Algorithm.xml 旧字段；内核描述「VM431后废弃」）。
	/// 原厂 C++ RunParam 只接受 MinOverLapRatio，且该值对连通域结果无影响（探针 0/10/50/100 输出一致）。</summary>
	public int OverlapRatio { get; set; }

	public bool MaxOutPixelNumEnable { get; set; }

	public int MaxOutPixelNum { get; set; }

	/// <summary>Blob 数为 0 时判 OK（Algorithm.xml:387-390 默认 False）。</summary>
	public bool OKWhenNumIsZero { get; set; }

	/// <summary>轮廓输出类型：0 不输出 / 1 无序 / 2 有序（默认 0）。</summary>
	public int BlobContourType { get; set; }

	public bool BolbImageEnable { get; set; } = true;

	public bool BinaryImageEnable { get; set; } = true;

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

	/// <summary>评分筛选（Algorithm.xml:187-190 默认为空值即不启用；Low/High 默认 0/1）。
	/// Score 判据已由原生探针取证：对每个「SelectByX=true 且 WeightX&gt;0」的特征，
	/// sim = 1 - |x - mid| / mid（mid=(Min+Max)/2，截断到 0..1），Score = Σ(Weight·sim)/Σ(Weight)；
	/// 无任何入选特征时 Score=1。权重为 0..100 相对权值（探针 100/50/1 分别给出 0.2866/0.2051/0.0468）。</summary>
	public bool ScoreLimitEnable { get; set; }

	public double ScoreLimitLow { get; set; }

	public double ScoreLimitHigh { get; set; } = 1;

	// —— 原生内核权重（MVD_Algorithm 参数表 AreaWeight..RectHeightWeight，0..100，0 表示不参与评分）——
	// 声明包未暴露这些键；默认值与内核一致：前 8 项 100，BoxAngle/RectWidth/RectHeight 为 0。

	public int AreaWeight { get; set; } = 100;

	public int PerimeterWeight { get; set; } = 100;

	public int ShortAxisWeight { get; set; } = 100;

	public int LongAxisWeight { get; set; } = 100;

	public int RatioWeight { get; set; } = 100;

	public int CircularityWeight { get; set; } = 100;

	public int RectangularityWeight { get; set; } = 100;

	public int CentraBiasWeight { get; set; } = 100;

	public int BoxAngleWeight { get; set; }

	public int RectWidthWeight { get; set; }

	public int RectHeightWeight { get; set; }
}

/// <summary>一个已通过筛选的 Blob（字段对应原厂 BlobFindResult 逐项）。</summary>
public sealed class BlobItem
{
	public double Area { get; set; }

	public double CentroidX { get; set; }

	public double CentroidY { get; set; }

	// 最小外接矩形（较长边角度，顺时针为正）
	public double BoxCenterX { get; set; }

	public double BoxCenterY { get; set; }

	public double BoxWidth { get; set; }

	public double BoxHeight { get; set; }

	public double BoxAngle { get; set; }

	// 轴对齐矩形框（BlobRect）
	public double RectCenterX { get; set; }

	public double RectCenterY { get; set; }

	public double RectWidth { get; set; }

	public double RectHeight { get; set; }

	public double RectLeft { get; set; }

	public double RectTop { get; set; }

	public double RectRight { get; set; }

	public double RectBottom { get; set; }

	public double Perimeter { get; set; }

	public double LongAxis { get; set; }

	public double ShortAxis { get; set; }

	public double Circularity { get; set; }

	public double Rectangularity { get; set; }

	public double CenterBias { get; set; }

	public double AxisRatio { get; set; }

	/// <summary>二阶中心距主轴角度（SortFeatureAxisAngle 用），图像坐标顺时针为正。</summary>
	public double AxisAngle { get; set; }

	/// <summary>加权匹配得分（见 <see cref="BlobFindOptions.ScoreLimitEnable"/> 的评分判据）。</summary>
	public double Score { get; set; }

	public double MinGray { get; set; }

	public double MaxGray { get; set; }

	public double Contrast { get; set; }

	/// <summary>最大面积内接矩形（仅前 MaxAreaInnerRectNum 个 Blob 计算；未计算时 Width/Height 为 0）。</summary>
	public double InscribedCenterX { get; set; }

	public double InscribedCenterY { get; set; }

	public double InscribedWidth { get; set; }

	public double InscribedHeight { get; set; }

	public double InscribedAngle { get; set; }

	public bool HasInscribed => InscribedWidth > 0 && InscribedHeight > 0;

	/// <summary>有序轮廓点（图像坐标，X=列，Y=行）。</summary>
	public List<(double X, double Y)> Contour { get; } = new List<(double X, double Y)>();

	/// <summary>无序轮廓像素点（BlobContourType=1 输出）。</summary>
	public List<(double X, double Y)> RegionPoints { get; } = new List<(double X, double Y)>();
}

/// <summary>一次斑点查找结果。</summary>
public sealed class BlobFindOutcome
{
	public List<BlobItem> Blobs { get; } = new List<BlobItem>();

	public double TotalArea { get; set; }

	/// <summary>模块状态：1=OK，0=NG（帮助「模块状态」：0 代表 NG，1 代表 OK）。</summary>
	public int ModuStatus { get; set; }

	/// <summary>命中 Blob 并集掩膜（0/255 MONO8）。</summary>
	public ImageData OutputMask { get; set; }

	/// <summary>二值化图（0/255 MONO8）。</summary>
	public ImageData BinaryImage { get; set; }

	/// <summary>Blob 图像（输入图上把命中 Blob 像素置 255 的 MONO8 图）。</summary>
	public ImageData BlobImage { get; set; }
}
