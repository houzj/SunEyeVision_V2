using System;
using System.Globalization;
using System.Windows.Media;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.MultiImageFusion;

/// <summary>
/// 多图融合模块（原厂 ImageProcessing/IMVSMultiImageFusionModu）。
///
/// 端口与参数声明沿用原厂包（IMVSMultiImageFusionModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：3~8 路不同光照角度/亮度的灰度图 + 每路分布角/照射角 → 光度立体融合 →
/// 反射图像（Albedo）+ 阴影图像（Shading）+ 检测区域。
/// 参数键与原生模块一致：ResultType / KernelSize / EnhanceEnable / Brightness / ContrastCoef /
/// DirEnhanceType / DirEnhanceLevel / HalationRemoveLevel。
/// 原厂限制（帮助页 GUID-0C25D7F2）：只支持灰度图，输入 3 至 8 幅，超出直接报错，不静默裁剪。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class MultiImageFusionModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public MultiImageFusionModule(object param)
		: base(param, "IMVSMultiImageFusionModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c> 二进制，参数不存在时 ROISelecter 读失败
	/// 并置 GetParamErro，界面上就是黄框（ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True、ROISelection=UroBox（IMVSMultiImageFusionModuAlgorithmTab.xml），
	/// 默认写全屏头 [1][0]，与已验证工具同口径。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full UroBox");
		if (roi.TryReadRoiBinary() == null)
		{
			roi.SetDefaultRoi();
		}
	}

	public override void ExecuteModule()
	{
		int count = ReadImageCount();
		if (count < 3 || count > 8)
		{
			throw new InvalidOperationException($"多图融合需要 3 至 8 幅图像（帮助页使用限制），实际 {count} 幅");
		}

		byte[][] images = new byte[count][];
		double[] distribution = new double[count];
		double[] irradiation = new double[count];
		ImageData first = null;
		for (int i = 0; i < count; i++)
		{
			string prefix = "InImage" + i.ToString(CultureInfo.InvariantCulture);
			ImageData image = ReadInputImageValue("InputImage",
				prefix + "Image", prefix + "Width", prefix + "Height", prefix + "PixelFormat");
			if (image?.ImageBuffer == null)
			{
				throw new InvalidOperationException($"多图融合未取到第 {i} 幅输入图像（InputImage.{prefix}Image）");
			}
			if (image.DetailedPixelFormat != Mono8PixelFormat)
			{
				throw new NotSupportedException($"多图融合只支持灰度图（第 {i} 幅像素格式 {image.DetailedPixelFormat}）");
			}
			if (first == null)
			{
				first = image;
			}
			else if (image.Width != first.Width || image.Height != first.Height)
			{
				throw new InvalidOperationException($"多图融合的输入图像尺寸不一致：{first.Width}×{first.Height} 与 {image.Width}×{image.Height}");
			}
			images[i] = image.ImageBuffer;
			distribution[i] = ReadChildDouble("InputImage", prefix + "Distribution");
			irradiation[i] = ReadChildDouble("InputImage", prefix + "Irradiation");
		}

		FusionOptions options = new FusionOptions
		{
			ResultType = ReadInt("ResultType"),
			KernelSize = ReadInt("KernelSize"),
			EnhanceEnable = ReadBool("EnhanceEnable"),
			BackgroundBrightness = ReadInt("Brightness"),
			ContrastCoef = ReadInt("ContrastCoef"),
			DirEnhanceType = ReadInt("DirEnhanceType"),
			DirEnhanceLevel = ReadInt("DirEnhanceLevel"),
			HalationRemoveLevel = ReadInt("HalationRemoveLevel")
		};

		int width = first.Width;
		int height = first.Height;
		FusionResult result = MultiImageFusionAlgorithm.Run(width, height, images, distribution, irradiation, options);

		ResolveRoi(width, height, out double roiCenterX, out double roiCenterY, out double roiWidth, out double roiHeight, out double roiAngle);

		PublishOutputValue(Outputs["ImageNum"], new object[] { result.ImageCount });
		PublishOutputValue(Outputs["ImageWidth"], new object[] { width });
		PublishOutputValue(Outputs["ImageHeight"], new object[] { height });
		if (result.Albedo != null)
		{
			PublishImage("AlbedoImageCom", "AlbedoImage", width, height, result.Albedo);
		}
		if (result.Shading != null)
		{
			PublishImage("ShadingImageCom", "ShadingImage", width, height, result.Shading);
		}
		PublishDetectRoi(roiCenterX, roiCenterY, roiWidth, roiHeight, roiAngle);
	}

	private int ReadImageCount()
	{
		object value = Inputs["InputImage"]?.Children["ImageCount"]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException("多图融合未取到图像数（InputImage.ImageCount），请检查前序多图采集/图像源");
		}
		return Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private void PublishImage(string portName, string childName, int width, int height, byte[] buffer)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"多图融合缺少输出端口 {portName}");
		}
		ImageData image = new ImageData
		{
			Width = width,
			Height = height,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
		PublishOutputValue(port.Children[childName], new object[] { image });
		PublishOutputValue(port.Children[childName + "Width"], new object[] { width });
		PublishOutputValue(port.Children[childName + "Height"], new object[] { height });
		PublishOutputValue(port.Children[childName + "PixelFormat"], new object[] { Mono8PixelFormat });
	}

	/// <summary>
	/// 检测区域取值顺序：已连接的 ROI 输入端口 → 参数页所画形状（<c>RoiType</c> 二进制）→ 整幅图。
	/// 参数页声明 <c>ROISelection=UroBox</c>（IMVSMultiImageFusionModuAlgorithmTab.xml），UroBox 不支持旋转，故角度取 0。
	/// </summary>
	private void ResolveRoi(int width, int height, out double centerX, out double centerY, out double roiWidth, out double roiHeight, out double angle)
	{
		if (IsConnected("roiwidth"))
		{
			centerX = ReadInputDouble("roicenterx");
			centerY = ReadInputDouble("roicentery");
			roiWidth = ReadInputDouble("roiwidth");
			roiHeight = ReadInputDouble("roiheight");
			angle = Inputs["roiangle"]?.GetValue(ExecuteCount, 0) == null ? 0 : ReadInputDouble("roiangle");
			return;
		}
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
				return;
			}
		}
		if (sawUnsupported)
		{
			throw new NotSupportedException("多图融合 ROI 类型不受执行侧支持（仅矩形或全屏）");
		}
	}

	private void PublishDetectRoi(double centerX, double centerY, double roiWidth, double roiHeight, double angle)
	{
		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("多图融合缺少输出端口 ROI");
		}
		PublishOutputValue(port.Children["DetectCenterX"], new object[] { (float)centerX });
		PublishOutputValue(port.Children["DetectCenterY"], new object[] { (float)centerY });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { (float)roiWidth });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { (float)roiHeight });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { (float)angle });
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	private double ReadChildDouble(string portName, string childName)
	{
		object value = Inputs[portName]?.Children[childName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"多图融合未取到光照角度 {childName}（InputImage.{childName}），请检查前序多图采集输出");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private double ReadInputDouble(string portName)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"多图融合 ROI 输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private string ReadParam(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"多图融合缺少参数 {key}（检查 IMVSMultiImageFusionModuAlgorithm.xml 声明）");
		}
		return text;
	}

	private bool ReadBool(string key)
	{
		return bool.Parse(ReadParam(key));
	}

	private double ReadDouble(string key)
	{
		return double.Parse(ReadParam(key), CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}
