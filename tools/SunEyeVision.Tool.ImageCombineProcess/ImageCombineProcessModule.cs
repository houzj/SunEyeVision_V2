using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageCombineProcess;

/// <summary>
/// 图像组合模块（原厂 ImageProcessing/IMVSImageCombineProcessModu）。
///
/// 组合配置在单个二进制参数 <c>ImageProcessInfo</c>（IMAGEPROCESS_COMBINATION_INFO，
/// 反编译 Control 三结构取证）：按段顺序、按 bEnabled 依次处理，类型索引
/// 1=二值化 / 2=形态学 / 3=滤波 / 4=增强 / 5=阴影校正（AlgorithmTab ImageProcessCategory）。
/// 每段参数按 <c>nAlgorithmIndex</c> 键值读出（映射表取证自声明包五类参数全表），
/// 缺项用 AlgorithmTab CurValue 默认值；字符串参数 <c>ProcedureImageIndex</c>
/// （反编译 ImageProcessPanel.xaml.cs：ListBox.SelectedIndex 的 0 基字符串）选择
/// 第几段的输出作为中间图像 PImage。
/// </summary>
public class ImageCombineProcessModule : SevModule
{
	private const string ImageProcessInfoKey = "ImageProcessInfo";
	private const uint Mono8PixelFormat = 17301505u;

	private ImageCombineProcessParam _param;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 反射创建）。
	public ImageCombineProcessModule(object param)
		: base(param, "ImageCombineProcess")
	{
	}

	protected override void OnModuleCreated()
	{
		ImageCombineProcessParam param = EnsureParam();
		if (!HasBinaryParam(param.RoiManager.RoiName))
		{
			param.RoiManager.SetDefaultRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			param.EnsureEmptyExternRoi();
		}
	}

	private ImageCombineProcessParam EnsureParam()
	{
		if (_param == null)
		{
			_param = new ImageCombineProcessParam(ID);
		}
		return _param;
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		ImageData image = Inputs["InputImage"]?.Children["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("图像组合未取到输入图像（InputImage.InImage）");
		}
		if (image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"图像组合当前只迁移了 Mono8 输入（输入像素格式 {image.DetailedPixelFormat}）");
		}

		EnsureUnsupportedInputsAbsent();

		List<ImageProcessSingleInfo> segments = ReadSegments();
		if (segments.Count == 0)
		{
			throw new InvalidOperationException("图像组合未配置任何处理段（ImageProcessInfo 为空），请在参数页添加处理段");
		}

		CombineRoi roi = ReadRoi(image);
		List<List<(double X, double Y)>> blindPolygons = ReadBlindPolygonsPixels(image.Width, image.Height);
		ImageData inputMask = Inputs["InputMask"]?.Children["InMask"]?.GetValue(ExecuteCount, 0) as ImageData;

		HObject detectRegion = ImageCombineProcessAlgorithm.BuildDetectRegion(
			image.Width, image.Height, roi, blindPolygons, inputMask);
		byte[] mask = detectRegion == null
			? null
			: ImageCombineProcessAlgorithm.MaskFromRegion(detectRegion, image.Width, image.Height);

		List<ImageData> segmentOutputs = new List<ImageData>(segments.Count);
		ImageData current = image;
		int enabledCount = 0;
		try
		{
			for (int i = 0; i < segments.Count; i++)
			{
				ImageProcessSingleInfo segment = segments[i];
				if (!segment.bEnabled)
				{
					// 关闭的段不做处理：图像原样通过（反编译 Panel 允许选中任意段作中间图像）。
					segmentOutputs.Add(current);
					continue;
				}
				enabledCount++;
				current = segment.nTypeIndex switch
				{
					1 => ImageCombineProcessAlgorithm.RunBinary(current, detectRegion, ParseBinarySeg(segment, i)),
					2 => ImageCombineProcessAlgorithm.RunMorph(current, mask, ParseMorphSeg(segment, i)),
					3 => ImageCombineProcessAlgorithm.RunFilter(current, detectRegion, ParseFilterSeg(segment, i)),
					4 => ImageCombineProcessAlgorithm.RunEnhance(current, mask, ParseEnhanceSeg(segment, i)),
					5 => ImageCombineProcessAlgorithm.RunShade(current, mask, ParseShadeSeg(segment, i)),
					_ => throw new NotSupportedException($"图像组合第 {i + 1} 段类型 {segment.nTypeIndex} 不是支持的类型（1-5）")
				};
				segmentOutputs.Add(current);
			}

			PublishImage("OutputImage", "OutImage", current);

			int procedureIndex = ParseProcedureImageIndex(segments.Count);
			if (procedureIndex >= 0)
			{
				PublishImage("PImage", "ProcImage", segmentOutputs[procedureIndex]);
			}

			PublishDetectRoi(roi, image);

			ImageData outputMask = ImageCombineProcessAlgorithm.BuildOutputMask(detectRegion, image.Width, image.Height);
			PublishImage("OutputMask", "OutMask", outputMask);
		}
		finally
		{
			detectRegion?.Dispose();
		}

