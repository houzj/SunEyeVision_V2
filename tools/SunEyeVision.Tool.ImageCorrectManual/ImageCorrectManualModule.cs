using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageCorrectManual;

/// <summary>
/// 图像矫正/手动畸变校正模块（原厂 ImageProcessing/IMVSImageCorrectManualModu）。
///
/// 端口与参数沿用原厂声明包。执行链：读输入图像 → 解析 WarpPara/ZoomPara → 径向畸变+缩放映射
/// → 输出同尺寸 MONO8 图像组合。
/// 注意：包目录名与 dll 名是 IMVSImageCorrectManualModu（ModulePathGenerate 按目录名加载 <目录名>Cs.dll），
/// 主 XML 里的 ModuleName 值为 IMVSImageUndoDistortModu（IMVSImageCorrectManualModu.xml:9-10），
/// 那只是原厂内部基础参数值，不参与本仓加载；声明包保持原样不动。
/// </summary>
public class ImageCorrectManualModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ImageCorrectManualModule(object param)
		: base(param, "IMVSImageCorrectManualModu")
	{
	}

	public override void ExecuteModule()
	{
		ImageData source = ReadInputImage();
		int warpPara = ParseInt("WarpPara");
		int zoomPara = ParseInt("ZoomPara");

		long started = Stopwatch.GetTimestamp();
		using (HObject warped = ImageCorrectManualAlgorithm.Run(source, warpPara, zoomPara))
		{
			double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;
			ImageData output = ToImageData(warped);
			PublishResult(output, runTime);
		}
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（同 ColorSegmentModule.ReadInputImage 的还原口径）。
	/// </summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"图像矫正缺少输入端口 InputImage（检查 IMVSImageCorrectManualModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"图像矫正缺少输入端口 InputImage/InImage（检查 IMVSImageCorrectManualModu.xml 声明）");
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
					$"图像矫正未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"图像矫正未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private static ImageData ToImageData(HObject image)
	{
		HOperatorSet.GetImageSize(image, out HTuple width, out HTuple height);
		HOperatorSet.GetImagePointer1(image, out HTuple pointer, out HTuple type, out HTuple w, out HTuple h);
		int pixelCount = width.I * height.I;
		byte[] buffer = new byte[pixelCount];
		Marshal.Copy(new IntPtr(pointer.L), buffer, 0, pixelCount);
		return new ImageData
		{
			ImageBuffer = buffer,
			Size = buffer.Length,
			Width = width.I,
			Height = height.I,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = ImageCorrectManualAlgorithm.Mono8PixelFormat
		};
	}

	private void PublishResult(ImageData output, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂 1=OK、0=NG；成功产出图像即 1（帮助页 GUID-C98C44BE-…html:147-152）。
		ReportedResultOk = true;

		SevIO imagePort = RequireOutput("OutImageComb");
		PublishOutputValue(imagePort.Children["OutImage"], new object[] { output });
		PublishOutputValue(imagePort.Children["OutImageWidth"], new object[] { output.Width });
		PublishOutputValue(imagePort.Children["OutImageHeight"], new object[] { output.Height });
		PublishOutputValue(imagePort.Children["OutImagePixelFormat"], new object[] { (int)ImageCorrectManualAlgorithm.Mono8PixelFormat });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"图像矫正缺少输出端口 {portName}（检查 IMVSImageCorrectManualModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"图像矫正缺少参数 {key}（检查 IMVSImageCorrectManualModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"图像矫正参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
