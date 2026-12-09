using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.PeakFind;

/// <summary>检测区域（像素；角度为宽度轴，图像坐标顺时针为正）。</summary>
public sealed class PeakFindBox
{
	public PeakFindBox(double centerX, double centerY, double width, double height, double angleDegrees)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDegrees = angleDegrees;
	}

	public double CenterX { get; }

	public double CenterY { get; }

	public double Width { get; }

	public double Height { get; }

	public double AngleDegrees { get; }

	/// <summary>扫描方向（ROI 高度轴，图像坐标顺时针为正）。</summary>
	public double ScanAngleDegrees => AngleDegrees + 90d;
}

/// <summary>一次峰值查找的输入参数（键名与 IMVSPeakFindModuAlgorithm.xml 声明一致）。</summary>
public sealed class PeakFindOptions
{
	/// <summary>滤波尺寸（核半宽），范围 [1,50]（IMVSPeakFindModuAlgorithmTab.xml:46-56，默认 1）。</summary>
	public int HalfKernelSize { get; set; }

	/// <summary>边缘阈值，范围 [0,255]（IMVSPeakFindModuAlgorithmTab.xml:57-67，默认 30）。</summary>
	public int ContrastTH { get; set; }

	/// <summary>边缘极性：1=由黑到白、2=由白到黑、3=任意
	/// （IMVSPeakFindModuAlgorithmTab.xml:68-95，默认 1）。</summary>
	public int EdgePolarity { get; set; }

	/// <summary>扫描宽度，范围 [1,100]（IMVSPeakFindModuAlgorithmTab.xml:96-106，默认 1）。</summary>
	public int ScanWidth { get; set; }

	public bool NumLimitEnable { get; set; }

	public int NumLimitLow { get; set; }

	public int NumLimitHigh { get; set; }

	public bool EdgePointXLimitEnable { get; set; }

	public double EdgePointXLimitLow { get; set; }

	public double EdgePointXLimitHigh { get; set; }

	public bool EdgePointYLimitEnable { get; set; }

	public double EdgePointYLimitLow { get; set; }

	public double EdgePointYLimitHigh { get; set; }
}

/// <summary>一个边缘点（原厂 PeakFindResult 的 EdgePoint / CaliperEdge* 字段）。</summary>
public sealed class PeakFindEdge
{
	public double X { get; set; }

	public double Y { get; set; }

	/// <summary>梯度幅值（0..255 标度，见算法注释）。</summary>
	public double Score { get; set; }

	/// <summary>边缘极性：1=由黑到白、2=由白到黑。</summary>
	public int Polarity { get; set; }

	/// <summary>沿 ROI 扫描方向（高度轴）相对检测区中心的带符号距离。</summary>
	public double Bias { get; set; }

	/// <summary>1=通过坐标范围检查；0=超出检查范围。</summary>
	public int Status { get; set; }

	/// <summary>投影区域索引（按 ScanWidth 把 ROI 宽度轴分条）。</summary>
	public int CaliperIndex { get; set; }
}

/// <summary>模块输出（原厂 PeakFindResult 的端口字段）。</summary>
public sealed class PeakFindOutcome
{
	public int Status { get; set; }

	public List<PeakFindEdge> Edges { get; } = new List<PeakFindEdge>();

	/// <summary>最优点在 <see cref="Edges"/> 中的下标；-1 表示没有有效边缘。</summary>
	public int PeakIndex { get; set; } = -1;

	/// <summary>输出去除屏蔽区后的检测掩膜。</summary>
	public ImageData OutputMask { get; set; }
}

