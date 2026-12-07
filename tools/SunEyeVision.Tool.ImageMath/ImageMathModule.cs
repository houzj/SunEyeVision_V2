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
/// 原厂帮助明确「仅支持全图运算，无法指定 ROI」，故本模块不读 ROI 输入，检测区域固定为整幅图。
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
		ImageData image1 = Inputs["InImage1"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image1?.ImageBuffer == null)
		{
			throw new InvalidOperationException("图像运算未取到图像1（InputImage1.InImage1）");
		}
		ImageData image2 = Inputs["InImage2"]?.GetValue(ExecuteCount, 0) as ImageData;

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

		PublishDetectRoi(output.Width, output.Height);
	}

	private void PublishDetectRoi(int width, int height)
	{
		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("图像运算缺少输出端口 ROI");
		}
		PublishOutputValue(port.Children["DetectCenterX"], new object[] { (float)(width / 2.0) });
		PublishOutputValue(port.Children["DetectCenterY"], new object[] { (float)(height / 2.0) });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { (float)width });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { (float)height });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { 0f });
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
