using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ColorSegment;

/// <summary>颜色分割的检测区域（像素口径；Type 1 全图 / 2 矩形 / 3 圆环或扇形环）。</summary>
internal sealed class ColorSegmentRoi
{
	public byte Type = 1;

	public double CenterX;

	public double CenterY;

	public double Width;

	public double Height;

	public double Angle;

	public double InnerRadius;

	public double OuterRadius;

	public double StartAngle;

	public double AngleExtend;

	public static ColorSegmentRoi FullFrame()
	{
		return new ColorSegmentRoi { Type = 1 };
	}
}

/// <summary>
/// 一个颜色范围条目。字段顺序与原厂参数页 <c>ColorSegmentList.Value</c> 的序列化完全一致
/// （ColorSegmentList.cs:520-644 解析、RangeInfo.cs:814-831 生成）：
/// C1High,C1Low,C2High,C2Low,C3High,C3Low,颜色空间,颜色反转,使能,使用全局面积参数,孔洞面积,杂斑面积,自动设定,类别名称。
/// </summary>
internal sealed class ColorSegmentRange
{
	/// <summary>1 RGB / 2 HSV / 3 HSI（RangeInfo.cs:17-21、ColorTypes 默认 2）。</summary>
	public int ColorSpace = 2;

	public int C1Low;
	public int C1High = 255;
	public int C2Low;
	public int C2High = 255;
	public int C3Low;
	public int C3High = 255;

	public bool Inverted;
	public bool Enabled = true;

	/// <summary>true = 使用运行参数页的全局孔洞/杂斑面积（字段 9 = "1"）。</summary>
	public bool UseGlobalAreaParam = true;

	public int HoleArea = 100;
	public int ClutterArea = 100;

	public string ClassName = string.Empty;

	/// <summary>该范围所属类别的灰度标签（16×类别序号−1：15、31、47…，见 ColorSegmentAlgorithm.BuildClasses）。</summary>
	public int LabelValue;
}

/// <summary>一个颜色类别：同名颜色范围取并集，同一类别只有一个灰度值（原厂帮助·颜色分割·类别名称）。</summary>
internal sealed class ColorSegmentClass
{
	public string Name;

	public int GrayValue;

	public readonly List<ColorSegmentRange> Ranges = new List<ColorSegmentRange>();

	public byte RenderR;
	public byte RenderG;
	public byte RenderB;
}

/// <summary>颜色分割参数快照（IMVSColorSegmentModuAlgorithm.xml + 参数页 InputColorRange）。</summary>
internal sealed class ColorSegmentOptions
{
	public readonly List<ColorSegmentRange> Ranges = new List<ColorSegmentRange>();

	public int GlobalHoleArea = 100;

	public int GlobalClutterArea = 100;

	public bool AreaLimitEnable;

	public double AreaLimitLow = 1;

	public double AreaLimitHigh = 9999999;
}

/// <summary>颜色分割结果：类别灰度标记图 + 伪彩渲染图 + 总面积 + 面积判据 + 类别表。</summary>
internal sealed class ColorSegmentOutcome
{
	public ImageData LabelImage;

	public ImageData RenderImage;

	public long TotalArea;

	public bool Passed;

	public ColorSegmentRoi Roi;

	public readonly List<string> ClassNames = new List<string>();

	public readonly List<int> GrayValues = new List<int>();
}

/// <summary>
/// 颜色分割算法（原厂颜色处理/颜色分割）。
///
/// 语义证据：
/// — 原厂帮助「颜色分割」(GUID-B32A03FC-D428-4277-A80F-F78C36ACBC80)：
///   输出灰度图像，每个像素灰度值标记所属类别；非目标为 0；每个颜色范围可设类别名称，
///   同名范围取并集、不同类别可相交且模块自动处理，每个像素最终只属于一个类别；
///   示例「绿色=15、红色=31」；孔洞 = 被目标区域完全包围的 0 值 8 连通域，
///   面积小于孔洞填充面积的孔洞被填充；杂斑 = 同一种颜色的面积较小的非 0 值 8 连通域，
///   面积小于杂斑筛除面积的杂斑被删除；总面积 = 所有 Blob 面积之和。
/// — IMVSColorSegmentModuAlgorithm.xml:3-26：AreaLimitEnable=False、AreaLimitLow=1、
///   AreaLimitHigh=9999999、InputColorRange 默认 255,0,255,0,255,0,2,0,1,1,100,100,1,class1、
///   HoleArea=100、ClutterArea=100。
/// — IMVSColorSegmentModuAlgorithmTab.xml:39-45 / 53-112：颜色范围控件、孔洞/杂斑面积范围 0~10000000。
/// — 原生 IMVSColorSegmentModuCpp.dll 字符串表：ROI 串 "Full Box SectorRing Sector"，
///   结果键 TotalArea / ClassName / GrayValue / OutputImage / OutRenderImage。
/// — MVDAlgorithmSDK/Includes/Common/VisionDesigner/MVD_AlgoParamDefine.h:583-592：
///   分组标签 = value+name，value 全 0 时按 name 分组，否则按 value 分组。
///
/// 算法：HALCON 做颜色空间换算与三通道阈值（HOperatorSet，rule-014），
/// 孔洞填充/杂斑筛除在本方按 8 连通实现（纯逻辑、可单测），最后合成灰度标记图与伪彩渲染图。
/// </summary>
internal static class ColorSegmentAlgorithm
{
	public const uint Mono8PixelFormat = 17301505u;

