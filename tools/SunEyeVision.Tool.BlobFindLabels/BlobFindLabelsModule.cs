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

namespace SunEyeVision.Tool.BlobFindLabels;

/// <summary>
/// 标签斑点查找模块（原厂 Location/IMVSBlobFindLabelsModu）。
/// 职责：输入灰度图 + 类别信息（ClassName/GrayValue）+ 检测区/掩膜/屏蔽区 → 逐 Blob 类别标签 → 发布输出端口；
/// 参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class BlobFindLabelsModule : SevModule
{
	private IntPtr _contourBuffer = IntPtr.Zero;

	public BlobFindLabelsModule(object param)
		: base(param, "IMVSBlobFindLabelsModu")
	{
	}

	/// <summary>
	/// 创建后写默认值：ROI 全屏头与空屏蔽区。
	/// 原厂 BlobFindLabelsParam 构造建立 <c>new BlobFindLabelsRoiManager(this, "RoiType", "Full Box SectorRing Polygon")</c>
	/// （ToolPackages/Location-BlobFindLabels/IMVSBlobFindLabelsModuCs.decompiled.cs:1693）。
	/// 仅当参数不存在时写，重开方案不覆盖用户设置。
	/// </summary>
	protected override void OnModuleCreated()
	{
		BlobFindLabelsParam toolParam = new BlobFindLabelsParam(ID);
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
				$"Blob标签分析当前仅支持 MONO8 图像，输入像素格式={image.PixelFormat}（协议值 {image.DetailedPixelFormat}）。");
		}
		ImageData mask = ReadInputMask();
		List<BlobLabelsRoi> rois = ReadRois(image.Width, image.Height);
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		List<BlobLabelsClass> classes = ReadClasses();
		BlobLabelsOptions options = ReadOptions();

		long started = Stopwatch.GetTimestamp();
		BlobLabelsOutcome outcome = BlobLabelsAlgorithm.Run(image, mask, rois, blindAreas, classes, options);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, rois, image, runTime);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"Blob标签分析缺少输入端口 InputImage（检查 IMVSBlobFindLabelsModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"Blob标签分析缺少输入端口 InputImage/InImage（检查 IMVSBlobFindLabelsModu.xml 声明）");
		object raw = leaf.GetValue(ExecuteCount, 0);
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
					$"Blob标签分析未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"Blob标签分析未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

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
					$"Blob标签分析输入掩膜仅支持 MONO8，实际像素格式={direct.PixelFormat}（协议值 {direct.DetailedPixelFormat}）。");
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
					$"Blob标签分析掩膜输入（InputMask.InMask）已连接但数据不全：缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
					$"Blob标签分析输入掩膜仅支持 MONO8，实际像素格式={mask.PixelFormat}（协议值 {pixelFormat}）。");
			}
			return mask;
		}
		throw new InvalidOperationException(
			$"Blob标签分析掩膜输入（InputMask.InMask）已连接但本次执行无图像：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	/// <summary>
	/// 类别信息：ClassInfo.ClassName（string 数组）与 ClassInfo.GrayValue（int 数组）一一映射，
	/// 数量必须一致（帮助 GUID-30825B06...:96-101）。
	/// 每类动态参数 Min_/Max_/Inverse_&lt;name&gt;（decompiled.cs:1664-1679）。
	/// </summary>
	private List<BlobLabelsClass> ReadClasses()
	{
		SevIO port = Inputs["ClassInfo"];
		if (port?.RelateIO == null)
		{
			throw new InvalidOperationException(
				"Blob标签分析未连接类别信息（Input 端口 ClassInfo）：请订阅前序模块输出的类别名称（string 数组）与灰度值（int 数组）。");
		}
		SevIO nameLeaf = port.Children["ClassName"];
		SevIO grayLeaf = port.Children["GrayValue"];
		if (nameLeaf == null || grayLeaf == null)
		{
			throw new InvalidOperationException("Blob标签分析缺少 Input 端口叶子 ClassInfo.ClassName / ClassInfo.GrayValue（检查声明包）。");
		}
		List<string> names = ReadStringValues(nameLeaf);
		List<int> grays = ReadIntValues(grayLeaf);
		if (names.Count != grays.Count)
		{
			throw new InvalidOperationException(
				$"Blob标签分析类别名称数量 {names.Count} 与灰度值数量 {grays.Count} 不一致：两者需一一映射。");
		}
		if (names.Count == 0)
		{
			throw new InvalidOperationException("Blob标签分析未取到类别信息（ClassInfo.ClassName 为空）。");
		}
		List<BlobLabelsClass> classes = new List<BlobLabelsClass>(names.Count);
		for (int i = 0; i < names.Count; i++)
		{
			string name = names[i] ?? string.Empty;
			int gray = grays[i];
			if (gray < 0 || gray > 255)
			{
				throw new InvalidOperationException($"Blob标签分析类别「{name}」灰度值 {gray} 超出 0..255（原厂：The GrayValue is out range）。");
			}
			bool hasMin = TryGetParam("Min_" + name, out string minText) && !string.IsNullOrWhiteSpace(minText);
			bool hasMax = TryGetParam("Max_" + name, out string maxText) && !string.IsNullOrWhiteSpace(maxText);
			classes.Add(new BlobLabelsClass
			{
				Name = name,
				GrayValue = gray,
				HasAreaRange = hasMin || hasMax,
				MinArea = hasMin ? double.Parse(minText.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture) : 0d,
				MaxArea = hasMax ? double.Parse(maxText.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture) : double.MaxValue,
				Inverse = ParseBoolDefault("Inverse_" + name, false)
			});
		}
		return classes;
	}

	private List<string> ReadStringValues(SevIO leaf)
	{
		List<string> values = new List<string>();
		int count = leaf.GetCurValueCount();
		if (count <= 0)
		{
			if (leaf.GetValue(ExecuteCount, 0) is string single)
			{
				values.Add(single);
			}
			return values;
		}
		for (int i = 0; i < count; i++)
		{
			object value = leaf.GetValue(ExecuteCount, i);
			values.Add(value == null ? null : Convert.ToString(value, CultureInfo.InvariantCulture));
		}
		return values;
	}

	private List<int> ReadIntValues(SevIO leaf)
	{
		List<int> values = new List<int>();
		int count = leaf.GetCurValueCount();
		if (count <= 0)
		{
			object single = leaf.GetValue(ExecuteCount, 0);
			if (single != null)
			{
				values.Add(Convert.ToInt32(single, CultureInfo.InvariantCulture));
			}
			return values;
		}
		for (int i = 0; i < count; i++)
		{
			values.Add(Convert.ToInt32(leaf.GetValue(ExecuteCount, i), CultureInfo.InvariantCulture));
		}
		return values;
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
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

	private List<BlobLabelsRoi> ReadRois(int width, int height)
	{
		List<BlobLabelsRoi> rois = new List<BlobLabelsRoi>();
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			rois.Add(new BlobLabelsRoi
			{
				IsAnnulus = true,
				AnnulusCenterX = ReadInputDouble("roiAnnulusCenterX", 0),
				AnnulusCenterY = ReadInputDouble("roiAnnulusCenterY", 0),
				InnerRadius = ReadInputDouble("roiAnnulusInnerRadius", 0),
				OuterRadius = ReadInputDouble("roiAnnulusOuterRadius", 0),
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
				rois.Add(new BlobLabelsRoi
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
					rois.Clear();
					return rois;

				case (byte)RoiType.ROI_TYPE_BOX:
				{
					PlatformRoiBox box = SevRoiCodec.ToStructure<PlatformRoiBox>(entry);
					rois.Add(new BlobLabelsRoi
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
					rois.Add(new BlobLabelsRoi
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
						throw new InvalidOperationException($"Blob标签分析多边形 ROI 顶点数 {vertexCount} 超出 3..{SevRoiCodec.MaxPolygonVertexCount}。");
					}
					float[] xs = new float[vertexCount];
					float[] ys = new float[vertexCount];
					for (int i = 0; i < vertexCount; i++)
					{
						int offset = 6 + i * 8;
						xs[i] = BitConverter.ToSingle(entry, offset) * width;
						ys[i] = BitConverter.ToSingle(entry, offset + 4) * height;
					}
					rois.Add(new BlobLabelsRoi { IsPolygon = true, PolygonXs = xs, PolygonYs = ys });
					break;
				}

				default:
					throw new NotSupportedException(
						$"Blob标签分析不支持 ROI 类型 {entry[0]}：支持 整幅图/矩形/扇环/多边形。");
			}
		}
		return rois;
	}

	private BlobLabelsOptions ReadOptions()
	{
		BlobLabelsOptions options = new BlobLabelsOptions
		{
			FindNum = ParseInt("FindNum"),
			SelectByArea = ParseBool("SelectByArea"),
			MinArea = ParseInt("MinArea"),
			MaxArea = ParseInt("MaxArea"),
			LabelWiseAreaSelectEnable = ParseBoolDefault("LabelWiseAreaSelectEnable", false),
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
			OverlapRatio = ParseIntDefault("OverlapRatio", 0),
			MaxOutPixelNumEnable = ParseBool("MaxOutPixelNumEnable"),
			MaxOutPixelNum = ParseInt("MaxOutPixelNum"),
			BolbOutLineEnable = ParseBool("BolbOutLineEnable"),
			BolbImageEnable = ParseBool("BolbImageEnable"),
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
			RectangularityLimitHigh = ParseDouble("RectangularityLimitHigh")
		};
		_contourEnabled = options.BolbOutLineEnable;
		return options;
	}

	private bool _contourEnabled;

	/// <summary>回填输出（端口名照 IMVSBlobFindLabelsModu.xml Output 分类逐字对应）。</summary>
	private void PublishResult(BlobLabelsOutcome outcome, List<BlobLabelsRoi> rois, ImageData image, double runTime)
	{
		List<BlobLabelsItem> blobs = outcome.Blobs;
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

		PublishOutputValue(RequireOutput("BlobAngle"), blobs.Select(b => (object)(float)b.BoxAngle).ToArray());
		PublishOutputValue(RequireOutput("Perimeter"), blobs.Select(b => (object)(float)b.Perimeter).ToArray());
		PublishOutputValue(RequireOutput("LongAxis"), blobs.Select(b => (object)(float)b.LongAxis).ToArray());
		PublishOutputValue(RequireOutput("ShortAxis"), blobs.Select(b => (object)(float)b.ShortAxis).ToArray());
		PublishOutputValue(RequireOutput("Circularity"), blobs.Select(b => (object)(float)b.Circularity).ToArray());
		PublishOutputValue(RequireOutput("Rectangularity"), blobs.Select(b => (object)(float)b.Rectangularity).ToArray());
		PublishOutputValue(RequireOutput("Score"), blobs.Select(_ => (object)0f).ToArray());
		PublishOutputValue(RequireOutput("ClassLabel"), blobs.Select(b => (object)(b.ClassLabel ?? string.Empty)).ToArray());
		PublishOutputValue(RequireOutput("LabelValue"), blobs.Select(b => (object)b.LabelValue).ToArray());

		PublishImage(RequireOutput("BlobBinImage"), "BinaryImage", "BinaryImageWidth", "BinaryImageHeight", "BinaryImagePixelFormat", outcome.BinaryImage);
		PublishImage(RequireOutput("BlobBlockImage"), "BlobImage", "BlobImageWidth", "BlobImageHeight", "BlobImagePixelFormat", outcome.BlobImage);
		PublishRoiOutputs(rois, image.Width, image.Height);
		PublishContours(blobs);
		PublishImage(RequireOutput("OutputMask"), "OutMask", "OutMaskWidth", "OutMaskHeight", "OutMaskPixelFormat", outcome.OutputMask);
	}

	private void PublishImage(SevIO port, string leafName, string widthLeaf, string heightLeaf, string formatLeaf, ImageData image)
	{
		SevIO leaf = port.Children[leafName];
		if (leaf == null)
		{
			throw new InvalidOperationException($"Blob标签分析缺少输出端口叶子 {port.Name}.{leafName}（检查声明包）");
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

	private void PublishRoiOutputs(List<BlobLabelsRoi> rois, int width, int height)
	{
		List<BlobLabelsRoi> boxes = new List<BlobLabelsRoi>();
		List<BlobLabelsRoi> annuli = new List<BlobLabelsRoi>();
		if (rois.Count == 0)
		{
			boxes.Add(new BlobLabelsRoi
			{
				CenterX = width / 2d,
				CenterY = height / 2d,
				Width = width,
				Height = height
			});
		}
		foreach (BlobLabelsRoi roi in rois)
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
				boxes.Add(new BlobLabelsRoi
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
	/// 轮廓点集：<c>BolbOutLineEnable</c> 控制输出；点格式与原厂 pointset 一致（16 字节：x、y、score、blob 序号）。
	/// 与斑点查找不同，标签版只有有序轮廓（无 BlobContourType）。
	/// </summary>
	private void PublishContours(List<BlobLabelsItem> blobs)
	{
		SevIO port = RequireOutput("ContourPoints");
		List<(double X, double Y, int Index)> points = new List<(double X, double Y, int Index)>();
		if (_contourEnabled)
		{
			for (int i = 0; i < blobs.Count; i++)
			{
				foreach ((double x, double y) in blobs[i].Contour)
				{
					points.Add((x, y, i));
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
			throw new InvalidOperationException("Blob标签分析缺少输出端口 Output Position Correction Info（位置修正夹具）");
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
		values[2] = BlobLabelsAlgorithm.NormalizeAngle(values[2]);
		values[7] = BlobLabelsAlgorithm.NormalizeAngle(values[7]);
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
			$"Blob标签分析缺少输出端口 {portName}（检查 IMVSBlobFindLabelsModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"Blob标签分析缺少参数 {key}（检查 IMVSBlobFindLabelsModuAlgorithm.xml 声明）");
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
			throw new InvalidOperationException($"Blob标签分析参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"Blob标签分析缺少参数 {key}（检查 IMVSBlobFindLabelsModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"Blob标签分析缺少参数 {key}（检查 IMVSBlobFindLabelsModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}

	private bool ParseBoolDefault(string key, bool fallback)
	{
		return TryGetParam(key, out string text) && !string.IsNullOrWhiteSpace(text)
			? bool.Parse(text.Trim())
			: fallback;
	}
}
