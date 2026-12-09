using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.Bcr2d;

/// <summary>
/// 二维码识别模块（原厂 Recognition/IMVS2dBcrModu）。
///
/// 端口与参数沿用原厂声明包。执行链：输入图像 + 矩形 ROI → QR/DM 模型识别 → 数量判据
/// → 逐项发布 CodeNum/CodeStatus/CodeStr/CodePosAngle/PPM/Rect/EstVersion/ROI/DebugInfo。
/// 位置修正夹具按原厂口径原样透传。字符验证未迁移（开启抛 NotSupportedException）。
/// </summary>
public class Bcr2dModule : SevModule
{
	private const byte RoiTypeImage = 1;

	private const byte RoiTypeBox = 2;

	public Bcr2dModule(object param)
		: base(param, "IMVS2dBcrModu")
	{
	}

	/// <summary>
	/// 创建后钩子：参数页「形状」读 <c>RoiType</c> 二进制；本模块 FullScreenEnable=True
	/// （IMVS2dBcrModuAlgorithmTab.xml:18），新节点写全屏头，重开方案不覆盖用户已画的值。
	/// 原厂 ROI 管理器类型串为 "Full UroBox"（IMVS2dBcrModuCs 反编译:589）。
	/// </summary>
	protected override void OnModuleCreated()
	{
		Bcr2dParam toolParam = new Bcr2dParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
	}

	public override void ExecuteModule()
	{
		ImageData source = ReadInputImage();
		Bcr2dRoi roi = ReadRoi((int)source.Width, (int)source.Height);
		Bcr2dOptions options = ReadOptions();

		long started = System.Diagnostics.Stopwatch.GetTimestamp();
		List<Bcr2dCode> codes = Bcr2dAlgorithm.Run(source, roi, options);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(codes, roi, runTime, options, (int)source.Width, (int)source.Height);
		PublishFixture();
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"二维码缺少输入端口 InputImage（检查 IMVS2dBcrModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"二维码缺少输入端口 InputImage/InImage（检查 IMVS2dBcrModu.xml 声明）");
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
					$"二维码未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"二维码未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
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

	private Bcr2dRoi ReadRoi(int imageWidth, int imageHeight)
	{
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			double centerX = ReadInputDouble("roicenterx", 0);
			double centerY = ReadInputDouble("roicentery", 0);
			double width = ReadInputDouble("roiwidth", 0);
			double height = ReadInputDouble("roiheight", 0);
			if (width > 0 && height > 0)
			{
				return new Bcr2dRoi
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
			return Bcr2dRoi.Full();
		}
		if (data[0] == RoiTypeImage)
		{
			return Bcr2dRoi.Full();
		}
		if (data[0] != RoiTypeBox || data.Length < Marshal.SizeOf(typeof(RoiBox)))
		{
			throw new NotSupportedException($"二维码不支持 ROI 类型 {data[0]}：原厂 roiType 为 \"Full UroBox\"");
		}
		RoiBox box = SevRoiCodec.ToStructure<RoiBox>(data);
		return new Bcr2dRoi
		{
			IsFull = false,
			CenterX = box.fCenterX * imageWidth,
			CenterY = box.fCenterY * imageHeight,
			Width = box.fWidth * imageWidth,
			Height = box.fHeight * imageHeight,
			AngleDeg = box.fAngle
		};
	}

	private Bcr2dOptions ReadOptions()
	{
		return new Bcr2dOptions
		{
			QrCode = ParseBool("QRCode"),
			DmCode = ParseBool("DMCode"),
			LocCodeNum = ParseInt("LocCodeNum"),
			MinBarSize = ParseInt("MinBarSize"),
			MaxBarSize = ParseInt("MaxBarSize"),
			SampleLevel = ParseInt("SampleLevel"),
			Mirror = ParseInt("Mirror"),
			Polarity = ParseInt("Polarity"),
			EdgeType = ParseInt("EdgeType"),
			DistortionFlag = ParseInt("DistortionFlag"),
			WaitingTime = ParseInt("WaitingTime"),
			AppMode = ParseInt("AppMode"),
			Rectangle = ParseInt("Rectangle"),
			NumLimitEnable = ParseBool("NumLimitEnable"),
			NumLimitLow = ParseInt("NumLimitLow"),
			NumLimitHigh = ParseInt("NumLimitHigh"),
			VerifyEnable = ParseBool("VerifyEnable")
		};
	}

	private void PublishResult(List<Bcr2dCode> codes, Bcr2dRoi roi, double runTime, Bcr2dOptions options, int imageWidth, int imageHeight)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		ReportedResultOk = Bcr2dAlgorithm.Passed(codes, options);

		PublishOutputValue(RequireOutput("CodeNum"), new object[] { codes.Count });
		PublishOutputValue(RequireOutput("CodeStatus"), Map(codes, c => (object)c.Status));
		PublishOutputValue(RequireOutput("CodeStr"), Map(codes, c => (object)(c.Text ?? string.Empty)));
		PublishOutputValue(RequireOutput("CodePosAngle"), Map(codes, c => (object)(float)c.AngleDeg));
		PublishOutputValue(RequireOutput("PPM"), Map(codes, c => (object)(float)c.Ppm));
		// 原厂 EstVersion「评估版本」无稳定 HALCON 等价字段（见交付报告），按 0 发布。
		PublishOutputValue(RequireOutput("EstVersion"), Map(codes, _ => (object)0));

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
	private void PublishRoi(Bcr2dRoi roi, int imageWidth, int imageHeight)
	{
		SevIO roiPort = RequireOutput("ROI");
		double centerX = roi.IsFull ? imageWidth / 2.0 : roi.CenterX;
		double centerY = roi.IsFull ? imageHeight / 2.0 : roi.CenterY;
		double width = roi.IsFull ? imageWidth : roi.Width;
		double height = roi.IsFull ? imageHeight : roi.Height;
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"],
			new object[] { (float)centerX });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"],
			new object[] { (float)centerY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { (float)width });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { (float)height });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { (float)(roi.IsFull ? 0.0 : roi.AngleDeg) });
	}

	/// <summary>调试信息：原厂 DebugFlag 已注释，不发调试数据。</summary>
	private void PublishDebugInfo()
	{
		SevIO debug = RequireOutput("DebugInfo");
		PublishOutputValue(debug.Children["DebugInfoState"], new object[] { 0 });
		PublishOutputValue(debug.Children["DebugInfoSize"], new object[] { 0 });
		PublishOutputValue(debug.Children["DebugInfoAddr"], new object[] { string.Empty });
	}

	/// <summary>位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*。</summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("二维码缺少输出端口 Output Position Correction Info（位置修正夹具）");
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

	private static object[] Map(List<Bcr2dCode> codes, Func<Bcr2dCode, object> selector)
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
			$"二维码缺少输出端口 {portName}（检查 IMVS2dBcrModu.xml 声明）");
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"二维码缺少参数 {key}（检查 IMVS2dBcrModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"二维码缺少参数 {key}（检查 IMVS2dBcrModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"二维码参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