		watch.Stop();
		PublishOutputValue(Outputs["ModuStatus"], new object[] { 0 });
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
		SunEyeVision.Log.LogHelper.Info($"图像组合执行完成：段数={segments.Count}，启用段={enabledCount}，耗时={watch.Elapsed.TotalMilliseconds:F1}ms");
	}

	/// <summary>原厂支持但本轮未迁移的输入：连接即报错，避免产出看似正常的结果。</summary>
	private void EnsureUnsupportedInputsAbsent()
	{
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			throw new NotSupportedException("图像组合扇环 ROI 尚未迁移（InputROIAnnulus）");
		}
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("图像组合位置修正（夹具）尚未迁移（Position Correction Info 输入）");
		}
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	// ================= 段参数解析 =================

	/// <summary>取段内指定算法索引的参数值字符串；缺项返回 null（用声明默认值）。</summary>
	private static string SegValue(ImageProcessSingleInfo segment, int algorithmIndex)
	{
		int count = Math.Min(segment.nParamCount, segment.stParamInfo?.Length ?? 0);
		for (int i = 0; i < count; i++)
		{
			if (segment.stParamInfo[i].nAlgorithmIndex == algorithmIndex)
			{
				return segment.stParamInfo[i].chszValue;
			}
		}
		return null;
	}

	private static int SegInt(ImageProcessSingleInfo segment, int algorithmIndex, string paramName, int missing)
	{
		string text = SegValue(segment, algorithmIndex);
		if (string.IsNullOrWhiteSpace(text))
		{
			return missing;
		}
		return ParseInt(text, paramName);
	}

	private static double SegDouble(ImageProcessSingleInfo segment, int algorithmIndex, string paramName, double missing)
	{
		string text = SegValue(segment, algorithmIndex);
		if (string.IsNullOrWhiteSpace(text))
		{
			return missing;
		}
		return double.Parse(text.Trim(), CultureInfo.InvariantCulture);
	}

	/// <summary>参数值支持十进制与 0x 前缀十六进制（AlgorithmTab 以 0x 形式声明默认值）。</summary>
	private static int ParseInt(string text, string paramName)
	{
		string trimmed = text.Trim();
		bool hex = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase) || trimmed.StartsWith("-0x", StringComparison.OrdinalIgnoreCase);
		bool negative = trimmed.StartsWith("-");
		string digits = negative ? trimmed[1..] : trimmed;
		if (hex)
		{
			digits = digits[2..];
		}
		if (!int.TryParse(digits, hex ? NumberStyles.HexNumber : NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException($"图像组合段参数 {paramName} 值 \"{text}\" 无法解析（支持整数或 0x 十六进制）");
		}
		return negative ? -value : value;
	}

	/// <summary>段内出现映射表之外的算法索引时报错，不静默忽略（该值将丢失）。</summary>
	private static void ValidateKnownIndices(ImageProcessSingleInfo segment, int segmentIndex, HashSet<int> knownIndices)
	{
		int count = Math.Min(segment.nParamCount, segment.stParamInfo?.Length ?? 0);
		for (int i = 0; i < count; i++)
		{
			int index = segment.stParamInfo[i].nAlgorithmIndex;
			if (!knownIndices.Contains(index))
			{
				throw new NotSupportedException(
					$"图像组合第 {segmentIndex + 1} 段含未识别的参数索引 0x{index:X}（值 \"{segment.stParamInfo[i].chszValue}\"），命中即报错不静默丢弃");
			}
		}
	}

	private static BinarySegOptions ParseBinarySeg(ImageProcessSingleInfo segment, int segmentIndex)
	{
		ValidateKnownIndices(segment, segmentIndex, new HashSet<int> { 0x070501, 0x070502, 0x070503, 0x070504, 0x070505, 0x070506, 0x070507, 0x07050C, 0x07050D });
		return new BinarySegOptions
		{
			BinaryType = SegInt(segment, 0x070501, "BinaryType", 1),
			CompareType = SegInt(segment, 0x07050C, "CompareType", 0),
			LowThreshold = SegDouble(segment, 0x070502, "LowThreshold", 0),
			HighThreshold = SegDouble(segment, 0x070503, "HighThreshold", 255),
			ThresholdOffset = SegDouble(segment, 0x07050D, "ThresholdOffset", 0),
			KernelWidth = SegInt(segment, 0x070504, "KernelWidth", 3),
			KernelHeight = SegInt(segment, 0x070505, "KernelHeight", 3),
			GaussKernelSize = SegInt(segment, 0x070506, "GaussKernelSize", 3),
			GaussSigma = SegDouble(segment, 0x070507, "GaussSigma", 1)
		};
	}

	private static MorphSegOptions ParseMorphSeg(ImageProcessSingleInfo segment, int segmentIndex)
	{
		ValidateKnownIndices(segment, segmentIndex, new HashSet<int> { 0x070101, 0x070102, 0x070103, 0x070104, 0x070105 });
		return new MorphSegOptions
		{
			MorphType = SegInt(segment, 0x070101, "MorphType", 1),
			MorphShape = SegInt(segment, 0x070102, "MorphShape", 0),
			Iterations = SegInt(segment, 0x070103, "MorphIterNum", 1),
			KernelWidth = SegInt(segment, 0x070104, "KernelWidth", 3),
			KernelHeight = SegInt(segment, 0x070105, "KernelHeight", 3)
		};
	}

	private static FilterSegOptions ParseFilterSeg(ImageProcessSingleInfo segment, int segmentIndex)
	{
		ValidateKnownIndices(segment, segmentIndex, new HashSet<int> { 0x070401, 0x070402, 0x070403, 0x070404, 0x070406, 0x070407 });
		return new FilterSegOptions
		{
			FilterType = SegInt(segment, 0x070401, "FilterType", 1),
			KernelWidth = SegInt(segment, 0x070402, "KernelWidth", 3),
			KernelHeight = SegInt(segment, 0x070403, "KernelHeight", 3),
			GaussKernelSize = SegInt(segment, 0x070404, "GaussKernelSize", 3),
			// 声明包 IntegerBettown 内嵌条目：Edge Low Threshold=0x070407、Edge High Threshold=0x070406
			EdgeLow = SegInt(segment, 0x070407, "EdgeLowThreshold", 0),
			EdgeHigh = SegInt(segment, 0x070406, "EdgeHighThreshold", 0)
		};
	}

	private static EnhanceSegOptions ParseEnhanceSeg(ImageProcessSingleInfo segment, int segmentIndex)
	{
		ValidateKnownIndices(segment, segmentIndex, new HashSet<int> { 0x070001, 0x070002, 0x070003, 0x070004, 0x070005, 0x070011, 0x070012 });
		return new EnhanceSegOptions
		{
			EnhanceType = SegInt(segment, 0x070001, "EnhanceType", 4),
			SharpenStrength = SegInt(segment, 0x070003, "SharpenStrength", 0),
			SharpenKernelSize = SegInt(segment, 0x070005, "SharpenKernelSize", 3),
			ContrastFactor = SegInt(segment, 0x070002, "ContrastFactor", 100),
			Gamma = SegDouble(segment, 0x070004, "GammaVal", 1),
			BrightGain = SegInt(segment, 0x070011, "BrightGain", 0),
			BrightOffset = SegInt(segment, 0x070012, "BrightOffset", 0)
		};
	}

	private static ShadeSegOptions ParseShadeSeg(ImageProcessSingleInfo segment, int segmentIndex)
	{
		ValidateKnownIndices(segment, segmentIndex, new HashSet<int> { 0x07000C, 0x07000D, 0x07000E, 0x07000F, 0x070010 });
		return new ShadeSegOptions
		{
			Ratio = SegInt(segment, 0x07000D, "Ratio", 1),
			Gain = SegInt(segment, 0x07000E, "Gain", 0),
			Offset = SegInt(segment, 0x07000F, "Offset", 128),
			Noise = SegInt(segment, 0x070010, "Noise", 0),
			Direction = SegInt(segment, 0x07000C, "Direction", 3)
		};
	}

	/// <summary>
	/// 中间图像选择：<c>ProcedureImageIndex</c> 为段列表的 0 基下标（反编译
	/// ImageProcessPanel.xaml.cs：<c>((IUserStringData)Param)["ProcedureImageIndex"] = ListBox.SelectedIndex.ToString()</c>）。
	/// 参数缺省（从未选择）时不发布 PImage；写了但解析失败/越界属于配置不一致，直接报错。
	/// </summary>
	private int ParseProcedureImageIndex(int segmentCount)
	{
		string text = Params["ProcedureImageIndex"];
		if (string.IsNullOrWhiteSpace(text))
		{
			return -1;
		}
		if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int index))
		{
			throw new InvalidOperationException($"图像组合中间图像选择 ProcedureImageIndex 值 \"{text}\" 不是有效整数");
		}
		if (index < 0 || index >= segmentCount)
		{
			throw new InvalidOperationException($"图像组合中间图像选择 {index} 超出段范围（0~{segmentCount - 1}）");
		}
		return index;
	}

	// ================= 组合段读取 =================

	private List<ImageProcessSingleInfo> ReadSegments()
	{
		List<ImageProcessSingleInfo> segments = new List<ImageProcessSingleInfo>();
		if (!TryGetBinaryParam(ImageProcessInfoKey, out byte[] data) || data == null || data.Length < 4)
		{
			return segments;
		}
		GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			ImageProcessCombinationInfo combo = Marshal.PtrToStructure<ImageProcessCombinationInfo>(handle.AddrOfPinnedObject());
			if (combo.stProcessInfo == null)
			{
				return segments;
			}
			for (int i = 0; i < combo.nProcessCount && i < combo.stProcessInfo.Length; i++)
			{
				segments.Add(combo.stProcessInfo[i]);
			}
			return segments;
		}
		finally
		{
			handle.Free();
		}
	}

	// ================= 检测区域 =================

	/// <summary>ROI 优先级：输入端口（继承）→ 参数页绘制 → 整幅图（与已验证工具同口径）。</summary>
	private CombineRoi ReadRoi(ImageData image)
	{
		SevIO inputRoi = Inputs["InputROI"];
		if (inputRoi?.RelateIO != null)
		{
			double width = ReadInputDouble("InputROI", "roiwidth", 0);
			double height = ReadInputDouble("InputROI", "roiheight", 0);
			if (width > 0 && height > 0)
			{
				return new CombineRoi
				{
					CenterX = ReadInputDouble("InputROI", "roicenterx", image.Width / 2.0),
					CenterY = ReadInputDouble("InputROI", "roicentery", image.Height / 2.0),
					Width = width,
					Height = height,
					AngleDeg = ReadInputDouble("InputROI", "roiangle", 0)
				};
			}
		}

		if (TryReadDrawBox((uint)image.Width, (uint)image.Height, out RectBox box))
		{
			return new CombineRoi
			{
				CenterX = box.CenterPoint.X,
				CenterY = box.CenterPoint.Y,
				Width = box.BoxWidth,
				Height = box.BoxHeight,
				AngleDeg = box.Angle
			};
		}
		byte? roiKind = ReadRoiKind();
		if (roiKind == (byte)RoiType.ROI_TYPE_ANNULUS || roiKind == (byte)RoiType.ROI_TYPE_POLYGON)
		{
			throw new NotSupportedException($"图像组合 ROI 类型 {roiKind} 尚未迁移（参数页绘制；声明允许 Box/SectorRing/Polygon，当前仅迁移矩形）");
		}
		return new CombineRoi();
	}

	private byte? ReadRoiKind()
	{
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length == 0)
		{
			return null;
		}
		return data[0];
	}

	/// <summary>
	/// 读取参数页绘制的矩形 ROI。原厂 ROI 二进制布局即 RoiBox 结构本身（归一化），
	/// 按图像尺寸还原成像素；未绘制或不是矩形时返回 false。
	/// </summary>
	private bool TryReadDrawBox(uint imageWidth, uint imageHeight, out RectBox box)
	{
		box = null;
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null
			|| data.Length < Marshal.SizeOf(typeof(RoiBox))
			|| data[0] != (byte)RoiType.ROI_TYPE_BOX)
		{
			return false;
		}
		RoiBox raw = SevRoiCodec.ToStructure<RoiBox>(data);
		if (raw.fWidth <= 0 || raw.fHeight <= 0)
		{
			return false;
		}
		box = new RectBox
		{
			CenterPoint = new PointF { X = raw.fCenterX * imageWidth, Y = raw.fCenterY * imageHeight },
			BoxWidth = raw.fWidth * imageWidth,
			BoxHeight = raw.fHeight * imageHeight,
			Angle = raw.fAngle
		};
		return true;
	}

	/// <summary>
	/// 读屏蔽区多边形并还原成像素坐标（ExternRoiType，SevRoiCodec.ParseBlindAreas，归一化顶点）：
	/// 手册「模块运行时不检测 ROI 区域中的屏蔽区域」。
	/// </summary>
	private List<List<(double X, double Y)>> ReadBlindPolygonsPixels(int imageWidth, int imageHeight)
	{
		List<List<(double X, double Y)>> polygons = new List<List<(double X, double Y)>>();
		if (!TryGetBinaryParam("ExternRoiType", out byte[] data) || data == null || data.Length < 6)
		{
			// 未绘制屏蔽区时参数是空头 [0][0]（ImageCombineProcessParam.EnsureEmptyExternRoi）。
			return polygons;
		}
		foreach (RoiPolygon polygon in SevRoiCodec.ParseBlindAreas(data))
		{
			int count = Math.Min((int)polygon.nVertexNum, polygon.stVertexPoints?.Length ?? 0);
			if (count < 3)
			{
				continue;
			}
			List<(double X, double Y)> points = new List<(double X, double Y)>(count);
			for (int i = 0; i < count; i++)
			{
				points.Add((polygon.stVertexPoints[i].fX * imageWidth, polygon.stVertexPoints[i].fY * imageHeight));
			}
			polygons.Add(points);
		}
		return polygons;
	}

	private double ReadInputDouble(string group, string leaf, double missing)
	{
		object value = Inputs[group]?.Children[leaf]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return missing;
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	// ================= 结果发布 =================

	private void PublishImage(string portName, string childName, ImageData image)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"图像组合缺少输出端口 {portName}");
		}
		PublishOutputValue(port.Children[childName], new object[] { image });
		PublishOutputValue(port.Children[childName + "Width"], new object[] { image.Width });
		PublishOutputValue(port.Children[childName + "Height"], new object[] { image.Height });
		PublishOutputValue(port.Children[childName + "PixelFormat"], new object[] { Mono8PixelFormat });
	}

	private void PublishDetectRoi(CombineRoi roi, ImageData image)
	{
		// 全屏时按整幅图发布（与二值化同口径）。
		double centerX = roi.IsFullImage ? image.Width / 2.0 : roi.CenterX;
		double centerY = roi.IsFullImage ? image.Height / 2.0 : roi.CenterY;
		double width = roi.IsFullImage ? image.Width : roi.Width;
		double height = roi.IsFullImage ? image.Height : roi.Height;
		double angle = roi.IsFullImage ? 0 : roi.AngleDeg;

		SevIO roiPort = Outputs["ROI"];
		SevIO detectCenter = roiPort.Children["DetectRectCenterPoint"];
		PublishOutputValue(detectCenter.Children["DetectCenterX"], new object[] { centerX });
		PublishOutputValue(detectCenter.Children["DetectCenterY"], new object[] { centerY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { width });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { height });
		// 原厂「检测区域角度」：相对水平方向的旋转角，顺时针为正（VM 手册·图像组合·检测区域角度）。
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { angle });
	}
}
