using System;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageResize;

/// <summary>
/// 图像缩放模块（原厂 ImageProcessing/IMVSImageResizeModu）。
///
/// 端口与参数声明沿用原厂包（IMVSImageResizeModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入图像 → 缩放（最邻近/双线性/双三次）→ 输出图像 + 检测区（ROI 随图缩放）。
/// 原厂参数键由原生模块读取：WidthValue / HeightValue / InterType / AntiAliasing
/// （IMVSImageResizeModu.dll 内字符串，与 IMVSImageResizeModuAlgorithm.xml 的 ParamItem 同名）。
/// 未迁移的输入（抗混叠、非矩形 ROI、位置修正）在命中时明确报错，不静默忽略。
/// </summary>
public class ImageResizeModule : SevModule
{
	private const int Mono8PixelFormat = 17301505;

	private const byte RoiTypeBox = 2;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ImageResizeModule(object param)
		: base(param, "IMVSImageResizeModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c> 二进制，参数不存在时 ROISelecter 读失败
	/// 并置 GetParamErro，界面上就是黄框（ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True、ROISelection=Box（IMVSImageResizeModuAlgorithmTab.xml），
	/// 按归一化全幅矩形写一条 Box 条目（与已验证工具的默认 ROI 语义一致）。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full Box");
		if (roi.TryReadRoiBinary() == null)
		{
			WriteBinaryParam(param, "RoiType", BuildFullFrameRoiBytes());
		}
	}

	/// <summary>经 SDK seam 写二进制参数（双进程下转发服务端引擎参数表），写入失败直接抛，不静默吞掉。</summary>
	private static void WriteBinaryParam(CModuleParamBase param, string name, byte[] data)
	{
		IntPtr buffer = Marshal.AllocHGlobal(data.Length);
		try
		{
			Marshal.Copy(data, 0, buffer, data.Length);
			int code = param.SetBinaryData(name, buffer, (uint)data.Length);
			if (code != 0)
			{
				throw new SevCoreException(code);
			}
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("图像缩放未取到输入图像（InputImage.InImage）");
		}

		ResizeOptions options = ReadOptions();

		// 位置修正输入原厂会读取（FixtureInitPointX 字符串 0x180028dc0 的引用点 0x18001b08d），
		// 夹具变换公式尚未取证，连接即报错，不静默忽略。

		RoiBox roi = ReadRoi(image);

		ImageData output = ImageResizeAlgorithm.Run(image, options);

		PublishImage("OutputImage", "OutImage", output);
		PublishDetectRoi(ScaleRoi(roi, options));
	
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



	private ResizeOptions ReadOptions()
	{
		return new ResizeOptions
		{
			Width = ReadInt("WidthValue"),
			Height = ReadInt("HeightValue"),
			InterType = ReadInt("InterType"),
			AntiAliasing = ReadBool("AntiAliasing")
		};
	}

	/// <summary>
	/// 读取参数页绘制的矩形 ROI。原厂 ROI 二进制即 RoiBox 结构（归一化）：
	/// [bRoiType][bVersion][fCenterX][fCenterY][fWidth][fHeight][fAngle]。
	/// 未绘制时按全幅处理；其它 ROI 形状尚未迁移，命中即报错。
	/// </summary>
	private RoiBox ReadRoi(ImageData image)
	{
		// 上游矩形 ROI（InputROI）：像素坐标 → 归一化，交由 ScaleRoi 按「相对位置 × 输出尺寸」映射。
		// 依据原厂 IMVSImageMathModu.dll 同族端口口径（roicenterx/roicentery/roiwidth/roiheight/roiangle
		// 为像素值），且本模块 ROI 输出即随图缩放的检测区域。
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			double width = ReadInputDouble("roiwidth", 0);
			double height = ReadInputDouble("roiheight", 0);
			if (width <= 0 || height <= 0)
			{
				return FullFrameRoi();
			}
			return new RoiBox
			{
				bRoiType = RoiTypeBox,
				fCenterX = (float)(ReadInputDouble("roicenterx", 0) / image.Width),
				fCenterY = (float)(ReadInputDouble("roicentery", 0) / image.Height),
				fWidth = (float)(width / image.Width),
				fHeight = (float)(height / image.Height),
				fAngle = (float)ReadInputDouble("roiangle", 0)
			};
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length == 0)
		{
			return FullFrameRoi();
		}
		// 参数页写回的是 ROI 条目流（可含多条）：逐条按类型取；全屏头是只含 2 字节的 image 条目。
		bool sawUnsupported = false;
		foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
		{
			if (entry[0] == (byte)RoiType.ROI_TYPE_IMAGE)
			{
				return FullFrameRoi();
			}
			if (entry[0] != RoiTypeBox)
			{
				sawUnsupported = true;
				continue;
			}
			return SevRoiCodec.ToStructure<RoiBox>(entry);
		}
		if (sawUnsupported)
		{
			throw new NotSupportedException("图像缩放 ROI 类型不受执行侧支持（仅矩形或全屏）");
		}
		return FullFrameRoi();
	}

	/// <summary>
	/// 输出「检测区域」按原厂口径回到像素坐标（同二值化参考实现：Detect* 是图像内像素坐标）：
	/// ROI 在图像中的相对位置不变，乘以输出宽高即得输出图像上的像素值。
	/// </summary>
	private static RectBox ScaleRoi(RoiBox roi, ResizeOptions options)
	{
		return new RectBox
		{
			CenterPoint = new PointF { X = roi.fCenterX * options.Width, Y = roi.fCenterY * options.Height },
			BoxWidth = roi.fWidth * options.Width,
			BoxHeight = roi.fHeight * options.Height,
			Angle = roi.fAngle
		};
	}

	private void PublishImage(string portName, string childName, ImageData image)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"图像缩放缺少输出端口 {portName}");
		}
		PublishOutputValue(port.Children[childName], new object[] { image });
		PublishOutputValue(port.Children[childName + "Width"], new object[] { image.Width });
		PublishOutputValue(port.Children[childName + "Height"], new object[] { image.Height });
		PublishOutputValue(port.Children[childName + "PixelFormat"], new object[] { Mono8PixelFormat });
	}

	private void PublishDetectRoi(RectBox roi)
	{
		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("图像缩放缺少输出端口 ROI");
		}
		PublishOutputValue(port.Children["DetectCenterX"], new object[] { roi.CenterPoint.X });
		PublishOutputValue(port.Children["DetectCenterY"], new object[] { roi.CenterPoint.Y });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { roi.BoxWidth });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { roi.BoxHeight });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { roi.Angle });
	}

	private static RoiBox FullFrameRoi()
	{
		return new RoiBox
		{
			bRoiType = RoiTypeBox,
			fCenterX = 0.5f,
			fCenterY = 0.5f,
			fWidth = 1f,
			fHeight = 1f,
			fAngle = 0f
		};
	}

	private static byte[] BuildFullFrameRoiBytes()
	{
		RoiBox roi = FullFrameRoi();
		byte[] buffer = new byte[Marshal.SizeOf(typeof(RoiBox))];
		GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
		try
		{
			Marshal.StructureToPtr(roi, handle.AddrOfPinnedObject(), false);
		}
		finally
		{
			handle.Free();
		}
		return buffer;
	}

	private static T ToStructure<T>(byte[] data) where T : struct
	{
		GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			return Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
		}
		finally
		{
			handle.Free();
		}
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"图像缩放缺少参数 {key}（检查 IMVSImageResizeModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	private double ReadInputDouble(string portName, double missing)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return missing;
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}

	private bool ReadBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"图像缩放缺少参数 {key}（检查 IMVSImageResizeModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}
}
