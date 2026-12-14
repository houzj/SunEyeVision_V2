using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageCorrectCalib;

/// <summary>
/// 畸变校正模块（原厂 ImageProcessing/IMVSImageCorrectCalibModu）。
///
/// 端口来自 modules/ImageProcessing/IMVSImageCorrectCalibModu/IMVSImageCorrectCalibModu.xml（逐字复制）：
///   输入 InputImage/InImage(+宽/高/格式)、RefreshSignal；
///   输出 ModuRunTime、ModuStatus、OutImageComb/OutImage(+宽/高/格式)。
/// 参数来自同包 AlgorithmTab.xml / Algorithm.xml：CalibPath、CorrectModel。
/// 执行链：读输入图像 → 取 warp 矩阵（二进制参数优先，其次按 CalibPath 读标定文件）→ 校正 → 发布结果。
/// 采图层不自研：图像由 MVS 适配层（本仓 IndustrialCameraAdapter）经 InputImage 端口喂入。
/// </summary>
public class ImageCorrectCalibModule : SevModule
{
	/// <summary>19 元 warp 矩阵的二进制参数键（本仓承载，对应原厂 Get/SetWarpMatrix）。</summary>
	private const string WarpMatrixKey = "WarpMatrix19";

	/// <summary>原厂导入的标定文件原始字节（.iccal，不透明承载）。</summary>
	private const string CalibFileKey = "CalibFileBytes";

	public ImageCorrectCalibModule(object param)
		: base(param, "IMVSImageCorrectCalibModu")
	{
	}

	public override void ExecuteModule()
	{
		ImageData source = ReadInputImage();
		CorrectModelEnum model = ReadCorrectModel();
		ImageCorrectWarpMatrix warp = ReadWarpMatrix();
		_ = Convert.ToInt32(ReadRefreshSignal(), CultureInfo.InvariantCulture);

		long started = Stopwatch.GetTimestamp();
		ImageCorrectCalibResult result = ImageCorrectCalibAlgorithm.Run(source, warp, model);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;
		PublishResult(result, runTime);
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"畸变校正缺少输入端口 InputImage（检查 IMVSImageCorrectCalibModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"畸变校正缺少输入端口 InputImage/InImage（检查 IMVSImageCorrectCalibModu.xml 声明）");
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
					$"畸变校正未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，尺寸={width}x{height}");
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
			$"畸变校正未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private string ReadRefreshSignal()
	{
		object value = Inputs["RefreshSignal"]?.GetValue(ExecuteCount, 0);
		return value == null ? string.Empty : Convert.ToString(value, CultureInfo.InvariantCulture);
	}

	private CorrectModelEnum ReadCorrectModel()
	{
		if (TryGetParam("CorrectModel", out string text)
			&& int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			if (value == (int)CorrectModelEnum.CorrectModelLinear
				|| value == (int)CorrectModelEnum.CorrectModelRadial
				|| value == (int)CorrectModelEnum.CorrectModelPersRadial)
			{
				return (CorrectModelEnum)value;
			}
		}
		return CorrectModelEnum.CorrectModelLinear; // Algorithm.xml:4 DefaultValue=1
	}

	/// <summary>
	/// 取 warp 矩阵：优先二进制参数 WarpMatrix19（SetWarpMatrix 口径）；
	/// 其次按 CalibPath 指向的标定文件字节（ImportCalibFile 口径，本仓把文件字节按 19 float 解释）；
	/// 都不存在时返回空矩阵，由算法层拒绝执行。
	/// </summary>
	private ImageCorrectWarpMatrix ReadWarpMatrix()
	{
		if (TryGetBinaryParam(WarpMatrixKey, out byte[] bytes) && bytes != null && bytes.Length >= ImageCorrectWarpMatrix.ElementCount * 4)
		{
			return ImageCorrectWarpMatrix.FromBytes(bytes);
		}
		string path = TryGetParam("CalibPath", out string p) ? p : string.Empty;
		if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
		{
			byte[] fileBytes = File.ReadAllBytes(path);
			SetBinaryParamValue(CalibFileKey, fileBytes);
			return ImageCorrectWarpMatrix.FromBytes(fileBytes);
		}
		return new ImageCorrectWarpMatrix();
	}

	private void PublishResult(ImageCorrectCalibResult result, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		PublishOutputValue(RequireOutput("ModuStatus"), new object[] { result.ModuStatus });
		ReportedResultOk = result.ModuStatus == 1;

		SevIO imagePort = RequireOutput("OutImageComb");
		ImageData output = new ImageData
		{
			ImageBuffer = result.OutputImage,
			Size = result.OutputImage.Length,
			Width = result.OutputWidth,
			Height = result.OutputHeight,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = result.OutputPixelFormat
		};
		PublishOutputValue(imagePort.Children["OutImage"], new object[] { output });
		PublishOutputValue(imagePort.Children["OutImageWidth"], new object[] { result.OutputWidth });
		PublishOutputValue(imagePort.Children["OutImageHeight"], new object[] { result.OutputHeight });
		PublishOutputValue(imagePort.Children["OutImagePixelFormat"], new object[] { (int)result.OutputPixelFormat });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"畸变校正缺少输出端口 {portName}（检查 IMVSImageCorrectCalibModu.xml 声明）");
	}
}
