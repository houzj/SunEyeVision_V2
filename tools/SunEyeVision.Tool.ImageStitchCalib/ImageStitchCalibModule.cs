using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageStitchCalib;

/// <summary>
/// 图像拼接标定模块（原厂 ImageProcessing/IMVSImgStitchCalibModu）。
///
/// 端口与参数声明沿用原厂包（IMVSImgStitchCalibModu.xml / …Algorithm.xml / …AlgorithmTab.xml / …Display.xml）。
/// 已迁移：硬拼接（StitchType=2，按 X/Y 方向裁剪后顺序拼接，带 AutoClear/AutoFill 缓冲语义）。
/// 未迁移：模型拼接（StitchType=1，依赖原厂标定板 II/I/IIV2/IV2 与特征提取模型），执行即报错，不静默降级。
/// 默认值说明：ModelOptSampleNum 取模块 Algorithm.xml:8 的 40（内核 253 的 50 是内核 AlgorithmRoot 默认，
/// 服务端建参数表取模块 Algorithm.xml 的 DefaultValue）；模型拼接未迁移，本工具不消费该参数。
///
/// 执行侧证据：原生 IMVSImgStitchCalibModu.dll（SHA256 7389b09c…）Process @0x18000e6c0：
/// FirstImageFlag=1 先清空缓冲（e6c0:97-100）；目标数按 StitchType 取 ImageNum(0x9c)/HardImageNum(0x3018)（e6c0:101-116）；
/// InputType=1 单来源逐帧入队、InputType=2 多来源一次性取 Image/Image1/…（e6c0:117-298/299-660）；
/// AutoClear=1 且缓冲已满时先清空（e6c0:118-120）；AutoFill=1 时用空白图补足（e6c0:226-255）；
/// 缓冲满后才执行拼接（e6c0:663-710）；角度 ROI 直接拒绝（c680:278-280）。
/// </summary>
public class ImageStitchCalibModule : SevModule
{
	/// <summary>原厂端口 StitchImage 的像素格式常量（0x01080001）。</summary>
	private const uint Mono8PixelFormat = 17301505u;

	private const int MinHardImageNum = 2;

	private const int MaxHardImageNum = 20;

	private const string RoiParameterPrefix = "roicenterx_ImageRoi";

	private readonly List<StitchFrame> _frames = new List<StitchFrame>();

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ImageStitchCalibModule(object param)
		: base(param, "IMVSImgStitchCalibModu")
	{
	}

	/// <summary>
	/// 原厂参数页底部「清空图像」按钮（ClearImage）把 <c>ClearImageBuffer</c> 写空字符串触发清空
	/// （托管 DoClearImage 写 <c>clearImage.SetStringValue("")</c>；原生 SetParam @0x180010fb0:462-466 调用清空）。
	/// </summary>
	protected override void OnParamChanged(string key, string value)
	{
		if (key == "ClearImageBuffer")
		{
			_frames.Clear();
		}
		base.OnParamChanged(key, value);
	}

	public override void ExecuteModule()
	{
		int stitchType = ReadInt("StitchType");
		if (stitchType == 1)
		{
			throw new NotSupportedException(
				"图像拼接的模型拼接（StitchType=模型拼接）尚未迁移：原厂依赖标定板（II/I/IIV2/IV2）训练模型与特征提取协议，本方暂无对应板参数");
		}
		if (stitchType != 2)
		{
			throw new InvalidOperationException($"图像拼接 StitchType 取值非法：{stitchType}（原厂枚举 1=模型拼接、2=硬拼接）");
		}

		int hardImageNum = ReadInt("HardImageNum");
		if (hardImageNum < MinHardImageNum || hardImageNum > MaxHardImageNum)
		{
			throw new InvalidOperationException(
				$"图像拼接硬拼接数目取值非法：{hardImageNum}（原厂 IMVSImgStitchCalibModuAlgorithmTab.xml MinValue=2、MaxValue=20）");
		}
		int direction = ReadInt("StitchDirection");
		int inputType = ReadInt("InputType");
		bool autoClear = ReadBool("AutoClear");
		bool autoFill = ReadBool("AutoFill");

		if (ReadFirstImageFlag() == 1)
		{
			_frames.Clear();
		}

		if (inputType == 1)
		{
			CollectSingleSource(autoClear, autoFill, hardImageNum);
		}
		else if (inputType == 2)
		{
			CollectMultipleSource(hardImageNum);
		}
		else
		{
			throw new InvalidOperationException($"图像拼接 InputType 取值非法：{inputType}（原厂枚举 1=单来源、2=多来源）");
		}

		PublishInt("CurNum", Math.Min(_frames.Count, hardImageNum));
		PublishInt("TotalNum", hardImageNum);

		if (_frames.Count < hardImageNum)
		{
			// 原厂未凑满目标数时不执行拼接（e6c0:663 判 iVar11 <= CurNum），只保留缓冲与状态。
			return;
		}

		ImageData stitched = ImageStitchAlgorithm.Stitch(_frames, direction);
		PublishImage(stitched);
	}

