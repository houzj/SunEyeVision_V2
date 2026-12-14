using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ColorExtract;

/// <summary>
/// 颜色抽取模块（原厂 ColorProcessing/IMVSColorExtractModu）。
///
/// 端口与参数声明沿用原厂包（IMVSColorExtractModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：RGB 图像 + 检测区域 + 颜色范围列表 → 指定颜色空间逐通道阈值抽取 → 二值图（目标 255、其它 0）
/// + 总面积 + 面积判据 ModuStatus。
/// 参数键与原生模块一致：InputColorRange / AreaLimitEnable / AreaLimitLow / AreaLimitHigh。
/// ROI 支持全图/矩形/圆环（端口或 RoiType 二进制参数）；位置修正（Fixture*）未迁移，连接即报错。
/// ModuStatus 由本模块按面积判据写入（原厂 CIMVSColorExtractModu::LimitJudge），不交给执行引擎覆盖。
/// </summary>
public class ColorExtractModule : SevModule
{
	private const byte RoiTypeFull = 1;

	private const byte RoiTypeBox = 2;

	private const byte RoiTypeAnnulus = 3;

	private const int Mono8PixelFormat = 17301505;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ColorExtractModule(object param)
		: base(param, "IMVSColorExtractModu")
	{
	}

	/// <summary>
	/// 创建后钩子：参数页「形状」读 <c>RoiType</c> 二进制、屏蔽区读 <c>ExternRoiType</c>，
	/// 参数不存在时控件读取失败并显示黄框（ROISelecter.cs:1393-1414）。
	/// 本模块 FullScreenEnable=True（IMVSColorExtractModuAlgorithmTab.xml），默认写全屏头 [1][0]；
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		ColorExtractParam toolParam = new ColorExtractParam(ID);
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
		EnsureFixtureAbsent();

		ImageData source = ReadInputImage();
		ColorExtractRoi roi = ReadRoi(source);
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(source.Width, source.Height);

		ColorExtractOptions options = new ColorExtractOptions
		{
			AreaLimitEnable = ParseBool("AreaLimitEnable"),
			AreaLimitLow = ParseDouble("AreaLimitLow"),
			AreaLimitHigh = ParseDouble("AreaLimitHigh"),
			Ranges = ColorExtractAlgorithm.ParseRanges(Params["InputColorRange"])
		};

