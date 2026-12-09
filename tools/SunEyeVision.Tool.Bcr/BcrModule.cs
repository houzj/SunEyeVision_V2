using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.Bcr;

/// <summary>
/// 一维条码识别模块（原厂 Recognition/IMVSBcrModu）。
///
/// 端口与参数沿用原厂声明包。执行链：输入图像 + 矩形 ROI → HALCON 一维码模型（六码制）识别
/// → 数量判据 → 逐项发布 CodeNum/CodeStatus/CodeStr/CodeType/CodeAngle/PPM/Rect/ROI/DebugInfo。
/// 位置修正夹具按原厂口径原样透传。字符验证未迁移（开启抛 NotSupportedException）。
/// </summary>
public class BcrModule : SevModule
{
	private const byte RoiTypeImage = 1;

	private const byte RoiTypeBox = 2;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public BcrModule(object param)
		: base(param, "IMVSBcrModu")
	{
	}

	/// <summary>
	/// 创建后钩子：参数页「形状」读 <c>RoiType</c> 二进制；本模块 FullScreenEnable=True
	/// （IMVSBcrModuAlgorithmTab.xml:18），新节点写全屏头，重开方案不覆盖用户已画的值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		BcrParam toolParam = new BcrParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
	}

	public override void ExecuteModule()
	{
		ImageData source = ReadInputImage();
		BcrRoi roi = ReadRoi((int)source.Width, (int)source.Height);
		BcrOptions options = ReadOptions();

		long started = System.Diagnostics.Stopwatch.GetTimestamp();
		List<BcrCode> codes = BcrAlgorithm.Run(source, roi, options);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(codes, roi, runTime, options, (int)source.Width, (int)source.Height);
		PublishFixture();
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"一维条码缺少输入端口 InputImage（检查 IMVSBcrModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"一维条码缺少输入端口 InputImage/InImage（检查 IMVSBcrModu.xml 声明）");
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
					$"一维条码未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"一维条码未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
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
	/// 生效检测区域：继承端口（像素值）优先，其次参数页 RoiType 二进制；全屏/矩形两种（roiType "Full Box"）。
	/// 继承端口与 Convert 的 roicenterx 等同口径（CaliperEdgeModule.ReadRoiBox）。
	/// </summary>
	private BcrRoi ReadRoi(int imageWidth, int imageHeight)
	{
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			double centerX = ReadInputDouble("roicenterx", 0);
			double centerY = ReadInputDouble("roicentery", 0);
			double width = ReadInputDouble("roiwidth", 0);
			double height = ReadInputDouble("roiheight", 0);
			if (width > 0 && height > 0)
			{
				return new BcrRoi
				{
					IsFull = false,
					CenterX = centerX,
					CenterY = centerY,
					Width = width,
					Height = height,
					AngleDeg = ReadInputDouble("roiangle", 0)
				};
			}
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			return BcrRoi.Full();
		}
		if (data[0] == RoiTypeImage)
		{
			return BcrRoi.Full();
		}
		if (data[0] != RoiTypeBox || data.Length < Marshal.SizeOf(typeof(RoiBox)))
		{
			throw new NotSupportedException($"一维条码不支持 ROI 类型 {data[0]}：原厂 roiType 为 \"Full Box\"");
		}
		RoiBox box = SevRoiCodec.ToStructure<RoiBox>(data);
		return new BcrRoi
		{
			IsFull = false,
			CenterX = box.fCenterX * imageWidth,
			CenterY = box.fCenterY * imageHeight,
			Width = box.fWidth * imageWidth,
			Height = box.fHeight * imageHeight,
			AngleDeg = box.fAngle
		};
	}

	private BcrOptions ReadOptions()
	{
		return new BcrOptions
		{
			Code39 = ParseBool("CODE39"),
			Code128 = ParseBool("CODE128"),
			Codabar = ParseBool("CODABAR"),
			Ean = ParseBool("EAN"),
			Itf25 = ParseBool("ITF25"),
			Code93 = ParseBool("CODE93"),
			BarNum = ParseInt("BarNum"),
			PreSampleLevel = ParseInt("PreSampleLevel"),
			LocWinSize = ParseInt("LocWinSize"),
			SegQuietW = ParseInt("SegQuietW"),
			DfkMinSize = ParseInt("DfkMinSize"),
			DfkMaxSize = ParseInt("DfkMaxSize"),
			WaitingTime = ParseInt("WaitingTime"),
			NumLimitEnable = ParseBool("NumLimitEnable"),
			NumLimitLow = ParseInt("NumLimitLow"),
			NumLimitHigh = ParseInt("NumLimitHigh"),
			VerifyEnable = ParseBool("VerifyEnable")
		};
	}

	private void PublishResult(List<BcrCode> codes, BcrRoi roi, double runTime, BcrOptions options, int imageWidth, int imageHeight)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂 0=NG、1=OK（帮助页与 Display.xml 的 Status 映射口径）；本工具：有码且满足数量判据为 1。
		ReportedResultOk = BcrAlgorithm.Passed(codes, options);

		PublishOutputValue(RequireOutput("CodeNum"), new object[] { codes.Count });
		PublishOutputValue(RequireOutput("CodeStatus"), Map(codes, c => (object)c.Status));
		PublishOutputValue(RequireOutput("CodeStr"), Map(codes, c => (object)(c.Text ?? string.Empty)));
		PublishOutputValue(RequireOutput("CodeType"), Map(codes, c => (object)c.CodeType));
		PublishOutputValue(RequireOutput("CodeAngle"), Map(codes, c => (object)(float)c.AngleDeg));
		PublishOutputValue(RequireOutput("PPM"), Map(codes, c => (object)(float)c.Ppm));

		SevIO rect = RequireOutput("Rect");
		PublishOutputValue(rect.Children["CenterPoint"].Children["CenterX"], Map(codes, c => (object)(float)c.CenterX));
		PublishOutputValue(rect.Children["CenterPoint"].Children["CenterY"], Map(codes, c => (object)(float)c.CenterY));
		PublishOutputValue(rect.Children["BoxWidth"], Map(codes, c => (object)(float)c.Width));
		PublishOutputValue(rect.Children["BoxHeight"], Map(codes, c => (object)(float)c.Height));
		PublishOutputValue(rect.Children["BoxAngle"], Map(codes, c => (object)(float)c.BoxAngleDeg));

		PublishRoi(roi, imageWidth, imageHeight);
		PublishDebugInfo();
	}

	/// <summary>检测区域输出：全屏时按整幅图几何发布（与 CaliperEdge/ColorSegment 的全屏口径一致）。</summary>
	private void PublishRoi(BcrRoi roi, int imageWidth, int imageHeight)
	{
		SevIO roiPort = RequireOutput("ROI");
		double centerX = roi.IsFull ? imageWidth / 2.0 : roi.CenterX;
		double centerY = roi.IsFull ? imageHeight / 2.0 : roi.CenterY;
		double width = roi.IsFull ? imageWidth : roi.Width;
		double height = roi.IsFull ? imageHeight : roi.Height;
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { (float)centerX });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { (float)centerY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { (float)width });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { (float)height });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { (float)(roi.IsFull ? 0.0 : roi.AngleDeg) });
	}

	/// <summary>调试信息：原厂 DebugFlag 在 AlgorithmTab 被注释（IMVSBcrModuAlgorithmTab.xml:129-138），不发调试数据。</summary>
	private void PublishDebugInfo()
	{
		SevIO debug = RequireOutput("DebugInfo");
		PublishOutputValue(debug.Children["DebugInfoState"], new object[] { 0 });
		PublishOutputValue(debug.Children["DebugInfoSize"], new object[] { 0 });
		PublishOutputValue(debug.Children["DebugInfoAddr"], new object[] { string.Empty });
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*，不做坐标换算
	/// （证据同 CaliperEdgeModule.PublishFixture）。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("一维条码缺少输出端口 Output Position Correction Info（位置修正夹具）");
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
		values[2] = NormalizeAngle(values[2]);
		values[7] = NormalizeAngle(values[7]);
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

	private static double NormalizeAngle(double angle)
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

	private static object[] Map(List<BcrCode> codes, Func<BcrCode, object> selector)
	{
		object[] values = new object[codes.Count];
		for (int i = 0; i < codes.Count; i++)
		{
			values[i] = selector(codes[i]);
		}
		return values;
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"一维条码缺少输出端口 {portName}（检查 IMVSBcrModu.xml 声明）");
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"一维条码缺少参数 {key}（检查 IMVSBcrModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"一维条码缺少参数 {key}（检查 IMVSBcrModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"一维条码参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
