using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.HistTool;

/// <summary>
/// 直方图模块（原厂 Measurement/IMVSHistToolModu）。
///
/// 端口与参数声明沿用原厂包（IMVSHistToolModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：Mono8 图像 + 检测区域（全图/矩形/扇环/多边形）+ 可选掩膜 → 256 级灰度直方图与累计直方图
/// → 数量/最小值/最大值/中值/峰值/均值/标准差/对比度 + 8 组判据 ModuStatus + 区域掩膜。
/// 参数键与原生模块一致（CountLimit* / MaxValueLimit* / MinValueLimit* / MedianValueLimit* /
/// ModeValueLimit* / MeanLimit* / StdLimit* / ContrastLimit*）。
/// 位置修正（Fixture*）未迁移：FixtureInitPointX/FixtureRunPointX 任一连接即抛 NotSupportedException。
/// ModuStatus 由本模块按判据写入（原厂 CIMVSHistToolModu::LimitJudge），不交给执行引擎覆盖。
/// </summary>
public class HistToolModule : SevModule
{
	private const byte RoiTypeFull = 1;

	private const byte RoiTypeBox = 2;

	private const byte RoiTypeAnnulus = 3;

	private const byte RoiTypePolygon = 4;

	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public HistToolModule(object param)
		: base(param, "IMVSHistToolModu")
	{
	}

