using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;
using PlatformRoiBox = SunEyeVision.PlatformSDKCS.RoiBox;

namespace SunEyeVision.Tool.BlobFind;

/// <summary>
/// 斑点查找模块（原厂 Location/IMVSBlobFindModu）。
/// 职责：输入图像 + 检测区/掩膜/屏蔽区 + 阈值与特征筛选 → 逐 Blob 结果 → 发布输出端口；
/// 参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class BlobFindModule : SevModule
{
	private IntPtr _contourBuffer = IntPtr.Zero;

	public BlobFindModule(object param)
		: base(param, "IMVSBlobFindModu")
	{
	}

	/// <summary>
	/// 创建后写默认值：ROI 全屏头与空屏蔽区。
	/// 原厂 BlobFindParam 构造建立 <c>new BlobFindRoiManager(this, "RoiType", "Full Box SectorRing Polygon Sector")</c>
	/// （ToolPackages/Location-BlobFind/IMVSBlobFindModuCs.decompiled.cs:2125），
	/// 参数页 FullScreenEnable=True（IMVSBlobFindModuAlgorithmTab.xml:105）。
	/// 仅当参数不存在时写，重开方案不覆盖用户设置。
	/// </summary>
	protected override void OnModuleCreated()
	{
		BlobFindParam toolParam = new BlobFindParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		if (image.PixelFormat.BitsPerPixel != 8 || image.ImageBuffer.Length != image.Width * image.Height)
		{
			throw new NotSupportedException(
				$"斑点查找当前仅支持 MONO8 图像，输入像素格式={image.PixelFormat}（协议值 {image.DetailedPixelFormat}）。");
		}
		ImageData mask = ReadInputMask();
		List<BlobRoi> rois = ReadRois(image.Width, image.Height);
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		BlobFindOptions options = ReadOptions();

		long started = Stopwatch.GetTimestamp();
		BlobFindOutcome outcome = BlobFindAlgorithm.Run(image, mask, rois, blindAreas, options);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, rois, image, runTime);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"斑点查找缺少输入端口 InputImage（检查 IMVSBlobFindModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"斑点查找缺少输入端口 InputImage/InImage（检查 IMVSBlobFindModu.xml 声明）");
		object raw = leaf.GetValue(ExecuteCount, 0);
		if (raw == null && ExecuteCount != uint.MaxValue)
		{
			// 轮次错位兜底：请求轮(模块 ExecuteCount)可能落后/超前于端口轮（实测
			// 请求轮=0、端口轮=15、上游轮=14），GetValue 计数校验会拒绝并返回 null。
			// 与框架基类 SevModule.ReadInputImageValue 同口径，取端口最新值。
			raw = leaf.GetValue(uint.MaxValue, 0);
		}
		if (raw is ImageData direct && direct.ImageBuffer != null && direct.Width > 0 && direct.Height > 0)
		{
			return direct;
		}
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			byte[] buffer = chunk.GetData();
			int width = ReadLeafInt("InputImage", "InImageWidth");
			int height = ReadLeafInt("InputImage", "InImageHeight");
			int pixelFormat = ReadLeafInt("InputImage", "InImagePixelFormat");
			if (buffer == null || buffer.Length == 0 || width <= 0 || height <= 0)
			{
				throw new InvalidOperationException(
					$"斑点查找未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
					$"尺寸={width}x{height}，像素格式={pixelFormat}");
			}
			return new ImageData
			{
				ImageBuffer = buffer,
				Size = buffer.Length,
				Width = width,
				Height = height,
				PixelFormat = ImageData.GetPixelFormatByProtocol((uint)pixelFormat),
				DetailedPixelFormat = (uint)pixelFormat
			};
		}
		throw new InvalidOperationException(
			$"斑点查找未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	/// <summary>可选输入掩膜（InputMask/InMask）。原厂由 <c>BlobFindRoiManager.MaskImage</c> 写 ROIAreaType=1。</summary>
	private ImageData ReadInputMask()
	{
		SevIO leaf = Inputs["InputMask"]?.Children["InMask"];
		if (leaf == null || leaf.RelateIO == null)
		{
			return null;
		}
		object raw = leaf.GetValue(ExecuteCount, 0);
		if (raw is ImageData direct && direct.ImageBuffer != null)
		{
			if (direct.PixelFormat.BitsPerPixel != 8)
			{
				throw new NotSupportedException(
					$"斑点查找输入掩膜仅支持 MONO8，实际像素格式={direct.PixelFormat}（协议值 {direct.DetailedPixelFormat}）。");
			}
			return direct;
		}
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			byte[] buffer = chunk.GetData();
			int width = ReadLeafInt("InputMask", "InMaskWidth");
			int height = ReadLeafInt("InputMask", "InMaskHeight");
			int pixelFormat = ReadLeafInt("InputMask", "InMaskPixelFormat");
			if (buffer == null || buffer.Length == 0 || width <= 0 || height <= 0)
			{
				throw new InvalidOperationException(
					$"斑点查找掩膜输入（InputMask.InMask）已连接但数据不全：缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
					$"尺寸={width}x{height}");
			}
			ImageData mask = new ImageData
			{
				ImageBuffer = buffer,
				Size = buffer.Length,
				Width = width,
				Height = height,
				PixelFormat = ImageData.GetPixelFormatByProtocol((uint)pixelFormat),
				DetailedPixelFormat = (uint)pixelFormat
			};
			if (mask.PixelFormat.BitsPerPixel != 8)
			{
				throw new NotSupportedException(
					$"斑点查找输入掩膜仅支持 MONO8，实际像素格式={mask.PixelFormat}（协议值 {pixelFormat}）。");
			}
			return mask;
		}
		throw new InvalidOperationException(
			$"斑点查找掩膜输入（InputMask.InMask）已连接但本次执行无图像：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(uint.MaxValue, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private double ReadInputDouble(string leafName, double fallback)
	{
		object value = Inputs[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private bool IsConnected(string name)
	{
		return Inputs[name]?.RelateIO != null;
	}

	/// <summary>
	/// 生效检测区列表：继承端口（盒/环）优先，其次参数页多 ROI 条目流（RoiMaxNum=16）。
	/// 原厂 RoiType 二进制为 bRoiType+bVersion+载荷 的条目流（SevRoiCodec.ParseEntries）。
	/// 空列表表示整幅图。
	/// </summary>
	private List<BlobRoi> ReadRois(int width, int height)
	{
		List<BlobRoi> rois = new List<BlobRoi>();
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			double inner = ReadInputDouble("roiAnnulusInnerRadius", 0);
			double outer = ReadInputDouble("roiAnnulusOuterRadius", 0);
			rois.Add(new BlobRoi
			{
				IsAnnulus = true,
				AnnulusCenterX = ReadInputDouble("roiAnnulusCenterX", 0),
				AnnulusCenterY = ReadInputDouble("roiAnnulusCenterY", 0),
				InnerRadius = inner,
				OuterRadius = outer,
				StartAngle = ReadInputDouble("roiAnnulusStartAngle", 0),
				AngleExtend = ReadInputDouble("roiAnnulusAngleExtend", 360)
			});
			return rois;
		}
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			double widthPx = ReadInputDouble("roiwidth", 0);
			double heightPx = ReadInputDouble("roiheight", 0);
			if (widthPx > 0 && heightPx > 0)
			{
				rois.Add(new BlobRoi
				{
					CenterX = ReadInputDouble("roicenterx", 0),
					CenterY = ReadInputDouble("roicentery", 0),
					Width = widthPx,
					Height = heightPx,
					AngleDegrees = ReadInputDouble("roiangle", 0)
				});
				return rois;
			}
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			return rois;
		}
		List<byte[]> entries = SevRoiCodec.ParseEntries(data);
		foreach (byte[] entry in entries)
		{
			switch (entry[0])
			{
				case (byte)RoiType.ROI_TYPE_IMAGE:
					// 整幅图条目：与其它条目并存时按整幅图处理（原厂全屏头亦为 [1][0]）。
					rois.Clear();
					return rois;

				case (byte)RoiType.ROI_TYPE_BOX:
				{
					PlatformRoiBox box = SevRoiCodec.ToStructure<PlatformRoiBox>(entry);
					rois.Add(new BlobRoi
					{
						CenterX = box.fCenterX * width,
						CenterY = box.fCenterY * height,
						Width = box.fWidth * width,
						Height = box.fHeight * height,
						AngleDegrees = box.fAngle
					});
					break;
				}

				case (byte)RoiType.ROI_TYPE_ANNULUS:
				{
					RoiAnnulus annulus = SevRoiCodec.ToStructure<RoiAnnulus>(entry);
					rois.Add(new BlobRoi
					{
						IsAnnulus = true,
						AnnulusCenterX = annulus.stCenterPoint.fX * width,
						AnnulusCenterY = annulus.stCenterPoint.fY * height,
						InnerRadius = annulus.fInnerRadius * width,
						OuterRadius = annulus.fOuterRadius * width,
						StartAngle = annulus.fStartAngle,
						AngleExtend = annulus.fEndAngle - annulus.fStartAngle
					});
					break;
				}

				case (byte)RoiType.ROI_TYPE_POLYGON:
				{
					uint vertexCount = BitConverter.ToUInt32(entry, 2);
					if (vertexCount < 3 || vertexCount > SevRoiCodec.MaxPolygonVertexCount)
					{
						throw new InvalidOperationException($"斑点查找多边形 ROI 顶点数 {vertexCount} 超出 3..{SevRoiCodec.MaxPolygonVertexCount}。");
					}
					float[] xs = new float[vertexCount];
					float[] ys = new float[vertexCount];
					for (int i = 0; i < vertexCount; i++)
					{
						int offset = 6 + i * 8;
						xs[i] = BitConverter.ToSingle(entry, offset) * width;
						ys[i] = BitConverter.ToSingle(entry, offset + 4) * height;
					}
					rois.Add(new BlobRoi { IsPolygon = true, PolygonXs = xs, PolygonYs = ys });
					break;
				}

				case (byte)RoiType.ROI_TYPE_SECTORCALIPER:
				{
					RoiSectorCaliper sector = SevRoiCodec.ToStructure<RoiSectorCaliper>(entry);
					rois.Add(SectorToAnnulus(sector, width, height));
					break;
				}

				default:
					throw new NotSupportedException(
						$"斑点查找不支持 ROI 类型 {entry[0]}：支持 整幅图/矩形/扇环/多边形/扇形。");
			}
		}
		return rois;
	}

	/// <summary>扇形 ROI（三点弧）→ 环形扇区；几何与像素统计同一口径。</summary>
	private static BlobRoi SectorToAnnulus(RoiSectorCaliper sector, int imageWidth, int imageHeight)
	{
		double startX = sector.fStartX * imageWidth;
		double startY = sector.fStartY * imageHeight;
		double endX = sector.fEndX * imageWidth;
		double endY = sector.fEndY * imageHeight;
		double radius = sector.fRadius * imageWidth;
		if (!(radius > 0))
		{
			throw new InvalidOperationException("斑点查找扇形 ROI 半径无效。");
		}
		double dx = endX - startX;
		double dy = endY - startY;
		double chord = Math.Sqrt(dx * dx + dy * dy);
		if (!(chord > 0) || chord > 2d * radius)
		{
			throw new InvalidOperationException("斑点查找扇形 ROI 的起终点无法确定圆心。");
		}
		double midX = (startX + endX) / 2d;
		double midY = (startY + endY) / 2d;
		double half = Math.Sqrt(Math.Max(0d, radius * radius - (chord / 2d) * (chord / 2d)));
		double verticalX = -dy / chord;
		double verticalY = dx / chord;
		double centerX = midX + verticalX * half;
		double centerY = midY + verticalY * half;
		if (sector.nClockWise == 0)
		{
			centerX = midX - verticalX * half;
			centerY = midY - verticalY * half;
		}
		double startAngle = Math.Atan2(startY - centerY, startX - centerX) * 180d / Math.PI;
		double endAngle = Math.Atan2(endY - centerY, endX - centerX) * 180d / Math.PI;
		double delta = (endAngle - startAngle) % 360d;
		if (delta < 0)
		{
			delta += 360d;
		}
		if (sector.nLargeArc != 0 && delta < 180d)
		{
			delta += 360d;
		}
		return new BlobRoi
		{
			IsAnnulus = true,
			AnnulusCenterX = centerX,
			AnnulusCenterY = centerY,
			InnerRadius = 0d,
			OuterRadius = radius,
			StartAngle = startAngle,
			AngleExtend = delta
		};
	}

	private BlobFindOptions ReadOptions()
	{
		BlobFindOptions options = new BlobFindOptions
		{
			ThresholdType = ParseInt("ThresholdType"),
			Polarity = ParseInt("Polarity"),
			LowThreshold = ParseInt("LowThreshold"),
			HightThreshold = ParseInt("HightThreshold"),
			LowSoftThreshold = ParseIntDefault("LowSoftThreshold", 100),
			HightSoftThreshold = ParseIntDefault("HightSoftThreshold", 150),
			Softness = ParseIntDefault("Softness", 254),
			SoftLeftRatio = ParseIntDefault("SoftLeftRatio", 5),
			SoftRightRatio = ParseIntDefault("SoftRightRatio", 5),
			SoftLowRatio = ParseIntDefault("SoftLowRatio", 40),
			SoftHighRatio = ParseIntDefault("SoftHighRatio", 60),
			FindNum = ParseInt("FindNum"),
			HoleMinArea = ParseIntDefault("HoleMinArea", 0),
			SelectByArea = ParseBool("SelectByArea"),
			MinArea = ParseInt("MinArea"),
			MaxArea = ParseInt("MaxArea"),
			SelectByPerimeter = ParseBool("SelectByPerimeter"),
			MinPerimeter = ParseInt("MinPerimeter"),
			MaxPerimeter = ParseInt("MaxPerimeter"),
			SelectByShortAxis = ParseBool("SelectByShortAxis"),
			MinShortAxis = ParseInt("MinShortAxis"),
			MaxShortAxis = ParseInt("MaxShortAxis"),
			SelectByLongAxis = ParseBool("SelectByLongAxis"),
			MinLongAxis = ParseInt("MinLongAxis"),
			MaxLongAxis = ParseInt("MaxLongAxis"),
			SelectByCircularuty = ParseBool("SelectByCircularuty"),
			MinCircularity = ParseDouble("MinCircularity"),
			MaxCircularity = ParseDouble("MaxCircularity"),
			SelectByRectangularity = ParseBool("SelectByRectangularity"),
			MinRectangularity = ParseDouble("MinRectangularity"),
			MaxRectangularity = ParseDouble("MaxRectangularity"),
			SelectByCentraBias = ParseBool("SelectByCentraBias"),
			MinCenterBias = ParseDouble("MinCenterBias"),
			MaxCenterBias = ParseDouble("MaxCenterBias"),
			AxisRatioEnable = ParseBool("AxisRatioEnable"),
			MinAxisRatio = ParseDouble("MinAxisRatio"),
			MaxAxisRatio = ParseDouble("MaxAxisRatio"),
			SortFeature = ParseInt("SortFeature"),
			SortMode = ParseInt("SortMode"),
			Connectivity = ParseInt("connectivity"),
			SelectByBoxAngle = ParseBool("SelectByBoxAngle"),
			MinBoxAngle = ParseDouble("MinBoxAngle"),
			MaxBoxAngle = ParseDouble("MaxBoxAngle"),
			SelectByRectWidth = ParseBool("SelectByRectWidth"),
			MinRectWidth = ParseDouble("MinRectWidth"),
			MaxRectWidth = ParseDouble("MaxRectWidth"),
			SelectByRectHeight = ParseBool("SelectByRectHeight"),
			MinRectHeight = ParseDouble("MinRectHeight"),
			MaxRectHeight = ParseDouble("MaxRectHeight"),
			SelectByHistInfo = ParseBoolDefault("SelectByHistInfo", false),
			MaxAreaInnerRectNum = ParseIntDefault("MaxAreaInnerRectNum", 0),
			OverlapRatio = ParseIntDefault("OverlapRatio", 0),
			MaxOutPixelNumEnable = ParseBool("MaxOutPixelNumEnable"),
			MaxOutPixelNum = ParseInt("MaxOutPixelNum"),
			OKWhenNumIsZero = ParseBool("OKWhenNumIsZero"),
			BlobContourType = ParseInt("BlobContourType"),
			BolbImageEnable = ParseBool("BolbImageEnable"),
			BinaryImageEnable = ParseBool("BinaryImageEnable"),
			BlobNumLimitEnable = ParseBool("BlobNumLimitEnable"),
			BlobNumLimitLow = ParseInt("BlobNumLimitLow"),
			BlobNumLimitHigh = ParseInt("BlobNumLimitHigh"),
			BlobAreaLimitEnable = ParseBool("BlobAreaLimitEnable"),
			BlobAreaLimitLow = ParseDouble("BlobAreaLimitLow"),
			BlobAreaLimitHigh = ParseDouble("BlobAreaLimitHigh"),
			BlobTotalAreaLimitEnable = ParseBool("BlobTotalAreaLimitEnable"),
			BlobTotalAreaLimitLow = ParseDouble("BlobTotalAreaLimitLow"),
			BlobTotalAreaLimitHigh = ParseDouble("BlobTotalAreaLimitHigh"),
			CentroidXLimitEnable = ParseBool("CentroidXLimitEnable"),
			CentroidXLimitLow = ParseDouble("CentroidXLimitLow"),
			CentroidXLimitHigh = ParseDouble("CentroidXLimitHigh"),
			CentroidYLimitEnable = ParseBool("CentroidYLimitEnable"),
			CentroidYLimitLow = ParseDouble("CentroidYLimitLow"),
			CentroidYLimitHigh = ParseDouble("CentroidYLimitHigh"),
			AngleLimitEnable = ParseBool("AngleLimitEnable"),
			AngleLimitLow = ParseDouble("AngleLimitLow"),
			AngleLimitHigh = ParseDouble("AngleLimitHigh"),
			CenterXLimitEnable = ParseBool("CenterXLimitEnable"),
			CenterXLimitLow = ParseDouble("CenterXLimitLow"),
			CenterXLimitHigh = ParseDouble("CenterXLimitHigh"),
			CenterYLimitEnable = ParseBool("CenterYLimitEnable"),
			CenterYLimitLow = ParseDouble("CenterYLimitLow"),
			CenterYLimitHigh = ParseDouble("CenterYLimitHigh"),
			BoxHeightLimitEnable = ParseBool("BoxHeightLimitEnable"),
			BoxHeightLimitLow = ParseDouble("BoxHeightLimitLow"),
			BoxHeightLimitHigh = ParseDouble("BoxHeightLimitHigh"),
			BoxWidthLimitEnable = ParseBool("BoxWidthLimitEnable"),
			BoxWidthLimitLow = ParseDouble("BoxWidthLimitLow"),
			BoxWidthLimitHigh = ParseDouble("BoxWidthLimitHigh"),
			PerimeterLimitEnable = ParseBool("PerimeterLimitEnable"),
			PerimeterLimitLow = ParseDouble("PerimeterLimitLow"),
			PerimeterLimitHigh = ParseDouble("PerimeterLimitHigh"),
			LongAxisLimitEnable = ParseBool("LongAxisLimitEnable"),
			LongAxisLimitLow = ParseDouble("LongAxisLimitLow"),
			LongAxisLimitHigh = ParseDouble("LongAxisLimitHigh"),
			ShortAxisLimitEnable = ParseBool("ShortAxisLimitEnable"),
			ShortAxisLimitLow = ParseDouble("ShortAxisLimitLow"),
			ShortAxisLimitHigh = ParseDouble("ShortAxisLimitHigh"),
			CircularityLimitEnable = ParseBool("CircularityLimitEnable"),
			CircularityLimitLow = ParseDouble("CircularityLimitLow"),
			CircularityLimitHigh = ParseDouble("CircularityLimitHigh"),
			RectangularityLimitEnable = ParseBool("RectangularityLimitEnable"),
			RectangularityLimitLow = ParseDouble("RectangularityLimitLow"),
			RectangularityLimitHigh = ParseDouble("RectangularityLimitHigh"),
			ScoreLimitEnable = ParseBoolDefault("ScoreLimitEnable", false),
			ScoreLimitLow = ParseDoubleDefault("ScoreLimitLow", 0),
			ScoreLimitHigh = ParseDoubleDefault("ScoreLimitHigh", 1),
			AreaWeight = ParseIntDefault("AreaWeight", 100),
			PerimeterWeight = ParseIntDefault("PerimeterWeight", 100),
			ShortAxisWeight = ParseIntDefault("ShortAxisWeight", 100),
			LongAxisWeight = ParseIntDefault("LongAxisWeight", 100),
			RatioWeight = ParseIntDefault("RatioWeight", 100),
			CircularityWeight = ParseIntDefault("CircularityWeight", 100),
			RectangularityWeight = ParseIntDefault("RectangularityWeight", 100),
			CentraBiasWeight = ParseIntDefault("CentraBiasWeight", 100),
			BoxAngleWeight = ParseIntDefault("BoxAngleWeight", 0),
			RectWidthWeight = ParseIntDefault("RectWidthWeight", 0),
			RectHeightWeight = ParseIntDefault("RectHeightWeight", 0)
		};
		if (options.BlobContourType < 0 || options.BlobContourType > 2)
		{
			throw new InvalidOperationException($"斑点查找轮廓输出类型 {options.BlobContourType} 不在 0..2（不输出/无序/有序）。");
		}
		_contourType = options.BlobContourType;
		return options;
	}

	/// <summary>回填输出（端口名照 IMVSBlobFindModu.xml Output 分类逐字对应）。</summary>
	private void PublishResult(BlobFindOutcome outcome, List<BlobRoi> rois, ImageData image, double runTime)
	{
		List<BlobItem> blobs = outcome.Blobs;
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		PublishOutputValue(RequireOutput("ModuStatus"), new object[] { outcome.ModuStatus });
		ReportedResultOk = outcome.ModuStatus == 1;
		PublishOutputValue(RequireOutput("BlobStatus"), blobs.Select(_ => (object)1).ToArray());
		PublishOutputValue(RequireOutput("BlobNum"), new object[] { blobs.Count });
		PublishOutputValue(RequireOutput("Area"), blobs.Select(b => (object)(float)b.Area).ToArray());
		PublishOutputValue(RequireOutput("TotalArea"), new object[] { (float)outcome.TotalArea });

		SevIO centroid = RequireOutput("CentroidPoint");
		PublishOutputValue(centroid.Children["CentroidX"], blobs.Select(b => (object)(float)b.CentroidX).ToArray());
		PublishOutputValue(centroid.Children["CentroidY"], blobs.Select(b => (object)(float)b.CentroidY).ToArray());

		SevIO box = RequireOutput("MinBoudingRect");
		PublishOutputValue(box.Children["CenterPoint"].Children["CenterX"], blobs.Select(b => (object)(float)b.BoxCenterX).ToArray());
		PublishOutputValue(box.Children["CenterPoint"].Children["CenterY"], blobs.Select(b => (object)(float)b.BoxCenterY).ToArray());
		PublishOutputValue(box.Children["BoxWidth"], blobs.Select(b => (object)(float)b.BoxWidth).ToArray());
		PublishOutputValue(box.Children["BoxHeight"], blobs.Select(b => (object)(float)b.BoxHeight).ToArray());
		PublishOutputValue(box.Children["Angle"], blobs.Select(b => (object)(float)b.BoxAngle).ToArray());

		PublishOutputValue(RequireOutput("MinGrayValue"), blobs.Select(b => (object)(float)b.MinGray).ToArray());
		PublishOutputValue(RequireOutput("MaxGrayValue"), blobs.Select(b => (object)(float)b.MaxGray).ToArray());
		PublishOutputValue(RequireOutput("GrayContrast"), blobs.Select(b => (object)(float)b.Contrast).ToArray());

		// 最大内接矩形：仅排序截断后的前 MaxAreaInnerRectNum 个 Blob 计算（原厂探针同口径）。
		List<BlobItem> inscribed = blobs.Where(b => b.HasInscribed).ToList();
		SevIO inner = RequireOutput("MaxAreaInnerRect");
		PublishOutputValue(inner.Children["MaxAreaInnerRectCenterPoint"].Children["MaxAreaInnerRectCenterX"], inscribed.Select(b => (object)(float)b.InscribedCenterX).ToArray());
		PublishOutputValue(inner.Children["MaxAreaInnerRectCenterPoint"].Children["MaxAreaInnerRectCenterY"], inscribed.Select(b => (object)(float)b.InscribedCenterY).ToArray());
		PublishOutputValue(inner.Children["MaxAreaInnerRectWidth"], inscribed.Select(b => (object)(float)b.InscribedWidth).ToArray());
		PublishOutputValue(inner.Children["MaxAreaInnerRectHeight"], inscribed.Select(b => (object)(float)b.InscribedHeight).ToArray());
		PublishOutputValue(inner.Children["MaxAreaInnerRectAngle"], inscribed.Select(b => (object)(float)b.InscribedAngle).ToArray());

		SevIO rect = RequireOutput("BlobRect");
		PublishOutputValue(rect.Children["RectPoint"].Children["BlobRectX"], blobs.Select(b => (object)(float)b.RectCenterX).ToArray());
		PublishOutputValue(rect.Children["RectPoint"].Children["BlobRectY"], blobs.Select(b => (object)(float)b.RectCenterY).ToArray());
		PublishOutputValue(rect.Children["BlobRectWidth"], blobs.Select(b => (object)(float)b.RectWidth).ToArray());
		PublishOutputValue(rect.Children["BlobRectHeight"], blobs.Select(b => (object)(float)b.RectHeight).ToArray());

		PublishOutputValue(RequireOutput("BlobRectUpLeftX"), blobs.Select(b => (object)(float)b.RectLeft).ToArray());
		PublishOutputValue(RequireOutput("BlobRectUpLeftY"), blobs.Select(b => (object)(float)b.RectTop).ToArray());
		PublishOutputValue(RequireOutput("BlobRectBottomRightX"), blobs.Select(b => (object)(float)b.RectRight).ToArray());
		PublishOutputValue(RequireOutput("BlobRectBottomRightY"), blobs.Select(b => (object)(float)b.RectBottom).ToArray());
		PublishOutputValue(RequireOutput("BlobAngle"), blobs.Select(b => (object)(float)b.BoxAngle).ToArray());
		PublishOutputValue(RequireOutput("Perimeter"), blobs.Select(b => (object)(float)b.Perimeter).ToArray());
		PublishOutputValue(RequireOutput("LongAxis"), blobs.Select(b => (object)(float)b.LongAxis).ToArray());
		PublishOutputValue(RequireOutput("ShortAxis"), blobs.Select(b => (object)(float)b.ShortAxis).ToArray());
		PublishOutputValue(RequireOutput("Circularity"), blobs.Select(b => (object)(float)b.Circularity).ToArray());
		PublishOutputValue(RequireOutput("Rectangularity"), blobs.Select(b => (object)(float)b.Rectangularity).ToArray());
		// Score：原厂判据见 BlobFindOptions.ScoreLimitEnable 注释（探针实测输入输出见 blob-probe）。
		PublishOutputValue(RequireOutput("Score"), blobs.Select(b => (object)(float)b.Score).ToArray());

		PublishImage(RequireOutput("BinaryImageComb"), "BinaryImage", "BinaryImageWidth", "BinaryImageHeight", "BinaryImagePixelFormat", outcome.BinaryImage);
		PublishImage(RequireOutput("BlobImageComb"), "BlobImage", "BlobImageWidth", "BlobImageHeight", "BlobImagePixelFormat", outcome.BlobImage);
		PublishRoiOutputs(rois, image.Width, image.Height);
		PublishContours(blobs);
		PublishImage(RequireOutput("OutputMask"), "OutMask", "OutMaskWidth", "OutMaskHeight", "OutMaskPixelFormat", outcome.OutputMask);
	}

	private void PublishImage(SevIO port, string leafName, string widthLeaf, string heightLeaf, string formatLeaf, ImageData image)
	{
		SevIO leaf = port.Children[leafName];
		if (leaf == null)
		{
			throw new InvalidOperationException($"斑点查找缺少输出端口叶子 {port.Name}.{leafName}（检查声明包）");
		}
		if (image == null)
		{
			PublishOutputValue(leaf, Array.Empty<object>());
			PublishOutputValue(port.Children[widthLeaf], Array.Empty<object>());
			PublishOutputValue(port.Children[heightLeaf], Array.Empty<object>());
			PublishOutputValue(port.Children[formatLeaf], Array.Empty<object>());
			return;
		}
		PublishOutputValue(leaf, new object[] { image });
		PublishOutputValue(port.Children[widthLeaf], new object[] { image.Width });
		PublishOutputValue(port.Children[heightLeaf], new object[] { image.Height });
		PublishOutputValue(port.Children[formatLeaf], new object[] { (int)image.DetailedPixelFormat });
	}

	/// <summary>
	/// 检测区域回填：矩形类发布到 ROI（组合数组），环形发布到 ROIAnnulus。
	/// 多边形 ROI 无独立输出端口，按其轴对齐包围盒写入 ROI（登记输出约定）。
	/// </summary>
	private void PublishRoiOutputs(List<BlobRoi> rois, int width, int height)
	{
		List<BlobRoi> boxes = new List<BlobRoi>();
		List<BlobRoi> annuli = new List<BlobRoi>();
		if (rois.Count == 0)
		{
			boxes.Add(new BlobRoi
			{
				CenterX = width / 2d,
				CenterY = height / 2d,
				Width = width,
				Height = height
			});
		}
		foreach (BlobRoi roi in rois)
		{
			if (roi.IsAnnulus)
			{
				annuli.Add(roi);
			}
			else if (roi.IsPolygon)
			{
				double minX = roi.PolygonXs.Min();
				double maxX = roi.PolygonXs.Max();
				double minY = roi.PolygonYs.Min();
				double maxY = roi.PolygonYs.Max();
				boxes.Add(new BlobRoi
				{
					CenterX = (minX + maxX) / 2d,
					CenterY = (minY + maxY) / 2d,
					Width = maxX - minX,
					Height = maxY - minY
				});
			}
			else
			{
				boxes.Add(roi);
			}
		}

		SevIO roiPort = RequireOutput("ROI");
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"], boxes.Select(b => (object)(float)b.CenterX).ToArray());
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"], boxes.Select(b => (object)(float)b.CenterY).ToArray());
		PublishOutputValue(roiPort.Children["DetectWidth"], boxes.Select(b => (object)(float)b.Width).ToArray());
		PublishOutputValue(roiPort.Children["DetectHeight"], boxes.Select(b => (object)(float)b.Height).ToArray());
		PublishOutputValue(roiPort.Children["DetectAngle"], boxes.Select(b => (object)(float)b.AngleDegrees).ToArray());

		SevIO annulusPort = RequireOutput("ROIAnnulus");
		PublishOutputValue(annulusPort.Children["DetectAnnulusCenterPoint"].Children["DetectAnnulusCenterX"], annuli.Select(a => (object)(float)a.AnnulusCenterX).ToArray());
		PublishOutputValue(annulusPort.Children["DetectAnnulusCenterPoint"].Children["DetectAnnulusCenterY"], annuli.Select(a => (object)(float)a.AnnulusCenterY).ToArray());
		PublishOutputValue(annulusPort.Children["DetectAnnulusInnerRadius"], annuli.Select(a => (object)(float)a.InnerRadius).ToArray());
		PublishOutputValue(annulusPort.Children["DetectAnnulusOuterRadius"], annuli.Select(a => (object)(float)a.OuterRadius).ToArray());
		PublishOutputValue(annulusPort.Children["DetectAnnulusStartAngle"], annuli.Select(a => (object)(float)a.StartAngle).ToArray());
		PublishOutputValue(annulusPort.Children["DetectAnnulusAngleExtend"], annuli.Select(a => (object)(float)a.AngleExtend).ToArray());
	}

	/// <summary>
	/// 轮廓点集：点格式与原厂 pointset 一致（16 字节：x、y、score、blob 序号），
	/// 结构同轮廓匹配 MatchOutline（tools/SunEyeVision.Tool.ContourMatch/ContourMatchModule.cs:514-536）。
	/// BlobContourType：0 不输出；1 无序（区域像素点）；2 有序（gen_contour_region_xld 边界）。
	/// </summary>
	private void PublishContours(List<BlobItem> blobs)
	{
		SevIO port = RequireOutput("ContourPoints");
		List<(double X, double Y, int Index)> points = new List<(double X, double Y, int Index)>();
		if (blobs.Count > 0)
		{
			// 调用方在 ReadOptions 已保证 0..2；此处按 1 与 2 分别取点。
			int contourType = _contourType;
			if (contourType == 1 || contourType == 2)
			{
				for (int i = 0; i < blobs.Count; i++)
				{
					BlobItem item = blobs[i];
					if (contourType == 1)
					{
						foreach ((double x, double y) in item.RegionPoints)
						{
							points.Add((x, y, i));
						}
					}
					else
					{
						foreach ((double x, double y) in item.Contour)
						{
							points.Add((x, y, i));
						}
					}
				}
			}
		}
		PublishOutputValue(port.Children["ContourNum"], new object[] { points.Count });
		if (points.Count == 0)
		{
			PublishOutputValue(port.Children["ContourInfo"], Array.Empty<object>());
			return;
		}
		const int PointSize = 16;
		byte[] bytes = new byte[points.Count * PointSize];
		for (int i = 0; i < points.Count; i++)
		{
			Buffer.BlockCopy(BitConverter.GetBytes((float)points[i].X), 0, bytes, i * PointSize, 4);
			Buffer.BlockCopy(BitConverter.GetBytes((float)points[i].Y), 0, bytes, i * PointSize + 4, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(0f), 0, bytes, i * PointSize + 8, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(points[i].Index), 0, bytes, i * PointSize + 12, 4);
		}
		if (_contourBuffer != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(_contourBuffer);
			_contourBuffer = IntPtr.Zero;
		}
		_contourBuffer = Marshal.AllocHGlobal(bytes.Length);
		Marshal.Copy(bytes, 0, _contourBuffer, bytes.Length);
		ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data();
		chunk.SetSharedMemoryReference(null, _contourBuffer, bytes.Length);
		chunk.IsMemory = false;
		PublishOutputValue(port.Children["ContourInfo"], new object[] { chunk });
	}

	private int _contourType;

	private List<(float[] Xs, float[] Ys)> ReadBlindAreas(int width, int height)
	{
		List<(float[] Xs, float[] Ys)> areas = new List<(float[] Xs, float[] Ys)>();
		if (TryGetBinaryParam("ExternRoiType", out byte[] data) && data != null && data.Length > 0)
		{
			foreach (RoiPolygon polygon in SevRoiCodec.ParseBlindAreas(data))
			{
				int count = (int)polygon.nVertexNum;
				if (count < 3)
				{
					continue;
				}
				float[] xs = new float[count];
				float[] ys = new float[count];
				for (int i = 0; i < count; i++)
				{
					xs[i] = polygon.stVertexPoints[i].fX * width;
					ys[i] = polygon.stVertexPoints[i].fY * height;
				}
				areas.Add((xs, ys));
			}
		}
		areas.AddRange(ReadInheritedBlindAreas());
		return areas;
	}

	private List<(float[] Xs, float[] Ys)> ReadInheritedBlindAreas()
	{
		List<(float[] Xs, float[] Ys)> areas = new List<(float[] Xs, float[] Ys)>();
		SevIO port = Inputs["InputBlindPolygonString"];
		if (port?.RelateIO == null)
		{
			return areas;
		}
		int count = port.GetCurValueCount();
		if (count == 0)
		{
			if (port.GetValue(ExecuteCount, 0) is string single && !string.IsNullOrWhiteSpace(single))
			{
				areas.Add(ParseInheritedBlindArea(single));
			}
			return areas;
		}
		if (count > 64)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串数量 {count} 超过原厂上限 64");
		}
		for (int i = 0; i < count; i++)
		{
			if (port.GetValue(ExecuteCount, i) is string text && !string.IsNullOrWhiteSpace(text))
			{
				areas.Add(ParseInheritedBlindArea(text));
			}
		}
		return areas;
	}

	private static (float[] Xs, float[] Ys) ParseInheritedBlindArea(string text)
	{
		string[] tokens = text.Split(',');
		if (tokens.Length % 2 != 0)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串坐标不成对（{tokens.Length} 个数值）：{text}");
		}
		int points = tokens.Length / 2;
		if (points < 3)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串多边形点数不足 3（{points}）：{text}");
		}
		if (points > 32)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串多边形点数超过原厂上限 32（{points}）：{text}");
		}
		float[] xs = new float[points];
		float[] ys = new float[points];
		for (int i = 0; i < points; i++)
		{
			xs[i] = ParseInheritedCoordinate(tokens[i * 2], text);
			ys[i] = ParseInheritedCoordinate(tokens[i * 2 + 1], text);
		}
		return (xs, ys);
	}

	private static float ParseInheritedCoordinate(string token, string source)
	{
		if (!float.TryParse(token.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			throw new InvalidOperationException($"上游屏蔽区字符串含无法解析的坐标 \"{token}\"：{source}");
		}
		return value;
	}

	private void PublishBlindAreas(List<(float[] Xs, float[] Ys)> areas)
	{
		SevIO polygonPort = RequireOutput("BlindPolygon");
		SevIO stringPort = RequireOutput("BlindPolygonString");
		object[] pointNums = new object[areas.Count];
		object[] xsByPolygon = new object[areas.Count];
		object[] ysByPolygon = new object[areas.Count];
		object[] strings = new object[areas.Count];
		for (int i = 0; i < areas.Count; i++)
		{
			(float[] xs, float[] ys) = areas[i];
			pointNums[i] = xs.Length;
			xsByPolygon[i] = xs;
			ysByPolygon[i] = ys;
			strings[i] = FormatPolygonString(xs, ys);
		}
		PublishOutputValue(polygonPort.Children["BlindPolygonPointNum"], pointNums);
		PublishOutputValue(polygonPort.Children["BlindPolygonPoints"].Children["BlindPolygonPointsX"], xsByPolygon);
		PublishOutputValue(polygonPort.Children["BlindPolygonPoints"].Children["BlindPolygonPointsY"], ysByPolygon);
		PublishOutputValue(stringPort, strings);
	}

	private static string FormatPolygonString(float[] xs, float[] ys)
	{
		string[] pairs = new string[xs.Length];
		for (int i = 0; i < xs.Length; i++)
		{
			pairs[i] = xs[i].ToString("0.###", CultureInfo.InvariantCulture) + "," + ys[i].ToString("0.###", CultureInfo.InvariantCulture);
		}
		return string.Join(",", pairs);
	}

	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("斑点查找缺少输出端口 Output Position Correction Info（位置修正夹具）");
		}
		string[] sources =
		{
			"FixtureInitPointX", "FixtureInitPointY", "FixtureInitAngle", "FixtureInitScaleX", "FixtureInitScaleY",
			"FixtureRunPointX", "FixtureRunPointY", "FixtureRunAngle", "FixtureRunScaleX", "FixtureRunScaleY"
		};
		string[] targets =
		{
			"OutputFixtureInitPointX", "OutputFixtureInitPointY", "OutputFixtureInitAngle",
			"OutputFixtureInitScaleX", "OutputFixtureInitScaleY",
			"OutputFixtureRunPointX", "OutputFixtureRunPointY", "OutputFixtureRunAngle",
			"OutputFixtureRunScaleX", "OutputFixtureRunScaleY"
		};
		double[] values = new double[sources.Length];
		for (int i = 0; i < sources.Length; i++)
		{
			if (!IsConnected(sources[i]))
			{
				return;
			}
			object raw = Inputs[sources[i]].GetValue(ExecuteCount, 0);
			if (raw == null)
			{
				return;
			}
			values[i] = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
		}
		values[2] = BlobFindAlgorithm.NormalizeAngle(values[2]);
		values[7] = BlobFindAlgorithm.NormalizeAngle(values[7]);
		for (int i = 0; i < values.Length; i++)
		{
			if ((i == 3 || i == 4 || i == 8 || i == 9) && values[i] == 0.0)
			{
				values[i] = 1.0;
			}
		}
		for (int i = 0; i < targets.Length; i++)
		{
			PublishOutputValue(port.Children[targets[i]], new object[] { (float)values[i] });
		}
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"斑点查找缺少输出端口 {portName}（检查 IMVSBlobFindModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"斑点查找缺少参数 {key}（检查 IMVSBlobFindModuAlgorithm.xml 声明）");
		}
		return ParseIntText(key, text);
	}

	private int ParseIntDefault(string key, int fallback)
	{
		return TryGetParam(key, out string text) && !string.IsNullOrWhiteSpace(text)
			? ParseIntText(key, text)
			: fallback;
	}

	private static int ParseIntText(string key, string text)
	{
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"斑点查找参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"斑点查找缺少参数 {key}（检查 IMVSBlobFindModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"斑点查找缺少参数 {key}（检查 IMVSBlobFindModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}

	private bool ParseBoolDefault(string key, bool fallback)
	{
		return TryGetParam(key, out string text) && !string.IsNullOrWhiteSpace(text)
			? bool.Parse(text.Trim())
			: fallback;
	}

	private double ParseDoubleDefault(string key, double fallback)
	{
		return TryGetParam(key, out string text) && !string.IsNullOrWhiteSpace(text)
			? double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture)
			: fallback;
	}
}
