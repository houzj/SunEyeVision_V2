using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.IntensityMeasure;

/// <summary>
/// 亮度测量模块（原厂 Measurement/IMVSIntensityMeasureModu）。
/// 职责：读输入端口 → 灰度统计与判据 → 发布输出端口；参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class IntensityMeasureModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public IntensityMeasureModule(object param)
		: base(param, "IMVSIntensityMeasureModu")
	{
	}

	/// <summary>
	/// 创建后钩子：原厂 roiType 含 "Full"（IMVSIntensityMeasureModuAlgorithmTab.xml:26 FullScreenEnable=True），
	/// 新节点写全屏默认 ROI（roiType 含 "Full" → RoiManager.SetDefaultRoi 写全屏头 [1][0]，
	/// framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/RoiManager.cs:99-113）；重开方案保持用户已保存的值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		IntensityMeasureParam toolParam = new IntensityMeasureParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
	}

	/// <summary>执行：输入图像 + 检测区域 + 可选掩膜 → 灰度统计 → 五组判据 → 发布结果。</summary>
	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		ImageData mask = ReadOptionalMask(image);
		IntensityRoi roi = ReadRoi(image);
		IntensityOptions options = ReadOptions();

		long started = Stopwatch.GetTimestamp();
		IntensityOutcome outcome = IntensityMeasureAlgorithm.Run(image, roi, mask, options);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
		PublishFixture();
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（framework/SunEyeVision.Core/Sev.Core/SevIO.cs:1322-1324）。
	/// </summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"亮度测量缺少输入端口 InputImage（检查 IMVSIntensityMeasureModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"亮度测量缺少输入端口 InputImage/InImage（检查 IMVSIntensityMeasureModu.xml 声明）");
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
					$"亮度测量未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"亮度测量未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	/// <summary>
	/// 读可选输入掩膜（IMVSIntensityMeasureModu.xml:88-95 的 InputMask/InMask）。
	/// 端口未连接时不参与统计；已连接但本次无图像时报错，不静默按无掩膜跑。
	/// </summary>
	private ImageData ReadOptionalMask(ImageData source)
	{
		SevIO port = Inputs["InputMask"];
		if (port == null || port.RelateIO == null)
		{
			return null;
		}
		SevIO leaf = port.Children["InMask"];
		object raw = leaf?.GetValue(ExecuteCount, 0);
		if (raw is ImageData direct && direct.ImageBuffer != null && direct.Width > 0 && direct.Height > 0)
		{
			return direct;
		}
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			byte[] buffer = chunk.GetData();
			int width = ReadLeafInt("InputMask", "InMaskWidth");
			int height = ReadLeafInt("InputMask", "InMaskHeight");
			int pixelFormat = ReadLeafInt("InputMask", "InMaskPixelFormat");
			if (buffer != null && buffer.Length > 0 && width > 0 && height > 0)
			{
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
		}
		throw new InvalidOperationException(
			$"亮度测量掩膜输入（InputMask.InMask）已连接但本次执行无图像：值={(raw == null ? "null" : raw.GetType().Name)}，" +
			$"图像 {source.Width}x{source.Height}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 生效检测区域：扇环继承端口优先，其次矩形继承端口，再参数页 <c>RoiType</c> 绘制值。
	/// 参数页形状集合见 IMVSIntensityMeasureModuAlgorithmTab.xml:29（Box/SectorRing/Polygon/Sector）；
	/// SectorRing 与 Sector 都序列化为 ROI_TYPE_ANNULUS 条目（ROISelecter 写回口径，同 HistToolModule.ReadRoi）。
	/// ROI 二进制为归一化坐标（RoiBox/RoiAnnulus 结构，framework/.../RoiBox.cs:14-24），按图像宽高还原。
	/// </summary>
	private IntensityRoi ReadRoi(ImageData image)
	{
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			return new IntensityRoi
			{
				Type = IntensityRoi.TypeAnnulus,
				CenterX = ReadInputDouble("roiAnnulusCenterX", 0),
				CenterY = ReadInputDouble("roiAnnulusCenterY", 0),
				InnerRadius = ReadInputDouble("roiAnnulusInnerRadius", 0),
				OuterRadius = ReadInputDouble("roiAnnulusOuterRadius", 0),
				StartAngle = ReadInputDouble("roiAnnulusStartAngle", 0),
				AngleExtend = ReadInputDouble("roiAnnulusAngleExtend", 360)
			};
		}

		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			return new IntensityRoi
			{
				Type = IntensityRoi.TypeBox,
				CenterX = ReadInputDouble("roicenterx", 0),
				CenterY = ReadInputDouble("roicentery", 0),
				Width = ReadInputDouble("roiwidth", 0),
				Height = ReadInputDouble("roiheight", 0),
				Angle = ReadInputDouble("roiangle", 0)
			};
		}

		if (TryGetBinaryParam("RoiType", out byte[] data) && data != null && data.Length > 0)
		{
			foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
			{
				switch (entry[0])
				{
					case IntensityRoi.TypeFull:
						return IntensityRoi.FullFrame();
					case IntensityRoi.TypeBox:
					{
						RoiBox box = SevRoiCodec.ToStructure<RoiBox>(entry);
						return new IntensityRoi
						{
							Type = IntensityRoi.TypeBox,
							CenterX = box.fCenterX * image.Width,
							CenterY = box.fCenterY * image.Height,
							Width = box.fWidth * image.Width,
							Height = box.fHeight * image.Height,
							Angle = box.fAngle
						};
					}
					case IntensityRoi.TypeAnnulus:
					{
						RoiAnnulus annulus = SevRoiCodec.ToStructure<RoiAnnulus>(entry);
						double startAngle = annulus.fStartAngle;
						double endAngle = annulus.fEndAngle;
						return new IntensityRoi
						{
							Type = IntensityRoi.TypeAnnulus,
							CenterX = annulus.stCenterPoint.fX * image.Width,
							CenterY = annulus.stCenterPoint.fY * image.Height,
							InnerRadius = annulus.fInnerRadius * image.Width,
							OuterRadius = annulus.fOuterRadius * image.Width,
							StartAngle = startAngle,
							AngleExtend = Math.Abs(endAngle - startAngle) < 1e-4 ? 360.0 : endAngle - startAngle
						};
					}
					case IntensityRoi.TypePolygon:
						return ReadPolygonEntry(entry, image);
					default:
						throw new NotSupportedException(
							$"亮度测量检测区域类型 {entry[0]} 不受执行侧支持（全图/矩形/扇环/多边形）");
				}
			}
			throw new NotSupportedException("亮度测量检测区域参数 RoiType 不含任何 ROI 条目");
		}

		return IntensityRoi.FullFrame();
	}

	/// <summary>多边形条目：2 字节头 + uint32 顶点数 + n × (float x, float y)，顶点为归一化坐标。</summary>
	private static IntensityRoi ReadPolygonEntry(byte[] entry, ImageData image)
	{
		uint vertexCount = BitConverter.ToUInt32(entry, 2);
		if (vertexCount < 3 || entry.Length < 6 + vertexCount * 8)
		{
			throw new InvalidOperationException($"亮度测量多边形 ROI 顶点数非法：{vertexCount}");
		}
		float[] xs = new float[vertexCount];
		float[] ys = new float[vertexCount];
		for (uint i = 0; i < vertexCount; i++)
		{
			xs[i] = BitConverter.ToSingle(entry, 6 + (int)i * 8) * image.Width;
			ys[i] = BitConverter.ToSingle(entry, 10 + (int)i * 8) * image.Height;
		}
		return new IntensityRoi
		{
			Type = IntensityRoi.TypePolygon,
			PolygonX = xs,
			PolygonY = ys
		};
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	private double ReadInputDouble(string portName, double fallback)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private IntensityOptions ReadOptions()
	{
		return new IntensityOptions
		{
			MaxValueLimitEnable = ParseBool("MaxValueLimitEnable"),
			MaxValueLimitLow = ParseInt("MaxValueLimitLow"),
			MaxValueLimitHigh = ParseInt("MaxValueLimitHigh"),
			MinValueLimitEnable = ParseBool("MinValueLimitEnable"),
			MinValueLimitLow = ParseInt("MinValueLimitLow"),
			MinValueLimitHigh = ParseInt("MinValueLimitHigh"),
			MeanLimitEnable = ParseBool("MeanLimitEnable"),
			MeanLimitLow = ParseDouble("MeanLimitLow"),
			MeanLimitHigh = ParseDouble("MeanLimitHigh"),
			StdLimitEnable = ParseBool("StdLimitEnable"),
			StdLimitLow = ParseDouble("StdLimitLow"),
			StdLimitHigh = ParseDouble("StdLimitHigh"),
			ContrastLimitEnable = ParseBool("ContrastLimitEnable"),
			ContrastLimitLow = ParseDouble("ContrastLimitLow"),
			ContrastLimitHigh = ParseDouble("ContrastLimitHigh")
		};
	}

	/// <summary>
	/// 回填输出（端口名照 IMVSIntensityMeasureModu.xml:100-142；结果字段照 IMVSIntensityMeasureModuCs.xml:167-204）。
	/// ROI 与 ROIAnnulus 两组按实际区域类型分别发布，未选中的一组发布空数组，避免残留上一轮的值。
	/// </summary>
	private void PublishResult(IntensityOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1=通过、0=NG；ModuStatus 端口由引擎按 ReportedResultOk 统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		PublishOutputValue(RequireOutput("LumMin"), new object[] { outcome.LumMin });
		PublishOutputValue(RequireOutput("LumMax"), new object[] { outcome.LumMax });
		PublishOutputValue(RequireOutput("LumMean"), new object[] { outcome.LumMean });
		PublishOutputValue(RequireOutput("LumStd"), new object[] { outcome.LumStd });
		PublishOutputValue(RequireOutput("HistContrast"), new object[] { outcome.HistContrast });

		object[] histogram = new object[IntensityMeasureAlgorithm.HistogramSize];
		for (int i = 0; i < IntensityMeasureAlgorithm.HistogramSize; i++)
		{
			histogram[i] = outcome.LumHistogram[i];
		}
		PublishOutputValue(RequireOutput("LumHistogram"), histogram);

		PublishRect(outcome);
		PublishAnnulus(outcome);

		SevIO maskPort = RequireOutput("OutputMask");
		PublishOutputValue(maskPort.Children["OutMask"], new object[] { new ImageData
		{
			ImageBuffer = outcome.Mask,
			Size = outcome.Mask.Length,
			Width = outcome.MaskWidth,
			Height = outcome.MaskHeight,
			PixelFormat = ImageData.GetPixelFormatByProtocol(IntensityMeasureAlgorithm.Mono8PixelFormat),
			DetailedPixelFormat = IntensityMeasureAlgorithm.Mono8PixelFormat
		} });
		PublishOutputValue(maskPort.Children["OutMaskWidth"], new object[] { outcome.MaskWidth });
		PublishOutputValue(maskPort.Children["OutMaskHeight"], new object[] { outcome.MaskHeight });
		PublishOutputValue(maskPort.Children["OutMaskPixelFormat"], new object[] { (int)IntensityMeasureAlgorithm.Mono8PixelFormat });
	}

	/// <summary>矩形 ROI 回写（输出端口 ROI/Detect*，IMVSIntensityMeasureModu.xml:108-120）。</summary>
	private void PublishRect(IntensityOutcome outcome)
	{
		SevIO port = RequireOutput("ROI");
		SevIO center = port.Children["DetectRectCenterPoint"];
		bool isRect = outcome.Roi.Type == IntensityRoi.TypeBox || outcome.Roi.Type == IntensityRoi.TypeFull;
		if (isRect)
		{
			double centerX = outcome.Roi.Type == IntensityRoi.TypeFull ? outcome.MaskWidth / 2d : outcome.Roi.CenterX;
			double centerY = outcome.Roi.Type == IntensityRoi.TypeFull ? outcome.MaskHeight / 2d : outcome.Roi.CenterY;
			double width = outcome.Roi.Type == IntensityRoi.TypeFull ? outcome.MaskWidth : outcome.Roi.Width;
			double height = outcome.Roi.Type == IntensityRoi.TypeFull ? outcome.MaskHeight : outcome.Roi.Height;
			double angle = outcome.Roi.Type == IntensityRoi.TypeFull ? 0d : outcome.Roi.Angle;
			PublishOutputValue(center.Children["DetectCenterX"], new object[] { (float)centerX });
			PublishOutputValue(center.Children["DetectCenterY"], new object[] { (float)centerY });
			PublishOutputValue(port.Children["DetectWidth"], new object[] { (float)width });
			PublishOutputValue(port.Children["DetectHeight"], new object[] { (float)height });
			PublishOutputValue(port.Children["DetectAngle"], new object[] { (float)angle });
			return;
		}
		PublishOutputValue(center.Children["DetectCenterX"], new object[] { 0f });
		PublishOutputValue(center.Children["DetectCenterY"], new object[] { 0f });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { 0f });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { 0f });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { 0f });
	}

	/// <summary>扇环 ROI 回写（输出端口 ROIAnnulus/DetectAnnulus*，IMVSIntensityMeasureModu.xml:121-134）。</summary>
	private void PublishAnnulus(IntensityOutcome outcome)
	{
		SevIO port = RequireOutput("ROIAnnulus");
		SevIO center = port.Children["DetectAnnulusCenterPoint"];
		if (outcome.Roi.Type == IntensityRoi.TypeAnnulus)
		{
			PublishOutputValue(center.Children["DetectAnnulusCenterX"], new object[] { (float)outcome.Roi.CenterX });
			PublishOutputValue(center.Children["DetectAnnulusCenterY"], new object[] { (float)outcome.Roi.CenterY });
			PublishOutputValue(port.Children["DetectAnnulusInnerRadius"], new object[] { (float)outcome.Roi.InnerRadius });
			PublishOutputValue(port.Children["DetectAnnulusOuterRadius"], new object[] { (float)outcome.Roi.OuterRadius });
			PublishOutputValue(port.Children["DetectAnnulusStartAngle"], new object[] { (float)outcome.Roi.StartAngle });
			PublishOutputValue(port.Children["DetectAnnulusAngleExtend"], new object[] { (float)outcome.Roi.AngleExtend });
			return;
		}
		PublishOutputValue(center.Children["DetectAnnulusCenterX"], new object[] { 0f });
		PublishOutputValue(center.Children["DetectAnnulusCenterY"], new object[] { 0f });
		PublishOutputValue(port.Children["DetectAnnulusInnerRadius"], new object[] { 0f });
		PublishOutputValue(port.Children["DetectAnnulusOuterRadius"], new object[] { 0f });
		PublishOutputValue(port.Children["DetectAnnulusStartAngle"], new object[] { 0f });
		PublishOutputValue(port.Children["DetectAnnulusAngleExtend"], new object[] { 0f });
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*，不做坐标换算
	/// （CVmAlgModuleBase::ProcessOutput 仅在状态为 1 时写 10 个 OutputFixture* 叶子，同族工具同口径）。
	/// 逐项取值：任一未连接或无值即不发布；角度归一到 (-180,180]；缩放 0 按 1。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("亮度测量缺少输出端口 Output Position Correction Info（位置修正夹具）");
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
		values[2] = FixtureNormalizeAngle(values[2]);
		values[7] = FixtureNormalizeAngle(values[7]);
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

	/// <summary>角度归一到 (-180,180]（原厂 IMVSImageFixtureModu 口径，同族工具一致）。</summary>
	private static double FixtureNormalizeAngle(double angle)
	{
		double value = angle;
		while (value > 180.0)
		{
			value -= 360.0;
		}
		while (value < -180.0)
		{
			value += 360.0;
		}
		return value;
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"亮度测量缺少输出端口 {portName}（检查 IMVSIntensityMeasureModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"亮度测量缺少参数 {key}（检查 IMVSIntensityMeasureModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"亮度测量参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"亮度测量缺少参数 {key}（检查 IMVSIntensityMeasureModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"亮度测量缺少参数 {key}（检查 IMVSIntensityMeasureModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}
}
