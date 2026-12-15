using System;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ColorTransform;

/// <summary>
/// 颜色转换模块（原厂 ColorProcessing/IMVSColorTransformModu）。
///
/// 端口与参数声明沿用原厂包（IMVSColorTransformModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：RGB 图像 → 灰度（七种比例）/ HSV / HSI / YUV 指定通道 → 单通道灰度图像。
/// 参数键与原生模块一致：ColorTransformType / RGB2GrayType / ShowChannel / Rratio / Gratio / Bratio /
/// RRatioNs / GRatioNs / BRatioNs（IMVSColorTransformModuAlgorithm.xml）。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class ColorTransformModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ColorTransformModule(object param)
		: base(param, "IMVSColorTransformModu")
	{
	}

	public override void ExecuteModule()
	{
		ImageData source = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
		if (source?.ImageBuffer == null)
		{
			throw new InvalidOperationException("颜色转换未取到输入图像（InputImage.InImage）");
		}

		ColorTransformOptions options = new ColorTransformOptions
		{
			ColorTransformType = ReadInt("ColorTransformType"),
			Rgb2GrayType = ReadInt("RGB2GrayType"),
			ShowChannel = ReadInt("ShowChannel"),
			RatioR = ReadDouble("Rratio"),
			RatioG = ReadDouble("Gratio"),
			RatioB = ReadDouble("Bratio"),
			RatioNsR = ReadDouble("RRatioNs"),
			RatioNsG = ReadDouble("GRatioNs"),
			RatioNsB = ReadDouble("BRatioNs")
		};

		ImageData output = ColorTransformAlgorithm.Run(source, options);

		SevIO port = Outputs["OutImage"];
		if (port == null)
		{
			throw new InvalidOperationException("颜色转换缺少输出端口 OutImage（检查 IMVSColorTransformModu.xml 声明）");
		}
		PublishOutputValue(port, new object[] { output });
		PublishOutputValue(Outputs["OutImageWidth"], new object[] { output.Width });
		PublishOutputValue(Outputs["OutImageHeight"], new object[] { output.Height });
		PublishOutputValue(Outputs["OutImagePixelFormat"], new object[] { Mono8PixelFormat });
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"颜色转换缺少参数 {key}（检查 IMVSColorTransformModuAlgorithm.xml 声明）");
		}
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"颜色转换参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key), MidpointRounding.AwayFromZero);
	}
}
