using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ColorSegment;

/// <summary>
/// 颜色分割模块（原厂 ColorProcessing/IMVSColorSegmentModu）。
///
/// 端口与参数声明沿用原厂包（IMVSColorSegmentModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：RGB 图像 + 检测区域 + 颜色范围列表 → 按颜色空间逐范围三通道阈值 → 孔洞填充/杂斑筛除
/// → 类别灰度标记图 + 伪彩渲染图 + 总面积 + 面积判据 ModuStatus + 类别信息。
/// 参数键与原生模块一致：InputColorRange / HoleArea / ClutterArea / AreaLimitEnable / AreaLimitLow / AreaLimitHigh。
/// ROI 支持全图/矩形/圆环（端口或 RoiType 二进制参数）；位置修正（Fixture* 输入）暂未迁移，连接即报错。
/// 颜色范围与类别语义见 ColorSegmentAlgorithm 顶部证据。
/// </summary>
public class ColorSegmentModule : SevModule
{
	private const byte RoiTypeFull = 1;

	private const byte RoiTypeBox = 2;

	private const byte RoiTypeAnnulus = 3;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ColorSegmentModule(object param)
		: base(param, "IMVSColorSegmentModu")
	{
	}

	/// <summary>
	/// 创建后钩子：参数页「形状」读 <c>RoiType</c> 二进制；控件在本参数缺失时读取失败并显示黄框
	/// （ROISelecter.cs:1393-1414）。本模块 FullScreenEnable=True（IMVSColorSegmentModuAlgorithmTab.xml），
	/// 新节点写全屏头 [1][0]；重开方案不覆盖用户已画的值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		ColorSegmentParam toolParam = new ColorSegmentParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
	}

	public override void ExecuteModule()
	{
		EnsureFixtureAbsent();

		ImageData source = ReadInputImage();
		ColorSegmentRoi roi = ReadRoi(source);
		ColorSegmentOptions options = new ColorSegmentOptions
		{
			GlobalHoleArea = ParseNonNegativeInt("HoleArea"),
			GlobalClutterArea = ParseNonNegativeInt("ClutterArea"),
			AreaLimitEnable = ParseBool("AreaLimitEnable"),
			AreaLimitLow = ParseDouble("AreaLimitLow"),
			AreaLimitHigh = ParseDouble("AreaLimitHigh")
		};
		options.Ranges.AddRange(ColorSegmentAlgorithm.ParseRanges(Params["InputColorRange"]));

		long started = Stopwatch.GetTimestamp();
		ColorSegmentOutcome outcome = ColorSegmentAlgorithm.Run(source, roi, options);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
		PublishFixture();
	}

	private void EnsureFixtureAbsent()
	{
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("颜色分割位置修正（Fixture* 输入）尚未迁移");
		}
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（同 ColorExtractModule.ReadInputImage 的还原口径）。
	/// </summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"颜色分割缺少输入端口 InputImage（检查 IMVSColorSegmentModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"颜色分割缺少输入端口 InputImage/InImage（检查 IMVSColorSegmentModu.xml 声明）");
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
					$"颜色分割未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"颜色分割未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 生效检测区域：圆环/扇环继承端口优先，其次矩形继承端口，再参数页 <c>RoiType</c> 绘制值。
	/// ROI 类型集合为 Full/Box/SectorRing/Sector（ColorSegmentParam 的 RoiManager）；
	/// 圆环与扇环都序列化为 ANNULUS 条目（ROISelecter.GetRoiType），角度由 fStartAngle/fEndAngle 区分。
	/// </summary>
	private ColorSegmentRoi ReadRoi(ImageData image)
	{
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			return new ColorSegmentRoi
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
			return new ColorSegmentRoi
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
					return ColorSegmentRoi.FullFrame();
				}
				if (entry[0] == RoiTypeBox)
				{
					RoiBox box = SevRoiCodec.ToStructure<RoiBox>(entry);
					return new ColorSegmentRoi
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
					return new ColorSegmentRoi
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
				throw new NotSupportedException("颜色分割 ROI 类型不受执行侧支持（全图/矩形/圆环/扇形环）");
			}
		}

		return ColorSegmentRoi.FullFrame();
	}

	private void PublishResult(ColorSegmentOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂 1=通过、0=NG；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Passed;
		PublishOutputValue(RequireOutput("TotalArea"), new object[] { (float)outcome.TotalArea });

		SevIO classInfo = RequireOutput("ClassInfo");
		PublishOutputValue(classInfo.Children["ClassName"], outcome.ClassNames.ConvertAll(name => (object)name).ToArray());
		PublishOutputValue(classInfo.Children["GrayValue"], outcome.GrayValues.ConvertAll(value => (object)value).ToArray());

		SevIO imagePort = RequireOutput("OutputImage");
		PublishOutputValue(imagePort.Children["OutImage"], new object[] { outcome.LabelImage });
		PublishOutputValue(imagePort.Children["OutImageWidth"], new object[] { outcome.LabelImage.Width });
		PublishOutputValue(imagePort.Children["OutImageHeight"], new object[] { outcome.LabelImage.Height });
		PublishOutputValue(imagePort.Children["OutImagePixelFormat"], new object[] { (int)ColorSegmentAlgorithm.Mono8PixelFormat });

		SevIO renderPort = RequireOutput("OutRenderImage");
		PublishOutputValue(renderPort.Children["RenderImage"], new object[] { outcome.RenderImage });
		PublishOutputValue(renderPort.Children["RenderImageWidth"], new object[] { outcome.RenderImage.Width });
		PublishOutputValue(renderPort.Children["RenderImageHeight"], new object[] { outcome.RenderImage.Height });
		PublishOutputValue(renderPort.Children["RenderImagePixelFormat"], new object[] { (int)ColorSegmentAlgorithm.Rgb24PixelFormat });

		ColorSegmentRoi roi = outcome.Roi;
		bool annulus = roi.Type == RoiTypeAnnulus;
		SevIO roiPort = RequireOutput("ROI");
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"],
			new object[] { (float)(roi.Type == RoiTypeFull ? outcome.LabelImage.Width / 2.0 : roi.CenterX) });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"],
			new object[] { (float)(roi.Type == RoiTypeFull ? outcome.LabelImage.Height / 2.0 : roi.CenterY) });
		PublishOutputValue(roiPort.Children["DetectWidth"],
			new object[] { (float)(roi.Type == RoiTypeFull ? outcome.LabelImage.Width : roi.Type == RoiTypeBox ? roi.Width : roi.OuterRadius * 2.0) });
		PublishOutputValue(roiPort.Children["DetectHeight"],
			new object[] { (float)(roi.Type == RoiTypeFull ? outcome.LabelImage.Height : roi.Type == RoiTypeBox ? roi.Height : roi.OuterRadius * 2.0) });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { (float)(roi.Type == RoiTypeBox ? roi.Angle : 0.0) });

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

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*，不做坐标换算
	/// （证据同 ColorExtractModule.PublishFixture：IMVSCircleFindModu.dll FUN_18000bba0，
	/// 角度归一到 (-180,180]、缩放 0 按 1，见 IMVSImageFixtureModu.dll FUN_180008100）。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("颜色分割缺少输出端口 Output Position Correction Info（位置修正夹具）");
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
			$"颜色分割缺少输出端口 {portName}（检查 IMVSColorSegmentModu.xml 声明）");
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
			throw new InvalidOperationException($"颜色分割 ROI 输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"颜色分割缺少参数 {key}（检查 IMVSColorSegmentModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private int ParseNonNegativeInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"颜色分割缺少参数 {key}（检查 IMVSColorSegmentModuAlgorithm.xml 声明）");
		}
		if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException($"颜色分割参数 {key} 取值无法解析：{text}");
		}
		if (value < 0)
		{
			throw new InvalidOperationException($"颜色分割参数 {key} 取值 {value} 不能为负。");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"颜色分割缺少参数 {key}（检查 IMVSColorSegmentModuAlgorithm.xml 声明）");
		}
		if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"颜色分割参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
