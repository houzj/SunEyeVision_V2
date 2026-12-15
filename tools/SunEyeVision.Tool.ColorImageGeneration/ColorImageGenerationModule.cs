using System;
using System.Globalization;
using System.Windows.Media;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ColorImageGeneration;

/// <summary>
/// 彩图生成模块（原厂 ColorProcessing/IMVSColorImageGenerationModu）。
///
/// 端口与参数声明沿用原厂包（IMVSColorImageGenerationModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：R/G/B 三张灰度图 → 合成彩色图（RGB P3 平面排布 / RGB C3 交错排布）。
/// 参数键与原生模块一致：ImageFormat（200 = RGB P3，201 = RGB C3）。
/// 原厂要求三张图除灰度值外完全一致（同被测物、同位置）；尺寸不一致直接报错，不静默缩放。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class ColorImageGenerationModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ColorImageGenerationModule(object param)
		: base(param, "IMVSColorImageGenerationModu")
	{
	}

	public override void ExecuteModule()
	{
		ImageData red = ReadImage("InImage");
		ImageData green = ReadImage("InImage1");
		ImageData blue = ReadImage("InImage2");
		EnsureSameSize(red, green, "InImage1");
		EnsureSameSize(red, blue, "InImage2");

		int imageFormat = ReadInt("ImageFormat");
		byte[] buffer = ColorImageGenerationAlgorithm.Run(red.ImageBuffer, green.ImageBuffer, blue.ImageBuffer, red.Width, red.Height, imageFormat, out uint detailedPixelFormat);

		SevIO port = Outputs["OutputImage"];
		if (port == null)
		{
			throw new InvalidOperationException("彩图生成缺少输出端口 OutputImage");
		}
		ImageData output = new ImageData
		{
			Width = red.Width,
			Height = red.Height,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = PixelFormats.Rgb24,
			DetailedPixelFormat = detailedPixelFormat
		};
		PublishOutputValue(port.Children["OutImage"], new object[] { output });
		PublishOutputValue(port.Children["OutImageWidth"], new object[] { red.Width });
		PublishOutputValue(port.Children["OutImageHeight"], new object[] { red.Height });
		PublishOutputValue(port.Children["OutImagePixelFormat"], new object[] { detailedPixelFormat });
	}

	private ImageData ReadImage(string portName)
	{
		string suffix = portName == "InImage" ? string.Empty : portName.Substring("InImage".Length);
		ImageData image = ReadInputImageValue(null, portName,
			"InImageWidth" + suffix, "InImageHeight" + suffix, "InImagePixelFormat" + suffix);
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException($"彩图生成未取到输入图像（{portName}）");
		}
		if (image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"彩图生成只接受灰度图（{portName} 像素格式 {image.DetailedPixelFormat}）");
		}
		return image;
	}

	private static void EnsureSameSize(ImageData reference, ImageData image, string portName)
	{
		if (image.Width != reference.Width || image.Height != reference.Height)
		{
			throw new InvalidOperationException($"彩图生成三张输入图像尺寸不一致：{reference.Width}×{reference.Height} 与 {portName} {image.Width}×{image.Height}");
		}
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"彩图生成缺少参数 {key}（检查 IMVSColorImageGenerationModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}