		long started = Stopwatch.GetTimestamp();
		ColorExtractOutcome outcome = ColorExtractAlgorithm.Run(source, roi, blindAreas, options);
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
			throw new NotSupportedException("颜色抽取位置修正（Fixture* 输入）尚未迁移");
		}
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（同 PixelCountModule.ReadInputImage 的还原口径）。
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
					$"颜色抽取未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"颜色抽取未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 读屏蔽区多边形（<c>ExternRoiType</c>）：ROISelecter 写回归一化坐标
	/// （ROISelecter.cs:2585-2610 → <c>GetNormalizeParseBytes</c>），按图像尺寸换算为像素。
	/// 未绘制屏蔽区时参数为 2 字节空头（[0][0]），解析结果为零条多边形。
	/// </summary>
	private List<(float[] Xs, float[] Ys)> ReadBlindAreas(int width, int height)
	{
		List<(float[] Xs, float[] Ys)> areas = new();
		if (!TryGetBinaryParam("ExternRoiType", out byte[] data) || data == null || data.Length == 0)
		{
			return areas;
		}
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
		return areas;
	}

	/// <summary>
	/// 生效检测区域：圆环/扇环继承端口优先，其次矩形继承端口，再参数页 <c>RoiType</c> 绘制值。
	/// ROI 类型集合为 Full/Box/SectorRing/Sector（ColorExtractParam 的 RoiManager）；
	/// SectorRing 与 Sector 都序列化为 ROI_TYPE_ANNULUS 条目（ROISelecter.GetRoiType：
	/// "OverSector"/"Sector"/"Circle" → ROIType.SectorRing），角度由 fStartAngle/fEndAngle 区分。
	/// </summary>
	private ColorExtractRoi ReadRoi(ImageData image)
	{
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			return new ColorExtractRoi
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
			return new ColorExtractRoi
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
			bool sawUnsupported = false;
			foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
			{
				if (entry[0] == RoiTypeFull)
				{
					return ColorExtractRoi.FullFrame();
				}
				if (entry[0] == RoiTypeBox)
				{
					RoiBox box = SevRoiCodec.ToStructure<RoiBox>(entry);
					return new ColorExtractRoi
					{
						Type = RoiTypeBox,
						CenterX = box.fCenterX * image.Width,
						CenterY = box.fCenterY * image.Height,
						Width = box.fWidth * image.Width,
						Height = box.fHeight * image.Height,
						Angle = box.fAngle
					};
				}
				if (entry[0] == RoiTypeAnnulus)
				{
					RoiAnnulus annulus = SevRoiCodec.ToStructure<RoiAnnulus>(entry);
					double startAngle = annulus.fStartAngle;
					double endAngle = annulus.fEndAngle;
					return new ColorExtractRoi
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
				sawUnsupported = true;
			}
			if (sawUnsupported)
			{
				throw new NotSupportedException("颜色抽取 ROI 类型不受执行侧支持（全图/矩形/圆环/扇形环）");
			}
		}

		return ColorExtractRoi.FullFrame();
	}

	private void PublishResult(ColorExtractOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂 1=通过、0=NG；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Passed;
		PublishOutputValue(RequireOutput("TotalArea"), new object[] { (float)outcome.TotalArea });

		SevIO imagePort = Outputs["OutputImage"];
		if (imagePort == null)
		{
			throw new InvalidOperationException("颜色抽取缺少输出端口 OutputImage（检查 IMVSColorExtractModu.xml 声明）");
		}
		PublishOutputValue(imagePort.Children["OutImage"], new object[] { outcome.OutputImage });
		PublishOutputValue(imagePort.Children["OutImageWidth"], new object[] { outcome.OutputImage.Width });
		PublishOutputValue(imagePort.Children["OutImageHeight"], new object[] { outcome.OutputImage.Height });
		PublishOutputValue(imagePort.Children["OutImagePixelFormat"], new object[] { Mono8PixelFormat });

		ColorExtractRoi roi = outcome.Roi;
		bool annulus = roi.Type == RoiTypeAnnulus;
		SevIO roiPort = Outputs["ROI"];
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"],
			new object[] { (float)(roi.Type == RoiTypeFull ? outcome.OutputImage.Width / 2.0 : roi.CenterX) });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"],
			new object[] { (float)(roi.Type == RoiTypeFull ? outcome.OutputImage.Height / 2.0 : roi.CenterY) });
		PublishOutputValue(roiPort.Children["DetectWidth"],
			new object[] { (float)(roi.Type == RoiTypeFull ? outcome.OutputImage.Width : roi.Type == RoiTypeBox ? roi.Width : roi.OuterRadius * 2.0) });
		PublishOutputValue(roiPort.Children["DetectHeight"],
			new object[] { (float)(roi.Type == RoiTypeFull ? outcome.OutputImage.Height : roi.Type == RoiTypeBox ? roi.Height : roi.OuterRadius * 2.0) });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { (float)(roi.Type == RoiTypeBox ? roi.Angle : 0.0) });

		SevIO annulusPort = Outputs["ROIAnnulus"];
		PublishOutputValue(annulusPort.Children["DetectAnnulusCenterPoint"].Children["DetectAnnulusCenterX"],
			new object[] { (float)(annulus ? roi.CenterX : 0.0) });
		PublishOutputValue(annulusPort.Children["DetectAnnulusCenterPoint"].Children["DetectAnnulusCenterY"],
			new object[] { (float)(annulus ? roi.CenterY : 0.0) });
		PublishOutputValue(annulusPort.Children["DetectAnnulusInnerRadius"], new object[] { (float)(annulus ? roi.InnerRadius : 0.0) });
		PublishOutputValue(annulusPort.Children["DetectAnnulusOuterRadius"], new object[] { (float)(annulus ? roi.OuterRadius : 0.0) });
		PublishOutputValue(annulusPort.Children["DetectAnnulusStartAngle"], new object[] { (float)(annulus ? roi.StartAngle : 0.0) });
		PublishOutputValue(annulusPort.Children["DetectAnnulusAngleExtend"], new object[] { (float)(annulus ? roi.AngleExtend : 0.0) });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException($"颜色抽取缺少输出端口 {portName}（检查 IMVSColorExtractModu.xml 声明）");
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
			throw new InvalidOperationException($"颜色抽取 ROI 输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"颜色抽取缺少参数 {key}（检查 IMVSColorExtractModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"颜色抽取缺少参数 {key}（检查 IMVSColorExtractModuAlgorithm.xml 声明）");
		}
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"颜色抽取参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
