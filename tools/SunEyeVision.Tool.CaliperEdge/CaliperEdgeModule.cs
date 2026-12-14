using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.CaliperEdge;

/// <summary>
/// 卡尺测边模块（原厂 Location/IMVSCaliperEdgeModu）。
/// 职责：读输入端口 → 卡尺测边 → 发布输出端口；参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class CaliperEdgeModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public CaliperEdgeModule(object param)
		: base(param, "IMVSCaliperEdgeModu")
	{
	}

	/// <summary>
	/// 创建后钩子：新节点写全屏默认 ROI（roiType 含 "Full"，参数页显示全屏选中）；重开方案保持用户已保存的值。
	/// 原厂由托管参数类构造时建立 ROI 管理器（CaliperEdgeParam.cs:402，roiName="RoiType"、roiType="Full Box"），
	/// 默认 ROI 由框架创建钩子补写（framework/.../RoiManager.cs:99-113）。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CaliperEdgeParam toolParam = new CaliperEdgeParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
	}

	/// <summary>执行：输入图像 + 检测区域 → 卡尺测边 → 发布结果。</summary>
	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		CaliperEdgeOptions options = ReadOptions();
		CaliperEdgeBox box = ReadRoiBox(image.Width, image.Height);

		long started = Stopwatch.GetTimestamp();
		CaliperEdgeOutcome outcome = CaliperEdgeAlgorithm.Run(image, box, options);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, box, runTime);
		PublishFixture();
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（framework/SunEyeVision.Core/Sev.Core/SevIO.cs:1322-1324）。
	/// </summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"卡尺测边缺少输入端口 InputImage（检查 IMVSCaliperEdgeModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"卡尺测边缺少输入端口 InputImage/InImage（检查 IMVSCaliperEdgeModu.xml 声明）");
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
					$"卡尺测边未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"卡尺测边未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private double ReadInputDouble(string portName, double fallback)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	/// <summary>
	/// 生效检测区域：输入端口（继承）优先，其次参数页绘制值。
	/// 无 ROI / 全屏 ROI 是原厂默认检测区域（roiType "Full Box" 允许整幅图，CaliperEdgeParam.cs:402）；
	/// 用户绘制后为矩形 ROI（ROI_TYPE_BOX）。
	/// 继承端口 roicenterx/roicentery/roiwidth/roiheight 为像素值（同 CircleFindModule.DirectAnnulus 口径）。
	/// </summary>
	private CaliperEdgeBox ReadRoiBox(int imageWidth, int imageHeight)
	{
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			double centerX = ReadInputDouble("roicenterx", 0);
			double centerY = ReadInputDouble("roicentery", 0);
			double width = ReadInputDouble("roiwidth", 0);
			double height = ReadInputDouble("roiheight", 0);
			double angle = ReadInputDouble("roiangle", 0);
			if (width > 0 && height > 0)
			{
				return new CaliperEdgeBox(centerX, centerY, width, height, angle);
			}
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			return FullImageBox(imageWidth, imageHeight);
		}
		if (data[0] == (byte)RoiType.ROI_TYPE_IMAGE)
		{
			return FullImageBox(imageWidth, imageHeight);
		}
		if (data[0] != (byte)RoiType.ROI_TYPE_BOX || data.Length < Marshal.SizeOf(typeof(RoiBox)))
		{
			throw new InvalidOperationException(
				$"卡尺测边不支持 ROI 类型 {data[0]}：原厂 roiType 为 \"Full Box\"（整幅图或矩形）");
		}
		RoiBox box = SevRoiCodec.ToStructure<RoiBox>(data);
		return new CaliperEdgeBox(
			box.fCenterX * imageWidth,
			box.fCenterY * imageHeight,
			box.fWidth * imageWidth,
			box.fHeight * imageHeight,
			box.fAngle);
	}

	/// <summary>全屏检测区域：中心在图心、宽高为整幅图、角度 0。</summary>
	private static CaliperEdgeBox FullImageBox(int imageWidth, int imageHeight)
	{
		return new CaliperEdgeBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d);
	}

	private CaliperEdgeOptions ReadOptions()
	{
		return new CaliperEdgeOptions
		{
			FindMode = ParseInt("FindMode"),
			EdgePolarity = ParseInt("EdgePolarity"),
			Maximum = ParseInt("Maximum"),
			SortType = ParseInt("SortType"),
			FindOrient = ParseInt("FindOrient"),
			MinScore = ParseDouble("MinScore"),
			ContrastTH = ParseInt("ContrastTH"),
			HalfKernelSize = ParseInt("HalfKernelSize"),
			NumLimitEnable = ParseBool("NumLimitEnable"),
			NumLimitLow = ParseInt("NumLimitLow"),
			NumLimitHigh = ParseInt("NumLimitHigh"),
			EdgePointXLimitEnable = ParseBool("EdgePointXLimitEnable"),
			EdgePointXLimitLow = ParseDouble("EdgePointXLimitLow"),
			EdgePointXLimitHigh = ParseDouble("EdgePointXLimitHigh"),
			EdgePointYLimitEnable = ParseBool("EdgePointYLimitEnable"),
			EdgePointYLimitLow = ParseDouble("EdgePointYLimitLow"),
			EdgePointYLimitHigh = ParseDouble("EdgePointYLimitHigh")
		};
	}

	/// <summary>回填输出（端口名与顺序照 IMVSCaliperEdgeModu.xml Output 分类与托管结果类 CaliperEdgeResult.cs:17-62）。</summary>
	private void PublishResult(CaliperEdgeOutcome outcome, CaliperEdgeBox box, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1 表示找到、0 表示失败；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		List<CaliperEdgeEdge> edges = outcome.Edges;
		PublishOutputValue(RequireOutput("EdgeStatus"), edges.Select(e => (object)e.Status).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdgeNum"), new object[] { edges.Count });
		PublishOutputValue(RequireOutput("CaliperEdgeScore"), edges.Select(e => (object)(float)e.Score).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdgePolarity"), edges.Select(e => (object)e.Polarity).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdgeBias"), edges.Select(e => (object)(float)e.Bias).ToArray());

		SevIO edgePoint = RequireOutput("EdgePoint");
		PublishOutputValue(edgePoint.Children["CaliperEdgePointX"], edges.Select(e => (object)(float)e.Point.X).ToArray());
		PublishOutputValue(edgePoint.Children["CaliperEdgePointY"], edges.Select(e => (object)(float)e.Point.Y).ToArray());

		SevIO lineStart = RequireOutput("LineStartPoint");
		PublishOutputValue(lineStart.Children["LineStartPointX"], edges.Select(e => (object)(float)e.Line.StartX).ToArray());
		PublishOutputValue(lineStart.Children["LineStartPointY"], edges.Select(e => (object)(float)e.Line.StartY).ToArray());

		SevIO lineEnd = RequireOutput("LineEndPoint");
		PublishOutputValue(lineEnd.Children["LineEndPointX"], edges.Select(e => (object)(float)e.Line.EndX).ToArray());
		PublishOutputValue(lineEnd.Children["LineEndPointY"], edges.Select(e => (object)(float)e.Line.EndY).ToArray());

		PublishOutputValue(RequireOutput("LineAngle"), edges.Select(e => (object)(float)e.Line.AngleDegrees).ToArray());

		SevIO roiPort = RequireOutput("ROI");
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { (float)box.CenterX });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { (float)box.CenterY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { (float)box.Width });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { (float)box.Height });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { (float)box.AngleDegrees });
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*，不做坐标换算
	/// （证据同 LineFindModule.PublishFixture：CVmAlgModuleBase::ProcessOutput 仅在状态为 1 时写 10 个叶子）。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("卡尺测边缺少输出端口 Output Position Correction Info（位置修正夹具）");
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

	/// <summary>角度归一到 (-180,180]（原厂 IMVSImageFixtureModu 口径，同 LineFindModule）。</summary>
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
			$"卡尺测边缺少输出端口 {portName}（检查 IMVSCaliperEdgeModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"卡尺测边缺少参数 {key}（检查 IMVSCaliperEdgeModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"卡尺测边参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"卡尺测边缺少参数 {key}（检查 IMVSCaliperEdgeModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"卡尺测边缺少参数 {key}（检查 IMVSCaliperEdgeModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}
}