	/// <summary>
	/// 创建后钩子：参数页「形状」读 <c>RoiType</c> 二进制，参数不存在时控件读取失败并显示黄框。
	/// 本模块 FullScreenEnable=True（IMVSHistToolModuAlgorithmTab.xml），默认写全屏头 [1][0]；
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		HistToolParam toolParam = new HistToolParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.EnsureDefaultRoi();
		}
	}

	public override void ExecuteModule()
	{
		EnsureFixtureAbsent();

		ImageData source = ReadInputImage();
		HistToolRoi roi = ReadRoi(source);
		ImageData mask = ReadInputMask(source);

		HistToolOptions options = new HistToolOptions
		{
			CountLimitEnable = ParseBool("CountLimitEnable"),
			CountLimitLow = ParseInt("CountLimitLow"),
			CountLimitHigh = ParseInt("CountLimitHigh"),
			MaxValueLimitEnable = ParseBool("MaxValueLimitEnable"),
			MaxValueLimitLow = ParseInt("MaxValueLimitLow"),
			MaxValueLimitHigh = ParseInt("MaxValueLimitHigh"),
			MinValueLimitEnable = ParseBool("MinValueLimitEnable"),
			MinValueLimitLow = ParseInt("MinValueLimitLow"),
			MinValueLimitHigh = ParseInt("MinValueLimitHigh"),
			MedianValueLimitEnable = ParseBool("MedianValueLimitEnable"),
			MedianValueLimitLow = ParseInt("MedianValueLimitLow"),
			MedianValueLimitHigh = ParseInt("MedianValueLimitHigh"),
			ModeValueLimitEnable = ParseBool("ModeValueLimitEnable"),
			ModeValueLimitLow = ParseInt("ModeValueLimitLow"),
			ModeValueLimitHigh = ParseInt("ModeValueLimitHigh"),
			MeanLimitEnable = ParseBool("MeanLimitEnable"),
			MeanLimitLow = ParseFloat("MeanLimitLow"),
			MeanLimitHigh = ParseFloat("MeanLimitHigh"),
			StdLimitEnable = ParseBool("StdLimitEnable"),
			StdLimitLow = ParseFloat("StdLimitLow"),
			StdLimitHigh = ParseFloat("StdLimitHigh"),
			ContrastLimitEnable = ParseBool("ContrastLimitEnable"),
			ContrastLimitLow = ParseFloat("ContrastLimitLow"),
			ContrastLimitHigh = ParseFloat("ContrastLimitHigh")
		};

		long started = Stopwatch.GetTimestamp();
		HistToolOutcome outcome = HistToolAlgorithm.Run(source, roi, mask, options);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
	
		PublishFixture();
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*。
	/// 证据：IMVSCircleFindModu.dll <c>FUN_18000bba0 @0x18000bba0</c>（CVmAlgModuleBase::ProcessOutput）
	/// 仅当 moduleState+0xc == 1 时写 10 个 OutputFixture* 叶子，不做坐标换算；
	/// 取值与归一化见 IMVSImageFixtureModu.dll <c>FUN_180008100 @0x180008100</c>：
	/// 逐项取值（任一缺失即无效）、角度归一到 (-180,180]、缩放 0 按 1。
	/// 工具层不做坐标变换（原厂亦不做），下游按该信息自行修正。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("缺少输出端口 Output Position Correction Info（位置修正夹具）");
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
			if (Inputs[sources[i]]?.RelateIO == null)
			{
				return;
			}
			object raw = Inputs[sources[i]].GetValue(ExecuteCount, 0);
			if (raw == null)
			{
				return;
			}
			values[i] = Convert.ToDouble(raw, System.Globalization.CultureInfo.InvariantCulture);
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

	/// <summary>角度归一到 (-180,180]（原厂 IMVSImageFixtureModu.dll FUN_180008100 口径）。</summary>
	private static double FixtureNormalizeAngle(double angle)
	{
		while (angle > 180.0)
		{
			angle -= 360.0;
		}
		while (angle < -180.0)
		{
			angle += 360.0;
		}
		return angle;
	}



	private void EnsureFixtureAbsent()
	{
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("直方图位置修正（Fixture* 输入）尚未迁移");
		}
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（同 ColorExtractModule.ReadInputImage 的还原口径）。
	/// </summary>
	private ImageData ReadInputImage()
	{
		SevIO leaf = Inputs["InImage"];
		object raw = leaf?.GetValue(ExecuteCount, 0);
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
					$"直方图未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"直方图未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	/// <summary>
	/// 读可选掩膜（端口组合 InputMask，叶子 InMask/InMaskWidth/InMaskHeight/InMaskPixelFormat）。
	/// 未连接返回 null；已连接但本轮无值直接报错，不静默当作无掩膜。
	/// </summary>
	private ImageData ReadInputMask(ImageData source)
	{
		SevIO leaf = Inputs["InputMask"]?.Children["InMask"];
		if (leaf == null || leaf.RelateIO == null)
		{
			return null;
		}
		object raw = leaf.GetValue(ExecuteCount, 0);
		if (raw is ImageData direct && direct.ImageBuffer != null)
		{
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
					$"直方图掩膜输入（InputMask.InMask）已连接但数据不全：缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
					$"尺寸={width}x{height}");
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
			$"直方图掩膜输入（InputMask.InMask）已连接但本次执行无图像：值={(raw == null ? "null" : raw.GetType().Name)}，图像 {source.Width}x{source.Height}");
	}

	/// <summary>
	/// 生效检测区域：扇环继承端口优先，其次矩形继承端口，再参数页 <c>RoiType</c> 绘制值。
	/// 参数页形状集合为 Full/Box/SectorRing/Polygon/Sector（HistToolParam 的 RoiManager）；
	/// SectorRing 与 Sector 都序列化为 ROI_TYPE_ANNULUS 条目，角度由 fStartAngle/fEndAngle 区分。
	/// </summary>
	private HistToolRoi ReadRoi(ImageData image)
	{
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			return new HistToolRoi
			{
				Type = RoiTypeAnnulus,
				CenterX = ReadInputDouble("roiAnnulusCenterX"),
				CenterY = ReadInputDouble("roiAnnulusCenterY"),
				InnerRadius = ReadInputDouble("roiAnnulusInnerRadius"),
				OuterRadius = ReadInputDouble("roiAnnulusOuterRadius"),
				StartAngle = ReadInputDouble("roiAnnulusStartAngle"),
				AngleExtend = ReadInputDouble("roiAnnulusAngleExtend")
			};
		}

		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			return new HistToolRoi
			{
				Type = RoiTypeBox,
				CenterX = ReadInputDouble("roicenterx"),
				CenterY = ReadInputDouble("roicentery"),
				Width = ReadInputDouble("roiwidth"),
				Height = ReadInputDouble("roiheight"),
				Angle = ReadInputDouble("roiangle")
			};
		}

		if (TryGetBinaryParam("RoiType", out byte[] data) && data != null && data.Length > 0)
		{
			foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
			{
				switch (entry[0])
				{
					case RoiTypeFull:
						return HistToolRoi.FullFrame();
					case RoiTypeBox:
						return ReadBoxEntry(entry, image);
					case RoiTypeAnnulus:
						return ReadAnnulusEntry(entry, image);
					case RoiTypePolygon:
						return ReadPolygonEntry(entry, image);
					default:
						throw new NotSupportedException(
							$"直方图检测区域类型 {entry[0]} 不受执行侧支持（全图/矩形/扇环/多边形）");
				}
			}
			throw new NotSupportedException("直方图检测区域参数 RoiType 不含任何 ROI 条目");
		}

		return HistToolRoi.FullFrame();
	}

	private static HistToolRoi ReadBoxEntry(byte[] entry, ImageData image)
	{
		RoiBox box = SevRoiCodec.ToStructure<RoiBox>(entry);
		return new HistToolRoi
		{
			Type = RoiTypeBox,
			CenterX = box.fCenterX * image.Width,
			CenterY = box.fCenterY * image.Height,
			Width = box.fWidth * image.Width,
			Height = box.fHeight * image.Height,
			Angle = box.fAngle
		};
	}

	private static HistToolRoi ReadAnnulusEntry(byte[] entry, ImageData image)
	{
		RoiAnnulus annulus = SevRoiCodec.ToStructure<RoiAnnulus>(entry);
		double startAngle = annulus.fStartAngle;
		double endAngle = annulus.fEndAngle;
		return new HistToolRoi
		{
			Type = RoiTypeAnnulus,
			CenterX = annulus.stCenterPoint.fX * image.Width,
			CenterY = annulus.stCenterPoint.fY * image.Height,
			InnerRadius = annulus.fInnerRadius * image.Width,
			OuterRadius = annulus.fOuterRadius * image.Width,
			StartAngle = startAngle,
			AngleExtend = Math.Abs(endAngle - startAngle) < 1e-4 ? 360.0 : endAngle - startAngle
		};
	}

	/// <summary>
	/// 多边形条目按点数裁剪（SevRoiCodec.ParseEntries 已按 6 + 8n 切出条目字节），
	/// 顶点为归一化坐标，按图像宽高换算像素。
	/// </summary>
	private static HistToolRoi ReadPolygonEntry(byte[] entry, ImageData image)
	{
		uint vertexCount = BitConverter.ToUInt32(entry, 2);
		if (vertexCount < 3 || entry.Length < 6 + vertexCount * 8)
		{
			throw new InvalidOperationException($"直方图多边形 ROI 顶点数非法：{vertexCount}");
		}
		float[] xs = new float[vertexCount];
		float[] ys = new float[vertexCount];
		for (uint i = 0; i < vertexCount; i++)
		{
			xs[i] = BitConverter.ToSingle(entry, 6 + (int)i * 8) * image.Width;
			ys[i] = BitConverter.ToSingle(entry, 10 + (int)i * 8) * image.Height;
		}
		return new HistToolRoi
		{
			Type = RoiTypePolygon,
			PolygonX = xs,
			PolygonY = ys
		};
	}

	/// <summary>
	/// 回填输出（原厂 0x18001f290 的写入顺序：状态 → 数量/极值/中值/峰值/均值/标准差/对比度 → 两级直方图；
	/// 掩膜按 FUN_18001cb80 的 OutMask/OutMaskWidth/OutMaskHeight/OutMaskPixelFormat 回填）。
	/// </summary>
	private void PublishResult(HistToolOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1=通过、0=NG；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		PublishOutputValue(RequireOutput("Count"), new object[] { outcome.Count });
		PublishOutputValue(RequireOutput("LumMin"), new object[] { outcome.LumMin });
		PublishOutputValue(RequireOutput("LumMax"), new object[] { outcome.LumMax });
		PublishOutputValue(RequireOutput("LumMedian"), new object[] { outcome.LumMedian });
		PublishOutputValue(RequireOutput("LumMode"), new object[] { outcome.LumMode });
		PublishOutputValue(RequireOutput("LumMean"), new object[] { outcome.LumMean });
		PublishOutputValue(RequireOutput("LumStd"), new object[] { outcome.LumStd });
		PublishOutputValue(RequireOutput("HistContrast"), new object[] { outcome.HistContrast });

		object[] histogram = new object[HistToolAlgorithm.HistogramSize];
		object[] cumulative = new object[HistToolAlgorithm.HistogramSize];
		for (int i = 0; i < HistToolAlgorithm.HistogramSize; i++)
		{
			histogram[i] = outcome.LumHistogram[i];
			cumulative[i] = outcome.CumHistogram[i];
		}
		PublishOutputValue(RequireOutput("LumHistogram"), histogram);
		PublishOutputValue(RequireOutput("CumHistogram"), cumulative);

		PublishRoi(outcome);
		PublishMask(outcome);
	}

	private void PublishRoi(HistToolOutcome outcome)
	{
		HistToolRoi roi = outcome.Roi;
		bool full = roi.Type == HistToolRoi.TypeFull;
		bool annulus = roi.Type == HistToolRoi.TypeAnnulus;
		(double centerX, double centerY, double width, double height) = roi.GetBounds();

		SevIO roiPort = RequireOutput("ROI");
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"],
			new object[] { (float)(full ? outcome.MaskWidth / 2.0 : centerX) });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"],
			new object[] { (float)(full ? outcome.MaskHeight / 2.0 : centerY) });
		PublishOutputValue(roiPort.Children["DetectWidth"],
			new object[] { (float)(full ? outcome.MaskWidth : roi.Type == HistToolRoi.TypeAnnulus ? roi.OuterRadius * 2.0 : width) });
		PublishOutputValue(roiPort.Children["DetectHeight"],
			new object[] { (float)(full ? outcome.MaskHeight : roi.Type == HistToolRoi.TypeAnnulus ? roi.OuterRadius * 2.0 : height) });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { (float)(roi.Type == HistToolRoi.TypeBox ? roi.Angle : 0.0) });

		SevIO annulusPort = RequireOutput("ROIAnnulus");
		PublishOutputValue(annulusPort.Children["DetectAnnulusCenterPoint"].Children["DetectAnnulusCenterX"],
			new object[] { (float)(annulus ? roi.CenterX : 0.0) });
		PublishOutputValue(annulusPort.Children["DetectAnnulusCenterPoint"].Children["DetectAnnulusCenterY"],
			new object[] { (float)(annulus ? roi.CenterY : 0.0) });
		PublishOutputValue(annulusPort.Children["DetectAnnulusInnerRadius"], new object[] { (float)(annulus ? roi.InnerRadius : 0.0) });
		PublishOutputValue(annulusPort.Children["DetectAnnulusOuterRadius"], new object[] { (float)(annulus ? roi.OuterRadius : 0.0) });
		PublishOutputValue(annulusPort.Children["DetectAnnulusStartAngle"], new object[] { (float)(annulus ? roi.StartAngle : 0.0) });
		PublishOutputValue(annulusPort.Children["DetectAnnulusAngleExtend"], new object[] { (float)(annulus ? roi.AngleExtend : 0.0) });
	}

	private void PublishMask(HistToolOutcome outcome)
	{
		SevIO maskPort = RequireOutput("OutputMask");
		ImageData mask = new ImageData
		{
			ImageBuffer = outcome.Mask,
			Size = outcome.Mask.Length,
			Width = outcome.MaskWidth,
			Height = outcome.MaskHeight,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
		PublishOutputValue(maskPort.Children["OutMask"], new object[] { mask });
		PublishOutputValue(maskPort.Children["OutMaskWidth"], new object[] { outcome.MaskWidth });
		PublishOutputValue(maskPort.Children["OutMaskHeight"], new object[] { outcome.MaskHeight });
		PublishOutputValue(maskPort.Children["OutMaskPixelFormat"], new object[] { Mono8PixelFormat });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"直方图缺少输出端口 {portName}（检查 IMVSHistToolModu.xml 声明）");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	private double ReadInputDouble(string portName)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"直方图 ROI 输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"直方图缺少参数 {key}（检查 IMVSHistToolModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"直方图缺少参数 {key}（检查 IMVSHistToolModuAlgorithm.xml 声明）");
		}
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException($"直方图参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private float ParseFloat(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"直方图缺少参数 {key}（检查 IMVSHistToolModuAlgorithm.xml 声明）");
		}
		if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			throw new InvalidOperationException($"直方图参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