	public const uint Rgb24PixelFormat = 35127316u;

	/// <summary>RGB24 三平面（P3）协议码：PixelFormat 与交织 RGB24 同值，但缓冲布局不同，不能按交织读取。</summary>
	public const uint Rgb24P3PixelFormat = 35127329u;

	/// <summary>颜色范围上限 16（原厂帮助「支持1 ~ 16个颜色范围」、ColorSegmentList.MAX_NUMBER=16）。</summary>
	public const int MaxRangeCount = 16;

	/// <summary>类别灰度步长 16：第 1 类 15、第 2 类 31，16 类到 255（帮助示例 + 8 位灰度上限）。</summary>
	private const int GrayStep = 16;

	/// <summary>
	/// 解析参数页写入的 <c>InputColorRange</c>：多条以 '#' 分隔，每条 14 个逗号分隔字段。
	/// 字段与顺序见 ColorSegmentList.cs:520-644；格式错误直接抛错，不静默产出空结果。
	/// </summary>
	public static List<ColorSegmentRange> ParseRanges(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException("颜色分割未配置颜色范围（InputColorRange 为空）：请在分割参数页添加颜色范围。");
		}

		string[] parts = text.Split('#');
		if (parts.Length > MaxRangeCount)
		{
			throw new InvalidOperationException($"颜色分割颜色范围数量 {parts.Length} 超过原厂上限 {MaxRangeCount}。");
		}