/// <summary>
/// 峰值查找（原厂 Location/IMVSPeakFindModu）：
/// 在矩形检测区内沿 ROI 高度轴（自上而下，原厂 FindOrient 被注释掉，固定按 Upper→Down 口径）
/// 做亚像素边缘提取，输出全部边缘点，并取梯度幅值最大的一点作为 Peak。
///
/// 证据：
///   · 端口：modules/Location/IMVSPeakFindModu/IMVSPeakFindModu.xml:31-163；
///   · 参数默认值：IMVSPeakFindModuAlgorithm.xml（HalfKernelSize=1、ContrastTH=30、
///     EdgePolarity=1、ScanWidth=1、NumLimitEnable=False、NumLimitLow=0、NumLimitHigh=99999、
///     EdgePointX/YLimitEnable=False、X/Y 范围 -99999..99999）；
///   · 枚举与显隐：IMVSPeakFindModuAlgorithmTab.xml:68-95、138-299；
///   · 原生算法入口：IMVSPeakFindModu.dll 字符串 <c>IMVSPeakFindModuAlg_Process</c>、
///     <c>MVDPeakFindCpp.dll</c> 的 <c>Only rectangle ROI supported</c> / <c>MaskImg</c>；
///   · 掩膜语义：同基类 <c>GenerateMaskImage</c>（IMVSPeakFindModu.dll 字符串），
///     输出掩膜按“检测区域 − 屏蔽区域”生成（与 ContourMatchAlgorithm.BuildDetectMask 同口径）。
///
/// HALCON 对标说明（差异登记）：原厂内部为 MVD 卡尺 SDK；本方用 gauss 平滑 + canny 亚像素边缘，
/// 沿 ROI 宽度轴按 ScanWidth 分条作为 CaliperIndex，沿高度轴计算 Bias。梯度幅值按 255 标度截断；
/// Bias 的正负方向以 ROI 高度轴正方向（图像坐标向下为正的旋转轴）为准。
/// </summary>
public static class PeakFindAlgorithm
{
	public const uint Mono8DetailedPixelFormat = 17301505u;

	/// <summary>Mono8 协议码（ImageData.IMVS_PIX_MONO8）。</summary>
	private const uint Mono8PixelFormat = 17301505u;

