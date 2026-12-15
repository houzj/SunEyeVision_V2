using System;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.FrameMean;

/// <summary>
/// 帧平均模块（原厂 ImageProcessing/IMVSFrameMeanModu）。
///
/// 端口与参数声明沿用原厂包（IMVSFrameMeanModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入图像 → 按 ProcStep 命令累加/跳过/清空 → 输出均值图像 + 已统计图像数 + 检测区域。
/// ProcStep 存储格式与原厂控件一致：<c>命令*已统计数*是否均值</c>（见 FrameMeanAlgorithm 注释）。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class FrameMeanModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	private readonly FrameMeanAccumulator _accumulator = new FrameMeanAccumulator();

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public FrameMeanModule(object param)
		: base(param, "IMVSFrameMeanModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c> 二进制，参数不存在时 ROISelecter 读失败
	/// 并置 GetParamErro，界面上就是黄框（ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True、ROISelection 未声明（IMVSFrameMeanModuAlgorithmTab.xml），
	/// 默认写全屏头 [1][0]，与已验证工具同口径。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full");
		if (roi.TryReadRoiBinary() == null)
		{
			roi.SetDefaultRoi();
		}
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("帧平均未取到输入图像（InputImage.InImage）");
		}
		if (image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"帧平均只支持 Mono8 输出（输入像素格式 {image.DetailedPixelFormat}）");
		}

		int command = ReadCommand();
		ImageData output;
		int flag;
		switch (command)
		{
			case 1:
				output = _accumulator.Add(image);
				flag = 1;
				break;
			case 2:
				output = _accumulator.Current(image.Width, image.Height);
				flag = 0;
				break;
			case 3:
				output = _accumulator.Clear(image.Width, image.Height);
				flag = 0;
				break;
			default:
				throw new NotSupportedException($"帧平均命令 {command} 不受支持（原厂取值 1/2/3）");
		}

		WriteBackParam(command, _accumulator.Count, flag);
		PublishImage(output);
		PublishOutputValue(Outputs["ImgCount"], new object[] { _accumulator.Count });
		PublishDetectRoi(image.Width, image.Height);
	}

	/// <summary>ProcStep 形如 <c>1*3*1</c>；只有第一段是命令，计数与标志由模块回写。</summary>
	private int ReadCommand()
	{
		string text = Params["ProcStep"];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException("帧平均缺少参数 ProcStep（检查 IMVSFrameMeanModuAlgorithm.xml 声明）");
		}
		string head = text.Split('*')[0];
		return (int)Math.Round(double.Parse(head, CultureInfo.InvariantCulture));
	}

	private void WriteBackParam(int command, int count, int flag)
	{
		Params["ProcStep"] = $"{command}*{count}*{flag}";
	}

	private void PublishImage(ImageData image)
	{
		SevIO port = Outputs["OutputImage"];
		if (port == null)
		{
			throw new InvalidOperationException("帧平均缺少输出端口 OutputImage");
		}
		PublishOutputValue(port.Children["OutImage"], new object[] { image });
		PublishOutputValue(port.Children["OutImageWidth"], new object[] { image.Width });
		PublishOutputValue(port.Children["OutImageHeight"], new object[] { image.Height });
		PublishOutputValue(port.Children["OutImagePixelFormat"], new object[] { Mono8PixelFormat });
	}

	private void PublishDetectRoi(int width, int height)
	{
		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("帧平均缺少输出端口 ROI");
		}
		PublishOutputValue(port.Children["DetectCenterX"], new object[] { (float)(width / 2.0) });
		PublishOutputValue(port.Children["DetectCenterY"], new object[] { (float)(height / 2.0) });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { (float)width });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { (float)height });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { 0f });
	}
}
