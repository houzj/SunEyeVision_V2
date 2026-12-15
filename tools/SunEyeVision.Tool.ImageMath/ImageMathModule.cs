using System;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageMath;

/// <summary>
/// 图像运算模块（原厂 ImageProcessing/IMVSImageMathModu）。
///
/// 端口与参数声明沿用原厂包（IMVSImageMathModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：图像1（+ 图像2）→ 按 ArithmeticType 逐像素运算 → 输出图像 + 检测区域。
/// 原厂帮助明确「仅支持全图运算，无法指定 ROI」，故 ROI 只回填检测区域输出、不参与运算。
/// 参数键与原生 dll 字符串一致：ArithmeticType / ImageK1 / ImageK2 / ImageC。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class ImageMathModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ImageMathModule(object param)
		: base(param, "IMVSImageMathModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c> 二进制，参数不存在时 ROISelecter 读失败
	/// 并置 GetParamErro，界面上就是黄框（ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True（IMVSImageMathModuAlgorithmTab.xml），默认写全屏头 [1][0]，
	/// 与已验证工具（CircleFind/ImageBinarization/PixelCountVA/ContourMatch）同口径。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full Box");
		if (roi.TryReadRoiBinary() == null)
		{
			roi.SetDefaultRoi();
		}
	}

	public override void ExecuteModule()
	{
		ImageData image1 = ReadInputImageValue(null, "InImage1", "InImage1Width", "InImage1Height", "InImage1PixelFormat");
		if (image1?.ImageBuffer == null)
		{
			throw new InvalidOperationException("图像运算未取到图像1（InputImage1.InImage1）");
		}
		// InImage2 未连接时保持 null，交由算法按运算类型决定是否必需。
		ImageData image2 = IsConnected("InImage2")
			? ReadInputImageValue(null, "InImage2", "InImage2Width", "InImage2Height", "InImage2PixelFormat")
			: null;

		// 位置修正输入原厂会读取（FixtureInitPointX 字符串 0x18002adc0 的引用点 0x18001b08d），
		// 夹具变换公式尚未取证，连接即报错，不静默忽略。
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("图像运算位置修正（夹具）尚未迁移（Fixture* 输入）");
		}

		ImageMathOptions options = new ImageMathOptions
		{
			ArithmeticType = ReadInt("ArithmeticType"),
			K1 = ReadDouble("ImageK1"),
			K2 = ReadDouble("ImageK2"),
			C = ReadDouble("ImageC")
		};

		ImageData output = ImageMathAlgorithm.Run(image1, image2, options);

		SevIO port = Outputs["OutputImage"];
		if (port == null)
		{
			throw new InvalidOperationException("图像运算缺少输出端口 OutputImage");
		}
		PublishOutputValue(port.Children["OutImage"], new object[] { output });
		PublishOutputValue(port.Children["OutImageWidth"], new object[] { output.Width });
		PublishOutputValue(port.Children["OutImageHeight"], new object[] { output.Height });
		PublishOutputValue(port.Children["OutImagePixelFormat"], new object[] { Mono8PixelFormat });

		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			// 扇环输入只回填检测区域输出：原厂帮助「使用限制/运算范围」明确本模块仅支持全图运算，
			// ROI（含扇环）不参与运算。字段口径同 IMVSBinaryModu.dll FUN_18001bed0 ——
			// 圆心/外半径必填，内半径缺省 0、起始角缺省 0（归一到 ±180）、张角缺省 360。
			double innerRadius = ReadInputDouble("roiAnnulusInnerRadius", 0);
			double outerRadius = ReadInputDouble("roiAnnulusOuterRadius", 0);
			if (!(outerRadius > 0) || outerRadius <= innerRadius)
			{
				throw new InvalidOperationException(
					$"图像运算扇环 ROI 无效：内半径 {innerRadius}、外半径 {outerRadius}（roiAnnulus* 输入）");
			}
			PublishAnnulusRoi(
				ReadInputDouble("roiAnnulusCenterX", 0),
				ReadInputDouble("roiAnnulusCenterY", 0),
				innerRadius,
				outerRadius,
				NormalizeAngle(ReadInputDouble("roiAnnulusStartAngle", 0)),
				ReadInputDouble("roiAnnulusAngleExtend", 360));
			return;
		}

		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			// 矩形 ROI 输入同样只回填检测区域输出。证据：原厂 IMVSImageMathModu.dll
			// FUN_18001ca50（0x18001ca50）只读取 InputROI 的 roicenterx/roicentery/roiwidth/roiheight/roiangle
			// 五个字段（'roicenterx' 字符串 0x18002aea8 的引用点 0x18001cad0/0x18001cee0/0x18001cf12 全在该函数内），
			// 而该模块输出端只有 ROI 一组矩形结果（无复数端口），且原厂帮助明确本模块仅支持全图运算、ROI 不参与运算。
			double portWidth = ReadInputDouble("roiwidth", 0);
			double portHeight = ReadInputDouble("roiheight", 0);
			if (portWidth > 0 && portHeight > 0)
			{
				PublishDetectRoi(
					ReadInputDouble("roicenterx", 0),
					ReadInputDouble("roicentery", 0),
					portWidth,
					portHeight,
					ReadInputDouble("roiangle", 0));
				return;
			}
		}

		ResolveRoi(output.Width, output.Height, out double roiCenterX, out double roiCenterY, out double roiWidth, out double roiHeight, out double roiAngle);
		PublishDetectRoi(roiCenterX, roiCenterY, roiWidth, roiHeight, roiAngle);
	}

	/// <summary>
	/// 读参数页形状（<c>RoiType</c> 二进制条目流）：ROI 只用于回填检测区域输出，
	/// 不参与运算——原厂帮助「使用限制/运算范围」明确“该模块仅支持对图像进行全图运算，即无法指定 ROI”。
	/// 参数页仍声明 <c>ROISelection=UroBox</c>（IMVSImageMathModuAlgorithmTab.xml），故按用户所画区域回填。
	/// </summary>
	private void ResolveRoi(int width, int height, out double centerX, out double centerY, out double roiWidth, out double roiHeight, out double angle)
	{
		centerX = width / 2.0;
		centerY = height / 2.0;
		roiWidth = width;
		roiHeight = height;
		angle = 0;
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length == 0)
		{
			return;
		}
		bool sawUnsupported = false;
		foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
		{
			if (entry[0] == (byte)RoiType.ROI_TYPE_IMAGE)
			{
				return;
			}
			if (entry[0] != (byte)RoiType.ROI_TYPE_BOX)
			{
				sawUnsupported = true;
				continue;
			}
			RoiBox raw = SevRoiCodec.ToStructure<RoiBox>(entry);
			if (raw.fWidth > 0 && raw.fHeight > 0)
			{
				centerX = raw.fCenterX * width;
				centerY = raw.fCenterY * height;
				roiWidth = raw.fWidth * width;
				roiHeight = raw.fHeight * height;
				angle = raw.fAngle;
				return;
			}
		}
		if (sawUnsupported)
		{
			throw new NotSupportedException("图像运算 ROI 类型不受执行侧支持（仅矩形或全屏）");
		}
	}

	private void PublishDetectRoi(double centerX, double centerY, double roiWidth, double roiHeight, double angle)
	{
		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("图像运算缺少输出端口 ROI");
		}
		PublishOutputValue(port.Children["DetectCenterX"], new object[] { (float)centerX });
		PublishOutputValue(port.Children["DetectCenterY"], new object[] { (float)centerY });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { (float)roiWidth });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { (float)roiHeight });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { (float)angle });
	}

	/// <summary>扇环检测区域回填（ROIAnnulus 输出组）。</summary>
	private void PublishAnnulusRoi(double centerX, double centerY, double innerRadius, double outerRadius,
		double startAngleDeg, double angleExtentDeg)
	{
		SevIO port = Outputs["ROIAnnulus"];
		if (port == null)
		{
			throw new InvalidOperationException("图像运算缺少输出端口 ROIAnnulus");
		}
		PublishOutputValue(port.Children["DetectAnnulusCenterX"], new object[] { (float)centerX });
		PublishOutputValue(port.Children["DetectAnnulusCenterY"], new object[] { (float)centerY });
		PublishOutputValue(port.Children["DetectAnnulusInnerRadius"], new object[] { (float)innerRadius });
		PublishOutputValue(port.Children["DetectAnnulusOuterRadius"], new object[] { (float)outerRadius });
		PublishOutputValue(port.Children["DetectAnnulusStartAngle"], new object[] { (float)startAngleDeg });
		PublishOutputValue(port.Children["DetectAnnulusAngleExtend"], new object[] { (float)angleExtentDeg });
	}

	/// <summary>角度归一到 (-180,180]（原厂 IMVSBinaryModu.dll FUN_18001bed0 口径）。</summary>
	private static double NormalizeAngle(double angle)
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

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"图像运算缺少参数 {key}（检查 IMVSImageMathModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}