	public static HObject ToHImage(ImageData image)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		// framework 的 GetPixelFormatByProtocol 会把未知协议码折叠成 Gray8，16bit/彩色只能从 DetailedPixelFormat 分辨：
		// 本工具只迁移了 Mono8 链路，非 Mono8 显式拒绝，不能按 8 位把 2/3 字节每像素的缓冲静默截断。
		if (image.DetailedPixelFormat != 0 && image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException(
				$"峰值查找只支持黑白 8 位（Mono8）输入，当前像素格式 {image.DetailedPixelFormat}；请先转换为 Mono8。");
		}
		GCHandle handle = GCHandle.Alloc(image.ImageBuffer, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject himage, "byte", image.Width, image.Height, handle.AddrOfPinnedObject());
			return himage;
		}
		finally
		{
			handle.Free();
		}
	}

	public static PeakFindOutcome Run(ImageData image, ImageData mask, PeakFindBox box, PeakFindOptions options,
		List<(float[] Xs, float[] Ys)> blindAreas)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (box == null)
		{
			throw new ArgumentNullException(nameof(box));
		}
		if (options == null)
		{
			throw new ArgumentNullException(nameof(options));
		}
		if (!(box.Width > 0) || !(box.Height > 0))
		{
			throw new InvalidOperationException("峰值查找检测区域宽高必须大于 0：请先绘制检测区域。");
		}
		if (options.ScanWidth < 1)
		{
			throw new InvalidOperationException($"峰值查找扫描宽度必须不小于 1：{options.ScanWidth}");
		}
		if (options.HalfKernelSize < 1)
		{
			throw new InvalidOperationException($"峰值查找滤波尺寸必须不小于 1：{options.HalfKernelSize}");
		}

		PeakFindOutcome outcome = new PeakFindOutcome();
		blindAreas = blindAreas ?? new List<(float[] Xs, float[] Ys)>();
		using HObject himage = ToHImage(image);
		using HObject region = BuildDetectRegion(image.Width, image.Height, box, mask, blindAreas);
		using HObject reduced = region == null ? null : Reduce(himage, region);
		HObject work = reduced ?? himage;
		double sigma = Math.Max(0.4, options.HalfKernelSize / 2d);
		using HObject smoothed = Smooth(work, sigma);
		using HObject gradientX = Derivate(smoothed, sigma, "x");
		using HObject gradientY = Derivate(smoothed, sigma, "y");
		double low = Math.Max(0.5, options.ContrastTH / 2d);
		double high = Math.Max(low + 1d, options.ContrastTH);
		HOperatorSet.EdgesSubPix(smoothed, out HObject contours, "canny", Math.Clamp(sigma, 0.4, 5.0), low, high);
		using (contours)
		{
			int count = contours.CountObj();
			for (int index = 1; index <= count; index++)
			{
				using HObject contour = contours.SelectObj(index);
				ReadContourEdges(contour, himage, gradientX, gradientY, image.Width, image.Height,
					box, options, blindAreas, outcome.Edges);
			}
		}

		Judge(options, outcome);
		outcome.OutputMask = BuildDetectMask(image.Width, image.Height, box, mask, blindAreas);
		return outcome;
	}

	/// <summary>
	/// 把一条亚像素轮廓拆成边缘点：批量取梯度与两侧灰度，计算幅值/方向/极性/Bias/分条索引。
	/// 批量读取是为了避免逐点 P/Invoke（原厂同样按卡尺投影一次取整条）。
	/// </summary>
	private static void ReadContourEdges(HObject contour, HObject image, HObject gradientX, HObject gradientY,
		int imageWidth, int imageHeight, PeakFindBox box, PeakFindOptions options,
		List<(float[] Xs, float[] Ys)> blindAreas, List<PeakFindEdge> edges)
	{
		HOperatorSet.GetContourXld(contour, out HTuple rows, out HTuple columns);
		using (rows)
		using (columns)
		{
			int count = rows.Length;
			if (count == 0)
			{
				return;
			}
			using HTuple grayX = ReadGray(gradientX, rows, columns);
			using HTuple grayY = ReadGray(gradientY, rows, columns);
			double scanRadians = box.ScanAngleDegrees * Math.PI / 180d;
			double scanX = Math.Cos(scanRadians);
			double scanY = Math.Sin(scanRadians);
			double widthRadians = box.AngleDegrees * Math.PI / 180d;
			double widthX = Math.Cos(widthRadians);
			double widthY = Math.Sin(widthRadians);
			double[] nearRows = new double[count];
			double[] nearColumns = new double[count];
			double[] farRows = new double[count];
			double[] farColumns = new double[count];
			for (int i = 0; i < count; i++)
			{
				double x = columns[i].D;
				double y = rows[i].D;
				nearRows[i] = Math.Clamp(y - scanY * 2d, 0d, imageHeight - 1d);
				nearColumns[i] = Math.Clamp(x - scanX * 2d, 0d, imageWidth - 1d);
				farRows[i] = Math.Clamp(y + scanY * 2d, 0d, imageHeight - 1d);
				farColumns[i] = Math.Clamp(x + scanX * 2d, 0d, imageWidth - 1d);
			}
			using HTuple nearRowsTuple = new HTuple(nearRows);
			using HTuple nearColumnsTuple = new HTuple(nearColumns);
			using HTuple farRowsTuple = new HTuple(farRows);
			using HTuple farColumnsTuple = new HTuple(farColumns);
			using HTuple nearGray = ReadGray(image, nearRowsTuple, nearColumnsTuple);
			using HTuple farGray = ReadGray(image, farRowsTuple, farColumnsTuple);
			for (int i = 0; i < count; i++)
			{
				double x = columns[i].D;
				double y = rows[i].D;
				if (IsInAnyPolygon(x, y, blindAreas))
				{
					continue;
				}
				double gx = grayX[i].D;
				double gy = grayY[i].D;
				double magnitude = Math.Sqrt(gx * gx + gy * gy);
				if (magnitude < options.ContrastTH)
				{
					continue;
				}
				int polarity = nearGray[i].D <= farGray[i].D ? 1 : 2;
				if (options.EdgePolarity == 1 && polarity != 1)
				{
					continue;
				}
				if (options.EdgePolarity == 2 && polarity != 2)
				{
					continue;
				}
				double bias = (x - box.CenterX) * scanX + (y - box.CenterY) * scanY;
				double across = (x - box.CenterX) * widthX + (y - box.CenterY) * widthY;
				int caliperIndex = (int)Math.Floor((across + box.Width / 2d) / options.ScanWidth);
				caliperIndex = Math.Clamp(caliperIndex, 0, Math.Max(0, (int)Math.Ceiling(box.Width / options.ScanWidth) - 1));
				edges.Add(new PeakFindEdge
				{
					X = x,
					Y = y,
					Score = Math.Min(255d, magnitude),
					Polarity = polarity,
					Bias = bias,
					Status = 1,
					CaliperIndex = caliperIndex
				});
			}
		}
	}

	private static HTuple ReadGray(HObject image, HTuple rows, HTuple columns)
	{
		HOperatorSet.GetGrayval(image, rows, columns, out HTuple values);
		return values;
	}

	/// <summary>
	/// 输出判定（同族卡尺工具的 LimitJudge 口径）：逐点写 EdgeStatus，再按数量范围判定整体状态。
	/// 证据：IMVSPeakFindModu.dll 字符串 <c>CIMVSPeakFindModu::LimitJudge</c>；
	/// 参数名与范围见 IMVSPeakFindModuAlgorithmTab.xml:138-299。
	/// </summary>
	internal static void Judge(PeakFindOptions options, PeakFindOutcome outcome)
	{
		int valid = 0;
		int peakIndex = -1;
		double peakScore = double.NegativeInfinity;
		for (int i = 0; i < outcome.Edges.Count; i++)
		{
			PeakFindEdge edge = outcome.Edges[i];
			bool insideX = !options.EdgePointXLimitEnable
				|| (edge.X >= options.EdgePointXLimitLow && edge.X <= options.EdgePointXLimitHigh);
			bool insideY = !options.EdgePointYLimitEnable
				|| (edge.Y >= options.EdgePointYLimitLow && edge.Y <= options.EdgePointYLimitHigh);
			edge.Status = insideX && insideY ? 1 : 0;
			if (edge.Status != 1)
			{
				continue;
			}
			valid++;
			if (edge.Score > peakScore)
			{
				peakScore = edge.Score;
				peakIndex = i;
			}
		}
		bool pass = valid > 0;
		if (pass && options.NumLimitEnable)
		{
			pass = valid >= options.NumLimitLow && valid <= options.NumLimitHigh;
		}
		outcome.Status = pass ? 1 : 0;
		outcome.PeakIndex = pass ? peakIndex : -1;
	}

	private static HObject Reduce(HObject image, HObject region)
	{
		HOperatorSet.ReduceDomain(image, region, out HObject reduced);
		return reduced;
	}

	private static HObject Smooth(HObject image, double sigma)
	{
		HOperatorSet.SmoothImage(image, out HObject smoothed, "gauss", sigma);
		return smoothed;
	}

	private static HObject Derivate(HObject image, double sigma, string direction)
	{
		HOperatorSet.DerivateGauss(image, out HObject derivative, sigma, direction);
		return derivative;
	}

	/// <summary>
	/// 检测域 = ROI（矩形或整幅图）− 屏蔽多边形，并与可选输入掩膜相交。
	/// 返回 null 表示整幅图且无屏蔽/掩膜，调用方直接用原图。
	/// 四角与屏蔽区口径同 ContourMatchAlgorithm.BuildDetectRegion（图像坐标顺时针为正）。
	/// </summary>
	internal static HObject BuildDetectRegion(int imageWidth, int imageHeight, PeakFindBox box,
		ImageData mask, List<(float[] Xs, float[] Ys)> blindAreas)
	{
		bool hasBlindAreas = blindAreas != null && blindAreas.Count > 0;
		bool fullImage = box.Width >= imageWidth - 0.5 && box.Height >= imageHeight - 0.5
			&& Math.Abs(box.AngleDegrees) < 1e-6;
		if (fullImage && !hasBlindAreas && mask == null)
		{
			return null;
		}
		HObject region;
		if (fullImage)
		{
			HOperatorSet.GenRectangle1(out region, 0, 0, imageHeight - 1, imageWidth - 1);
		}
		else
		{
			double radians = box.AngleDegrees * Math.PI / 180d;
			double cos = Math.Cos(radians);
			double sin = Math.Sin(radians);
			double halfWidth = box.Width / 2d;
			double halfHeight = box.Height / 2d;
			double[] dx = { -halfWidth, halfWidth, halfWidth, -halfWidth };
			double[] dy = { -halfHeight, -halfHeight, halfHeight, halfHeight };
			double[] rows = new double[4];
			double[] columns = new double[4];
			for (int i = 0; i < 4; i++)
			{
				columns[i] = box.CenterX + dx[i] * cos - dy[i] * sin;
				rows[i] = box.CenterY + dx[i] * sin + dy[i] * cos;
			}
			HOperatorSet.GenRegionPolygonFilled(out region, new HTuple(rows), new HTuple(columns));
		}
		try
		{
			if (mask != null)
			{
				if (mask.Width != imageWidth || mask.Height != imageHeight)
				{
					throw new InvalidOperationException(
						$"峰值查找输入掩膜尺寸 {mask.Width}x{mask.Height} 与输入图像 {imageWidth}x{imageHeight} 不一致");
				}
				using HObject maskImage = ToHImage(mask);
				HOperatorSet.Threshold(maskImage, out HObject maskRegion, 1, 255);
				using (maskRegion)
				{
					HOperatorSet.Intersection(region, maskRegion, out HObject intersect);
					region.Dispose();
					region = intersect;
				}
			}
			if (hasBlindAreas)
			{
				foreach ((float[] xs, float[] ys) in blindAreas)
				{
					if (xs.Length < 3 || xs.Length != ys.Length)
					{
						continue;
					}
					double[] polygonRows = ys.Select(value => (double)value).ToArray();
					double[] polygonColumns = xs.Select(value => (double)value).ToArray();
					HOperatorSet.GenRegionPolygonFilled(out HObject blindRegion, new HTuple(polygonRows), new HTuple(polygonColumns));
					try
					{
						HOperatorSet.Difference(region, blindRegion, out HObject remain);
						region.Dispose();
						region = remain;
					}
					finally
					{
						blindRegion.Dispose();
					}
				}
			}
			return region;
		}
		catch
		{
			region.Dispose();
			throw;
		}
	}

	/// <summary>点是否落在任一屏蔽多边形内（与 HALCON 区域差集同一份几何，用于边缘点复核）。</summary>
	internal static bool IsInAnyPolygon(double x, double y, List<(float[] Xs, float[] Ys)> areas)
	{
		if (areas == null)
		{
			return false;
		}
		foreach ((float[] xs, float[] ys) in areas)
		{
			if (xs == null || ys == null || xs.Length < 3 || xs.Length != ys.Length)
			{
				continue;
			}
			bool inside = false;
			for (int i = 0, j = xs.Length - 1; i < xs.Length; j = i++)
			{
				if ((ys[i] > y) != (ys[j] > y)
					&& x < (xs[j] - xs[i]) * (y - ys[i]) / (ys[j] - ys[i]) + xs[i])
				{
					inside = !inside;
				}
			}
			if (inside)
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 输出掩膜：检测域内 255、域外 0（含屏蔽区与输入掩膜）。
	/// 证据：IMVSPeakFindModu.xml:109-116 的 OutputMask；原生字符串 <c>GenerateMaskImage</c>；
	/// 计算口径同 ContourMatchAlgorithm.BuildDetectMask。
	/// </summary>
	internal static ImageData BuildDetectMask(int imageWidth, int imageHeight, PeakFindBox box,
		ImageData mask, List<(float[] Xs, float[] Ys)> blindAreas)
	{
		byte[] buffer = new byte[imageWidth * imageHeight];
		HObject region = BuildDetectRegion(imageWidth, imageHeight, box, mask, blindAreas);
		if (region == null)
		{
			for (int i = 0; i < buffer.Length; i++)
			{
				buffer[i] = 255;
			}
		}
		else
		{
			try
			{
				HOperatorSet.RegionToBin(region, out HObject binary, 255, 0, imageWidth, imageHeight);
				try
				{
					HOperatorSet.GetImagePointer1(binary, out HTuple pointer, out HTuple type, out HTuple width, out HTuple height);
					Marshal.Copy(new IntPtr(pointer.L), buffer, 0, buffer.Length);
				}
				finally
				{
					binary.Dispose();
				}
			}
			finally
			{
				region.Dispose();
			}
		}
		return new ImageData
		{
			Width = imageWidth,
			Height = imageHeight,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8DetailedPixelFormat
		};
	}
}
