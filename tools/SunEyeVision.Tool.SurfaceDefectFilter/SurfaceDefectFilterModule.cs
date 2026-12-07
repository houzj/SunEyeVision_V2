using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Media;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.SurfaceDefectFilter;

/// <summary>
/// 表面缺陷滤波模块（原厂 DefectDetection/IMVSSurfaceDefectFilterModu）。
///
/// 端口与参数声明沿用原厂包（IMVSSurfaceDefectFilterModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：灰度图 → 按核数量生成 0~180° 方向核 → 各方向滤波 → 按模式/权重融合 → 滤波响应图 + 检测区域。
/// 参数键与原生模块一致：FilterMode / kerWidth / kerHeight / kerNum / sigma / offset / Weight0..Weight5。
/// 未迁移输入（输入掩膜、屏蔽多边形、位置修正）连接即报错，不静默忽略。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class SurfaceDefectFilterModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public SurfaceDefectFilterModule(object param)
		: base(param, "IMVSSurfaceDefectFilterModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c>、屏蔽区读 <c>ExternRoiType</c> 的二进制，
	/// 参数不存在时 ROISelecter 读失败并置 GetParamErro，界面上就是黄框
	/// （ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True（IMVSSurfaceDefectFilterModuAlgorithmTab.xml），默认写全屏头 [1][0]，
	/// 与已验证工具（CircleFind/ImageBinarization/PixelCountVA/ContourMatch）同口径。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI 与屏蔽区。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full Box Polygon");
		if (roi.TryReadRoiBinary() == null)
		{
			roi.SetDefaultRoi();
		}
		RoiManager blind = new RoiManager(param, "ExternRoiType", "Polygon");
		if (blind.TryReadRoiBinary() == null)
		{
			// [0][0]：ROIType.Avoid + 条目数 0，表示「未绘制屏蔽区」。
			WriteBinaryParam(param, "ExternRoiType", new byte[2]);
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
		EnsureUnsupportedInputsAbsent();

		ImageData image = Inputs["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("表面缺陷滤波未取到输入图像（InputImage.InImage）");
		}
		if (image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"表面缺陷滤波只支持灰度图（输入像素格式 {image.DetailedPixelFormat}）");
		}

		SurfaceDefectOptions options = new SurfaceDefectOptions
		{
			FilterMode = ReadInt("FilterMode"),
			KernelWidth = ReadInt("kerWidth"),
			KernelHeight = ReadInt("kerHeight"),
			KernelNumber = ReadInt("kerNum"),
			Sigma = ReadInt("sigma"),
			Offset = ReadInt("offset"),
			DirectionWeights = new[]
			{
				ReadDouble("Weight0"),
				ReadDouble("Weight1"),
				ReadDouble("Weight2"),
				ReadDouble("Weight3"),
				ReadDouble("Weight4"),
				ReadDouble("Weight5")
			}
		};

		byte[] output = SurfaceDefectFilterAlgorithm.Run(image.ImageBuffer, image.Width, image.Height, options, out _);

		SevIO port = Outputs["OutputImage"];
		if (port == null)
		{
			throw new InvalidOperationException("表面缺陷滤波缺少输出端口 OutputImage");
		}
		ImageData outputImage = new ImageData
		{
			Width = image.Width,
			Height = image.Height,
			ImageBuffer = output,
			Size = output.Length,
			PixelFormat = PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
		PublishOutputValue(port.Children["OutImage"], new object[] { outputImage });
		PublishOutputValue(port.Children["OutImageWidth"], new object[] { image.Width });
		PublishOutputValue(port.Children["OutImageHeight"], new object[] { image.Height });
		PublishOutputValue(port.Children["OutImagePixelFormat"], new object[] { Mono8PixelFormat });
		PublishDetectRoi(image.Width, image.Height);
	}

	private void EnsureUnsupportedInputsAbsent()
	{
		if (IsConnected("InMask"))
		{
			throw new NotSupportedException("表面缺陷滤波输入掩膜（InputMask）尚未迁移");
		}
		string blind = Inputs["InputBlindPolygonString"]?.GetValue(ExecuteCount, 0) as string;
		if (!string.IsNullOrWhiteSpace(blind))
		{
			throw new NotSupportedException("表面缺陷滤波屏蔽多边形尚未迁移（InputBlindPolygonString）");
		}
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("表面缺陷滤波位置修正（夹具）尚未迁移（Fixture* 输入）");
		}
	}

	private void PublishDetectRoi(int width, int height)
	{
		double centerX = width / 2.0;
		double centerY = height / 2.0;
		double roiWidth = width;
		double roiHeight = height;
		double angle = 0;
		if (IsConnected("roiwidth"))
		{
			centerX = ReadInputDouble("roicenterx");
			centerY = ReadInputDouble("roicentery");
			roiWidth = ReadInputDouble("roiwidth");
			roiHeight = ReadInputDouble("roiheight");
			if (Inputs["roiangle"]?.GetValue(ExecuteCount, 0) != null)
			{
				angle = ReadInputDouble("roiangle");
			}
		}

		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("表面缺陷滤波缺少输出端口 ROI");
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

	private double ReadInputDouble(string portName)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"表面缺陷滤波 ROI 输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"表面缺陷滤波缺少参数 {key}（检查 IMVSSurfaceDefectFilterModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}