		List<ColorSegmentRange> ranges = new List<ColorSegmentRange>(parts.Length);
		for (int index = 0; index < parts.Length; index++)
		{
			string[] fields = parts[index].Split(',');
			if (fields.Length != 14)
			{
				throw new InvalidOperationException(
					$"颜色分割第 {index + 1} 个颜色范围格式无效（应为 14 个字段：" +
					$"C1High,C1Low,C2High,C2Low,C3High,C3Low,颜色空间,颜色反转,使能,全局面积参数,孔洞面积,杂斑面积,自动设定,类别名称）：{parts[index]}");
			}

			ColorSegmentRange range = new ColorSegmentRange
			{
				C1High = ParseChannel(fields, index, 0, "C1High"),
				C1Low = ParseChannel(fields, index, 1, "C1Low"),
				C2High = ParseChannel(fields, index, 2, "C2High"),
				C2Low = ParseChannel(fields, index, 3, "C2Low"),
				C3High = ParseChannel(fields, index, 4, "C3High"),
				C3Low = ParseChannel(fields, index, 5, "C3Low"),
				ColorSpace = ParseField(fields, index, 6, "ColorTypes")
			};
			if (range.ColorSpace < 1 || range.ColorSpace > 3)
			{
				throw new InvalidOperationException(
					$"颜色分割第 {index + 1} 个颜色范围的颜色空间 {range.ColorSpace} 不受支持（原厂取值 1 RGB / 2 HSV / 3 HSI）。");
			}

			range.Inverted = ParseFlag(fields, index, 7, "IsColorInversion");
			range.Enabled = ParseFlag(fields, index, 8, "IsChecked");
			// 字段 9：ColorSegmentList.Serialize 把 "0" 解成 IsUseSelfAreaParam=true（用本范围面积），"1" 为用全局。
			range.UseGlobalAreaParam = ParseFlag(fields, index, 9, "IsUseSelfAreaParam");
			range.HoleArea = ParseNonNegative(fields, index, 10, "SelfHoleArea");
			range.ClutterArea = ParseNonNegative(fields, index, 11, "SelfClutterArea");
			ParseFlag(fields, index, 12, "IsAutoSet");
			range.ClassName = fields[13];
			ranges.Add(range);
		}
		return ranges;
	}

	/// <summary>
	/// 按类别名称合并（原厂帮助：同名颜色范围合并为一个类别输出）。
	/// 灰度值按类别首次出现顺序自动分配 16×序号−1（第 1 类 15、第 2 类 31，与帮助示例一致）。
	/// 未勾选（IsChecked=0）的范围不参与分割，也不进入类别表。
	/// </summary>
	public static List<ColorSegmentClass> BuildClasses(IReadOnlyList<ColorSegmentRange> ranges)
	{
		if (ranges == null)
		{
			throw new ArgumentNullException(nameof(ranges));
		}

		List<ColorSegmentClass> classes = new List<ColorSegmentClass>();
		Dictionary<string, ColorSegmentClass> byName = new Dictionary<string, ColorSegmentClass>(StringComparer.Ordinal);
		foreach (ColorSegmentRange range in ranges)
		{
			if (!range.Enabled)
			{
				continue;
			}
			if (!byName.TryGetValue(range.ClassName, out ColorSegmentClass cls))
			{
				if (classes.Count >= MaxRangeCount)
				{
					throw new InvalidOperationException($"颜色分割有效类别数超过原厂上限 {MaxRangeCount}。");
				}
				cls = new ColorSegmentClass
				{
					Name = range.ClassName,
					GrayValue = GrayStep * (classes.Count + 1) - 1
				};
				(byte R, byte G, byte B) color = ColorSegmentColorMap.FromRange(range);
				cls.RenderR = color.R;
				cls.RenderG = color.G;
				cls.RenderB = color.B;
				byName.Add(cls.Name, cls);
				classes.Add(cls);
			}
			range.LabelValue = cls.GrayValue;
			cls.Ranges.Add(range);
		}
		if (classes.Count == 0)
		{
			throw new InvalidOperationException("颜色分割没有勾选任何颜色范围（InputColorRange 所有条目 IsChecked=0）：请至少勾选一个颜色范围。");
		}
		return classes;
	}

	/// <summary>
	/// 单范围掩膜的孔洞填充与杂斑筛除（8 连通）。
	/// 孔洞：不与图像边界连通、且完全落在检测区域内的 0 值连通域，面积 &lt; holeArea 时置为目标
	/// （检测区域外的 0 值区域不算孔洞：扇环中心、ROI 外空白都不能被填进结果）；
	/// 杂斑：面积 &lt; clutterArea 的目标连通域删除。顺序按帮助描述先填充孔洞再筛除杂斑。
	/// </summary>
	public static bool[] CleanMask(bool[] mask, int width, int height, int holeArea, int clutterArea, bool[] domain = null)
	{
		if (mask == null)
		{
			throw new ArgumentNullException(nameof(mask));
		}
		if (mask.Length != width * height)
		{
			throw new ArgumentException($"颜色分割掩膜长度 {mask.Length} 与 {width}×{height} 不一致。", nameof(mask));
		}
		if (domain != null && domain.Length != mask.Length)
		{
			throw new ArgumentException($"颜色分割检测区域长度 {domain.Length} 与掩膜长度 {mask.Length} 不一致。", nameof(domain));
		}

		bool[] result = (bool[])mask.Clone();
		if (holeArea > 0)
		{
			FillHoles(result, width, height, holeArea, domain);
		}
		if (clutterArea > 0)
		{
			RemoveClutter(result, width, height, clutterArea);
		}
		return result;
	}

	private static void FillHoles(bool[] mask, int width, int height, int holeArea, bool[] domain)
	{
		int count = mask.Length;
		bool[] visited = new bool[count];
		int[] queue = new int[count];
		List<int> component = new List<int>();
		for (int start = 0; start < count; start++)
		{
			if (mask[start] || visited[start])
			{
				continue;
			}
			component.Clear();
			int head = 0;
			int tail = 0;
			queue[tail++] = start;
			visited[start] = true;
			bool touchesBorder = false;
			bool outsideDomain = false;
			while (head < tail)
			{
				int index = queue[head++];
				component.Add(index);
				if (domain != null && !domain[index])
				{
					outsideDomain = true;
				}
				int y = index / width;
				int x = index - y * width;
				if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
				{
					touchesBorder = true;
				}
				for (int dy = -1; dy <= 1; dy++)
				{
					int ny = y + dy;
					if (ny < 0 || ny >= height)
					{
						continue;
					}
					for (int dx = -1; dx <= 1; dx++)
					{
						if (dx == 0 && dy == 0)
						{
							continue;
						}
						int nx = x + dx;
						if (nx < 0 || nx >= width)
						{
							continue;
						}
						int next = ny * width + nx;
						if (mask[next] || visited[next])
						{
							continue;
						}
						visited[next] = true;
						queue[tail++] = next;
					}
				}
			}
			if (!touchesBorder && !outsideDomain && component.Count < holeArea)
			{
				foreach (int index in component)
				{
					mask[index] = true;
				}
			}
		}
	}

	private static void RemoveClutter(bool[] mask, int width, int height, int clutterArea)
	{
		int count = mask.Length;
		bool[] visited = new bool[count];
		int[] queue = new int[count];
		List<int> component = new List<int>();
		for (int start = 0; start < count; start++)
		{
			if (!mask[start] || visited[start])
			{
				continue;
			}
			component.Clear();
			int head = 0;
			int tail = 0;
			queue[tail++] = start;
			visited[start] = true;
			while (head < tail)
			{
				int index = queue[head++];
				component.Add(index);
				int y = index / width;
				int x = index - y * width;
				for (int dy = -1; dy <= 1; dy++)
				{
					int ny = y + dy;
					if (ny < 0 || ny >= height)
					{
						continue;
					}
					for (int dx = -1; dx <= 1; dx++)
					{
						if (dx == 0 && dy == 0)
						{
							continue;
						}
						int nx = x + dx;
						if (nx < 0 || nx >= width)
						{
							continue;
						}
						int next = ny * width + nx;
						if (!mask[next] || visited[next])
						{
							continue;
						}
						visited[next] = true;
						queue[tail++] = next;
					}
				}
			}
			if (component.Count < clutterArea)
			{
				foreach (int index in component)
				{
					mask[index] = false;
				}
			}
		}
	}

	/// <summary>
	/// 执行分割：HALCON 做颜色空间换算与三通道阈值；检测区域按像素中心生成掩膜（与颜色抽取同口径），
	/// 每个范围独立做孔洞/杂斑处理，
	/// 再按输入顺序把类别灰度写进标记图（同一像素命中多个类别时后出现的类别覆盖前者）。
	/// </summary>
	public static ColorSegmentOutcome Run(ImageData source, ColorSegmentRoi roi, ColorSegmentOptions options)
	{
		if (source == null || source.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		if (roi == null)
		{
			throw new ArgumentNullException(nameof(roi));
		}
		if (options == null || options.Ranges == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (source.PixelFormat != System.Windows.Media.PixelFormats.Rgb24)
		{
			throw new NotSupportedException($"颜色分割需要 RGB 彩色图像（输入像素格式 {source.PixelFormat}）");
		}
		// RGB24_P3 是三平面布局，却与交织 RGB24 同为 PixelFormat=Rgb24；按交织读取会静默错位，必须显式拒绝。
		if (source.DetailedPixelFormat == Rgb24P3PixelFormat)
		{
			throw new NotSupportedException(
				"颜色分割不支持 RGB24_P3（三平面）输入，仅支持交织 RGB24；请先转换为交织 RGB24。");
		}

		int width = source.Width;
		int height = source.Height;
		int pixelCount = width * height;
		if (width <= 0 || height <= 0 || source.ImageBuffer.Length < pixelCount * 3)
		{
			throw new InvalidOperationException(
				$"颜色分割输入缓冲长度 {source.ImageBuffer.Length} 小于 {width}×{height}×3");
		}

		List<ColorSegmentClass> classes = BuildClasses(options.Ranges);

		byte[] redPlane = new byte[pixelCount];
		byte[] greenPlane = new byte[pixelCount];
		byte[] bluePlane = new byte[pixelCount];
		byte[] buffer = source.ImageBuffer;
		for (int i = 0; i < pixelCount; i++)
		{
			redPlane[i] = buffer[i * 3];
			greenPlane[i] = buffer[i * 3 + 1];
			bluePlane[i] = buffer[i * 3 + 2];
		}

		HObject red = ToChannelImage(redPlane, width, height);
		HObject green = null;
		HObject blue = null;
		HObject hsvH = null;
		HObject hsvS = null;
		HObject hsvV = null;
		HObject hsiH = null;
		HObject hsiS = null;
		HObject hsiI = null;
		bool[] roiMask = null;
		try
		{
			green = ToChannelImage(greenPlane, width, height);
			blue = ToChannelImage(bluePlane, width, height);

			bool needHsv = false;
			bool needHsi = false;
			foreach (ColorSegmentRange range in options.Ranges)
			{
				if (!range.Enabled)
				{
					continue;
				}
				needHsv |= range.ColorSpace == 2;
				needHsi |= range.ColorSpace == 3;
			}
			if (needHsv)
			{
				HOperatorSet.TransFromRgb(red, green, blue, out hsvH, out hsvS, out hsvV, "hsv");
			}
			if (needHsi)
			{
				HOperatorSet.TransFromRgb(red, green, blue, out hsiH, out hsiS, out hsiI, "hsi");
			}

			roiMask = BuildRoiMask(roi, width, height);

			byte[] labelBuffer = new byte[pixelCount];
			byte[] renderBuffer = new byte[pixelCount * 3];
			foreach (ColorSegmentRange range in options.Ranges)
			{
				if (!range.Enabled)
				{
					continue;
				}
				HObject channel1 = range.ColorSpace == 1 ? red : range.ColorSpace == 2 ? hsvH : hsiH;
				HObject channel2 = range.ColorSpace == 1 ? green : range.ColorSpace == 2 ? hsvS : hsiS;
				HObject channel3 = range.ColorSpace == 1 ? blue : range.ColorSpace == 2 ? hsvV : hsiI;

				bool hueWrap = range.ColorSpace != 1;
				byte[] mask = BuildRangeMask(channel1, channel2, channel3, range, hueWrap, width, height);
				bool[] boolMask = new bool[pixelCount];
				for (int i = 0; i < pixelCount; i++)
				{
					if (!roiMask[i])
					{
						continue;
					}
					// 颜色反转 = 当前范围颜色集合的补集，补集只在检测区域内取（不能把 ROI 外算成目标）。
					boolMask[i] = range.Inverted ? mask[i] == 0 : mask[i] != 0;
				}
				int holeArea = range.UseGlobalAreaParam ? options.GlobalHoleArea : range.HoleArea;
				int clutterArea = range.UseGlobalAreaParam ? options.GlobalClutterArea : range.ClutterArea;
				bool[] cleaned = CleanMask(boolMask, width, height, holeArea, clutterArea, roiMask);

				ColorSegmentClass owner = FindClass(classes, range.LabelValue);
				byte label = (byte)owner.GrayValue;
				for (int i = 0; i < pixelCount; i++)
				{
					if (!cleaned[i])
					{
						continue;
					}
					labelBuffer[i] = label;
					renderBuffer[i * 3] = owner.RenderR;
					renderBuffer[i * 3 + 1] = owner.RenderG;
					renderBuffer[i * 3 + 2] = owner.RenderB;
				}
			}

			long totalArea = 0;
			for (int i = 0; i < pixelCount; i++)
			{
				if (labelBuffer[i] != 0)
				{
					totalArea++;
				}
			}

			ColorSegmentOutcome outcome = new ColorSegmentOutcome
			{
				LabelImage = new ImageData
				{
					ImageBuffer = labelBuffer,
					Size = labelBuffer.Length,
					Width = width,
					Height = height,
					PixelFormat = System.Windows.Media.PixelFormats.Gray8,
					DetailedPixelFormat = Mono8PixelFormat
				},
				RenderImage = new ImageData
				{
					ImageBuffer = renderBuffer,
					Size = renderBuffer.Length,
					Width = width,
					Height = height,
					PixelFormat = System.Windows.Media.PixelFormats.Rgb24,
					DetailedPixelFormat = Rgb24PixelFormat
				},
				TotalArea = totalArea,
				Passed = Judge(options, totalArea),
				Roi = roi
			};
			foreach (ColorSegmentClass cls in classes)
			{
				outcome.ClassNames.Add(cls.Name);
				outcome.GrayValues.Add(cls.GrayValue);
			}
			return outcome;
		}
		finally
		{
			Dispose(ref hsiI);
			Dispose(ref hsiS);
			Dispose(ref hsiH);
			Dispose(ref hsvV);
			Dispose(ref hsvS);
			Dispose(ref hsvH);
			Dispose(ref blue);
			Dispose(ref green);
			Dispose(ref red);
		}
	}

	private static ColorSegmentClass FindClass(List<ColorSegmentClass> classes, int labelValue)
	{
		foreach (ColorSegmentClass cls in classes)
		{
			if (cls.GrayValue == labelValue)
			{
				return cls;
			}
		}
		throw new InvalidOperationException($"颜色分割内部错误：类别灰度 {labelValue} 未登记。");
	}

	private static byte[] BuildRangeMask(HObject channel1, HObject channel2, HObject channel3,
		ColorSegmentRange range, bool hueWrap, int width, int height)
	{
		HObject region1 = null;
		HObject region2 = null;
		HObject region3 = null;
		HObject both = null;
		HObject matched = null;
		try
		{
			region1 = ThresholdRange(channel1, range.C1Low, range.C1High, hueWrap);
			region2 = ThresholdRange(channel2, range.C2Low, range.C2High, false);
			region3 = ThresholdRange(channel3, range.C3Low, range.C3High, false);
			HOperatorSet.Intersection(region1, region2, out both);
			try
			{
				HOperatorSet.Intersection(both, region3, out matched);
			}
			finally
			{
				both.Dispose();
			}
			return RegionToMask(matched, width, height);
		}
		finally
		{
			Dispose(ref matched);
			Dispose(ref region3);
			Dispose(ref region2);
			Dispose(ref region1);
		}
	}

	/// <summary>
	/// 单通道阈值。色相（HSV/HSI 通道一）允许 C1High &lt; C1Low，表示 [low,255]∪[0,high] 的圆形区间；
	/// 其它通道上下限颠倒时按空区域处理（不下溢成整幅）。
	/// </summary>
	private static HObject ThresholdRange(HObject image, int low, int high, bool hueWrap)
	{
		if (hueWrap && high < low)
		{
			HOperatorSet.Threshold(image, out HObject lower, low, 255);
			HOperatorSet.Threshold(image, out HObject upper, 0, high);
			try
			{
				HOperatorSet.Union2(lower, upper, out HObject union);
				return union;
			}
			finally
			{
				upper.Dispose();
				lower.Dispose();
			}
		}
		if (low > high)
		{
			HOperatorSet.GenEmptyRegion(out HObject empty);
			return empty;
		}
		HOperatorSet.Threshold(image, out HObject region, low, high);
		return region;
	}

	private static byte[] RegionToMask(HObject region, int width, int height)
	{
		HOperatorSet.RegionToBin(region, out HObject binary, 255, 0, width, height);
		try
		{
			HOperatorSet.GetImagePointer1(binary, out HTuple pointer, out HTuple _, out HTuple w, out HTuple h);
			using (pointer)
			using (w)
			using (h)
			{
				int maskWidth = w.I;
				int maskHeight = h.I;
				byte[] mask = new byte[maskWidth * maskHeight];
				Marshal.Copy((IntPtr)pointer.L, mask, 0, mask.Length);
				return mask;
			}
		}
		finally
		{
			binary.Dispose();
		}
	}

	private static HObject ToChannelImage(byte[] plane, int width, int height)
	{
		GCHandle handle = GCHandle.Alloc(plane, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject image, "byte", width, height, handle.AddrOfPinnedObject());
			return image;
		}
		finally
		{
			handle.Free();
		}
	}

	/// <summary>
	/// 检测区域掩膜：全图 / 矩形 / 圆环或扇形环，按像素中心判定（与颜色抽取的 Contains 口径一致：
	/// 矩形角度为宽度边到水平轴、顺时针为正；扇环起始角同样顺时针为正）。
	/// 不走 HALCON 的多边形/矩形区域栅格化，避免边界像素多算一圈（实测 gen_rectangle2 会把半像素边界算进来）。
	/// </summary>
	internal static bool[] BuildRoiMask(ColorSegmentRoi roi, int width, int height)
	{
		bool[] mask = new bool[width * height];
		if (roi.Type == 1)
		{
			for (int i = 0; i < mask.Length; i++)
			{
				mask[i] = true;
			}
			return mask;
		}
		if (roi.Type == 3 && (!(roi.OuterRadius > 0) || roi.InnerRadius < 0 || roi.OuterRadius <= roi.InnerRadius))
		{
			throw new InvalidOperationException(
				$"颜色分割扇环检测区域无效：内半径 {roi.InnerRadius}、外半径 {roi.OuterRadius}。");
		}

		GetBounds(roi, width, height, out int minX, out int maxX, out int minY, out int maxY);
		for (int y = minY; y <= maxY; y++)
		{
			for (int x = minX; x <= maxX; x++)
			{
				if (Contains(roi, x, y))
				{
					mask[y * width + x] = true;
				}
			}
		}
		return mask;
	}

	private static void GetBounds(ColorSegmentRoi roi, int width, int height,
		out int minX, out int maxX, out int minY, out int maxY)
	{
		double radiusX;
		double radiusY;
		if (roi.Type == 2)
		{
			double radians = roi.Angle * Math.PI / 180.0;
			double cos = Math.Cos(radians);
			double sin = Math.Sin(radians);
			double halfWidth = Math.Abs(roi.Width) / 2.0;
			double halfHeight = Math.Abs(roi.Height) / 2.0;
			radiusX = Math.Abs(halfWidth * cos) + Math.Abs(halfHeight * sin);
			radiusY = Math.Abs(halfWidth * sin) + Math.Abs(halfHeight * cos);
		}
		else
		{
			double outer = Math.Abs(roi.OuterRadius);
			radiusX = outer;
			radiusY = outer;
		}

		minX = Math.Max(0, (int)Math.Floor(roi.CenterX - radiusX));
		maxX = Math.Min(width - 1, (int)Math.Ceiling(roi.CenterX + radiusX));
		minY = Math.Max(0, (int)Math.Floor(roi.CenterY - radiusY));
		maxY = Math.Min(height - 1, (int)Math.Ceiling(roi.CenterY + radiusY));
	}

	private static bool Contains(ColorSegmentRoi roi, int x, int y)
	{
		double dx = x - roi.CenterX;
		double dy = y - roi.CenterY;
		if (roi.Type == 2)
		{
			double radians = roi.Angle * Math.PI / 180.0;
			double cos = Math.Cos(radians);
			double sin = Math.Sin(radians);
			double halfWidth = Math.Abs(roi.Width) / 2.0;
			double halfHeight = Math.Abs(roi.Height) / 2.0;
			double along = dx * cos + dy * sin;
			double across = -dx * sin + dy * cos;
			return along >= -halfWidth && along < halfWidth && across >= -halfHeight && across < halfHeight;
		}

		double distance = Math.Sqrt(dx * dx + dy * dy);
		if (distance < roi.InnerRadius || distance > roi.OuterRadius)
		{
			return false;
		}
		double extend = roi.AngleExtend;
		if (extend >= 360.0 || extend <= 0.0)
		{
			return true;
		}
		double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
		double relative = NormalizeDegrees(angle - roi.StartAngle);
		return relative <= extend;
	}

	private static double NormalizeDegrees(double degrees)
	{
		degrees %= 360.0;
		if (degrees < 0.0)
		{
			degrees += 360.0;
		}
		return degrees;
	}

	private static bool Judge(ColorSegmentOptions options, long totalArea)
	{
		if (!options.AreaLimitEnable)
		{
			return true;
		}
		return totalArea >= options.AreaLimitLow && totalArea <= options.AreaLimitHigh;
	}

	private static int ParseChannel(string[] fields, int rangeIndex, int fieldIndex, string fieldName)
	{
		int value = ParseField(fields, rangeIndex, fieldIndex, fieldName);
		if (value < 0 || value > 255)
		{
			throw new InvalidOperationException(
				$"颜色分割第 {rangeIndex + 1} 个颜色范围的 {fieldName} 取值 {value} 超出通道范围 0~255。");
		}
		return value;
	}

	private static int ParseNonNegative(string[] fields, int rangeIndex, int fieldIndex, string fieldName)
	{
		int value = ParseField(fields, rangeIndex, fieldIndex, fieldName);
		if (value < 0)
		{
			throw new InvalidOperationException(
				$"颜色分割第 {rangeIndex + 1} 个颜色范围的 {fieldName} 取值 {value} 不能为负。");
		}
		return value;
	}

	private static int ParseField(string[] fields, int rangeIndex, int fieldIndex, string fieldName)
	{
		if (!int.TryParse(fields[fieldIndex], NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException(
				$"颜色分割第 {rangeIndex + 1} 个颜色范围的 {fieldName} 无法解析：{fields[fieldIndex]}");
		}
		return value;
	}

	private static bool ParseFlag(string[] fields, int rangeIndex, int fieldIndex, string fieldName)
	{
		string text = fields[fieldIndex];
		if (text == "0")
		{
			return false;
		}
		if (text == "1")
		{
			return true;
		}
		throw new InvalidOperationException(
			$"颜色分割第 {rangeIndex + 1} 个颜色范围的 {fieldName} 取值无效（应为 0 或 1）：{text}");
	}

	private static void Dispose(ref HObject value)
	{
		value?.Dispose();
		value = null;
	}
}

/// <summary>
/// 类别渲染颜色：按原厂参数页颜色色块的换算（RangeInfo.SetColor:658-681 取三通道中点，
/// HSV2RGB:694-769 / HSI2RGB:771-812 转 RGB），保证输出渲染图与参数页色块同源。
/// </summary>
internal static class ColorSegmentColorMap
{
	public static (byte R, byte G, byte B) FromRange(ColorSegmentRange range)
	{
		if (range.ColorSpace == 1)
		{
			return (
				(byte)((range.C1High + range.C1Low) / 2),
				(byte)((range.C2High + range.C2Low) / 2),
				(byte)((range.C3High + range.C3Low) / 2));
		}
		int hue = range.C1High;
		if (range.C1High < range.C1Low)
		{
			hue = range.C1High + 255;
		}
		double h = (hue + range.C1Low) / 2.0;
		double s = (range.C2High + range.C2Low) / 2.0;
		double v = (range.C3High + range.C3Low) / 2.0;
		return range.ColorSpace == 2 ? HsvToRgb(h, s, v) : HsiToRgb(h, s, v);
	}

	private static (byte R, byte G, byte B) HsvToRgb(double h, double s, double v)
	{
		if (h > 255.0)
		{
			h -= 255.0;
		}
		int hh = (int)(h / 255.0 * 360.0);
		int ss = (int)(s / 255.0 * 100.0);
		int vv = (int)(v / 255.0 * 100.0);
		h = hh;
		s = ss;
		v = vv;
		if (h == 360.0)
		{
			h = 359.0;
		}
		double s1 = s / 100.0;
		double v1 = v / 100.0;
		if (s == 0.0)
		{
			byte gray = (byte)(v1 * 255.0);
			return (gray, gray, gray);
		}
		double r = 0.0;
		double g = 0.0;
		double b = 0.0;
		double sector = h / 60.0;
		int index = (int)sector;
		double fraction = sector - index;
		double p = v1 * (1.0 - s1);
		double q = v1 * (1.0 - fraction * s1);
		double t = v1 * (1.0 - (1.0 - fraction) * s1);
		switch (index)
		{
			case 0:
				r = v1;
				g = t;
				b = p;
				break;
			case 1:
				r = q;
				g = v1;
				b = p;
				break;
			case 2:
				r = p;
				g = v1;
				b = t;
				break;
			case 3:
				r = p;
				g = q;
				b = v1;
				break;
			case 4:
				r = t;
				g = p;
				b = v1;
				break;
			case 5:
				r = v1;
				g = p;
				b = q;
				break;
		}
		r *= 255.0;
		g *= 255.0;
		b *= 255.0;
		return (ClampToByte(r), ClampToByte(g), ClampToByte(b));
	}

	private static (byte R, byte G, byte B) HsiToRgb(double h, double s, double i)
	{
		if (h > 255.0)
		{
			h -= 255.0;
		}
		h /= 255.0;
		s /= 255.0;
		i /= 255.0;
		double r = 0.0;
		double g = 0.0;
		double b = 0.0;
		double hue = h * 2.0 * Math.PI;
		if (hue >= 0.0 && hue < Math.PI * 2.0 / 3.0)
		{
			b = i * (1.0 - s);
			r = i * (1.0 + s * Math.Cos(hue) / Math.Cos(Math.PI / 3.0 - hue));
			g = 3.0 * i - (r + b);
		}
		else if (hue >= Math.PI * 2.0 / 3.0 && hue < 4.1887902047863905)
		{
			r = i * (1.0 - s);
			g = i * (1.0 + s * Math.Cos(hue - Math.PI * 2.0 / 3.0) / Math.Cos(Math.PI - hue));
			b = 3.0 * i - (r + g);
		}
		else
		{
			g = i * (1.0 - s);
			b = i * (1.0 + s * Math.Cos(hue - 4.1887902047863905) / Math.Cos(5.235987755982989 - hue));
			r = 3.0 * i - (g + b);
		}
		return (ClampToByte(r * 255.0 + 0.5), ClampToByte(g * 255.0 + 0.5), ClampToByte(b * 255.0 + 0.5));
	}

	private static byte ClampToByte(double value)
	{
		if (value > 255.0)
		{
			return 255;
		}
		if (value < 0.0)
		{
			return 0;
		}
		return (byte)value;
	}
}