	/// <summary>
	/// 单来源：每执行一次取一张图入队；AutoClear 且缓冲已满时先清空；AutoFill 时空白图补足到目标数-1
	/// （原厂 e6c0:118-120、226-255）。
	/// </summary>
	private void CollectSingleSource(bool autoClear, bool autoFill, int hardImageNum)
	{
		ImageData image = ReadInputImage("InputImage0");
		if (autoClear && _frames.Count >= hardImageNum)
		{
			_frames.Clear();
		}

		_frames.Add(BuildFrame(image, _frames.Count));
		if (autoFill)
		{
			int blankCount = hardImageNum - _frames.Count - 1;
			for (int i = 0; i < blankCount; i++)
			{
				_frames.Add(BuildBlankFrame(image, _frames.Count));
			}
		}
		if (_frames.Count > hardImageNum)
		{
			_frames.RemoveAt(0);
		}
	}

	/// <summary>多来源：一次取满目标数（原厂 e6c0:299-660 取 Image/Image1/…，即端口 InputImage0/InputImage1/…）。</summary>
	private void CollectMultipleSource(int hardImageNum)
	{
		_frames.Clear();
		for (int i = 0; i < hardImageNum; i++)
		{
			ImageData image = ReadInputImage("InputImage" + i);
			_frames.Add(BuildFrame(image, i));
		}
	}

	private StitchFrame BuildFrame(ImageData image, int index)
	{
		StitchFrame frame = new StitchFrame { Image = image };
		if (TryGetParam(RoiParameterPrefix + index, out string centerX))
		{
			frame.HasRoi = true;
			frame.CenterX = ParseDouble(centerX, RoiParameterPrefix + index);
			frame.CenterY = ParseDouble(ReadParam("roicentery_ImageRoi" + index), "roicentery_ImageRoi" + index);
			frame.Width = ParseDouble(ReadParam("roiwidth_ImageRoi" + index), "roiwidth_ImageRoi" + index);
			frame.Height = ParseDouble(ReadParam("roiheight_ImageRoi" + index), "roiheight_ImageRoi" + index);
			frame.AngleDeg = ParseDouble(ReadParam("roiangle_ImageRoi" + index), "roiangle_ImageRoi" + index);
		}
		return frame;
	}

	/// <summary>AutoFill 的空白帧：与原图同尺寸同格式，像素全 0（原厂 e6c0:247 memset 0）。</summary>
	private static StitchFrame BuildBlankFrame(ImageData template, int index)
	{
		return new StitchFrame
		{
			Image = new ImageData
			{
				Width = template.Width,
				Height = template.Height,
				ImageBuffer = new byte[template.ImageBuffer.Length],
				Size = template.ImageBuffer.Length,
				PixelFormat = template.PixelFormat,
				DetailedPixelFormat = template.DetailedPixelFormat
			}
		};
	}

	/// <summary>取输入图像（组合端口的 Image 子项）；未连接即报错，不返回空图。</summary>
	private ImageData ReadInputImage(string portName)
	{
		SevIO port = Inputs[portName];
		SevIO imageItem = port?.Children["Image"];
		if (imageItem == null)
		{
			throw new InvalidOperationException($"图像拼接缺少输入端口 {portName}.Image（检查 IMVSImgStitchCalibModu.xml 声明与参数页动态端口）");
		}
		ImageData image = ReadInputImageValue(portName, "Image", "ImageWidth", "ImageHeight", "ImagePixelFormat");
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException($"图像拼接输入 {portName}.Image 本次执行无值（先连好图像源或检查上游输出）");
		}
		return image;
	}

	/// <summary>FirstImageFlag 输入（原厂 Filter，int）；未连接按 0 处理（原生 VM_M_GetInt 缺省 0）。</summary>
	private int ReadFirstImageFlag()
	{
		SevIO port = Inputs["FirstImageFlag"];
		object value = port?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return 0;
		}
		return (int)Math.Round(Convert.ToDouble(value, CultureInfo.InvariantCulture));
	}

	private void PublishImage(ImageData image)
	{
		SevIO port = Outputs["StitchImageComb"];
		if (port == null)
		{
			throw new InvalidOperationException("图像拼接缺少输出端口 StitchImageComb");
		}
		PublishOutputValue(port.Children["StitchImage"], new object[] { image });
		PublishOutputValue(port.Children["StitchImageWidth"], new object[] { image.Width });
		PublishOutputValue(port.Children["StitchImageHeight"], new object[] { image.Height });
		PublishOutputValue(port.Children["StitchImagePixelFormat"], new object[] { Mono8PixelFormat });
	}

	private void PublishInt(string portName, int value)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"图像拼接缺少输出端口 {portName}");
		}
		PublishOutputValue(port, new object[] { value });
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ParseDouble(ReadParam(key), key));
	}

	private bool ReadBool(string key)
	{
		string text = ReadParam(key);
		if (bool.TryParse(text, out bool value))
		{
			return value;
		}
		throw new InvalidOperationException($"图像拼接参数 {key} 取值无法解析为布尔：{text}");
	}

	private string ReadParam(string key)
	{
		if (!TryGetParam(key, out string value) || string.IsNullOrWhiteSpace(value))
		{
			throw new InvalidOperationException($"图像拼接缺少参数 {key}（检查 IMVSImgStitchCalibModuAlgorithm.xml 声明）");
		}
		return value.Trim();
	}

	private static double ParseDouble(string text, string key)
	{
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"图像拼接参数 {key} 取值无法解析为数值：{text}");
		}
		return value;
	}
}
