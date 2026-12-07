using System;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageEnhance;

/// <summary>
/// 图像增强模块（原厂 ImageProcessing/IMVSImageEnhanceModu）。
///
/// 端口与参数声明沿用原厂包（IMVSImageEnhanceModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入图像 → 锐化/对比度/Gamma/亮度校正 → 输出图像 + 输出掩膜 + 检测区域。
/// 参数键与原生 dll 字符串一致：EnhanceType / SharpenStrength / SharpenKernelSize /
/// ContrastFactor / GammaVal / BrightGain / BrightOffset。
/// 未迁移输入（输入掩膜、扇环 ROI、屏蔽多边形、位置修正）连接即报错，不静默忽略。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class ImageEnhanceModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ImageEnhanceModule(object param)
		: base(param, "IMVSImageEnhanceModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c>、屏蔽区读 <c>ExternRoiType</c> 的二进制，
	/// 参数不存在时 ROISelecter 读失败并置 GetParamErro，界面上就是黄框
	/// （ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True（IMVSImageEnhanceModuAlgorithmTab.xml），默认写全屏头 [1][0]，
	/// 与已验证工具（CircleFind/ImageBinarization/PixelCountVA/ContourMatch）同口径。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI 与屏蔽区。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full Box SectorRing Polygon");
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
			throw new InvalidOperationException("图像增强未取到输入图像（InputImage.InImage）");
		}

		EnhanceOptions options = new EnhanceOptions
		{
			EnhanceType = ReadInt("EnhanceType"),
			SharpenStrength = ReadInt("SharpenStrength"),
			SharpenKernelSize = ReadInt("SharpenKernelSize"),
			ContrastFactor = ReadInt("ContrastFactor"),
			Gamma = ReadDouble("GammaVal"),
			BrightGain = ReadInt("BrightGain"),
			BrightOffset = ReadInt("BrightOffset")
		};
		RoiRect roi = ReadRoi(image);

		ImageData output = ImageEnhanceAlgorithm.Run(image, options);
		ImageData mask = BuildMask(image.Width, image.Height, roi);

		PublishImage("OutputImage", "OutImage", output);
		PublishImage("OutputMask", "OutMask", mask);
		PublishDetectRoi(roi);
	}

	private void EnsureUnsupportedInputsAbsent()
	{
		if (IsConnected("InMask"))
		{
			throw new NotSupportedException("图像增强输入掩膜（InputMask）尚未迁移");
		}
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			throw new NotSupportedException("图像增强扇环 ROI（InputROIAnnulus）尚未迁移");
		}
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("图像增强位置修正（夹具）尚未迁移（Fixture* 输入）");
		}
		string blind = Inputs["InputBlindPolygonString"]?.GetValue(ExecuteCount, 0) as string;
		if (!string.IsNullOrWhiteSpace(blind))
		{
			throw new NotSupportedException("图像增强屏蔽多边形尚未迁移（InputBlindPolygonString）");
		}
	}

	private RoiRect ReadRoi(ImageData image)
	{
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			return new RoiRect(
				ReadInputDouble("roicenterx"),
				ReadInputDouble("roicentery"),
				ReadInputDouble("roiwidth"),
				ReadInputDouble("roiheight"),
				ReadInputDouble("roiangle"));
		}
		if (TryGetBinaryParam("RoiType", out byte[] data) && data != null && data.Length > 0)
		{
			// 参数页写回的是 ROI 条目流（可含多条）：逐条按类型取，不能只解码首条（切换形状后首条可能不是矩形）。
			bool sawUnsupported = false;
			foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
			{
				if (entry[0] == (byte)RoiType.ROI_TYPE_IMAGE)
				{
					return new RoiRect(image.Width / 2.0, image.Height / 2.0, image.Width, image.Height, 0);
				}
				if (entry[0] != (byte)RoiType.ROI_TYPE_BOX)
				{
					sawUnsupported = true;
					continue;
				}
				RoiBox raw = SevRoiCodec.ToStructure<RoiBox>(entry);
				if (raw.fWidth > 0 && raw.fHeight > 0)
				{
					return new RoiRect(
						raw.fCenterX * image.Width,
						raw.fCenterY * image.Height,
						raw.fWidth * image.Width,
						raw.fHeight * image.Height,
						raw.fAngle);
				}
			}
			if (sawUnsupported)
			{
				throw new NotSupportedException("图像增强 ROI 类型不受执行侧支持（仅矩形或全屏）");
			}
		}
		return new RoiRect(image.Width / 2.0, image.Height / 2.0, image.Width, image.Height, 0);
	}

	/// <summary>输出掩膜：检测区域内 255、区域外 0（对应原厂“根据检测区域计算出的二值掩膜”）。</summary>
	private static ImageData BuildMask(int width, int height, RoiRect roi)
	{
		byte[] buffer = new byte[width * height];
		double radians = roi.AngleDeg * Math.PI / 180.0;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);
		double halfW = roi.Width / 2.0;
		double halfH = roi.Height / 2.0;
		for (int y = 0; y < height; y++)
		{
			double dy = y + 0.5 - roi.CenterY;
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				double dx = x + 0.5 - roi.CenterX;
				double u = cos * dx + sin * dy;
				double v = -sin * dx + cos * dy;
				if (Math.Abs(u) <= halfW && Math.Abs(v) <= halfH)
				{
					buffer[row + x] = 255;
				}
			}
		}
		return new ImageData
		{
			Width = width,
			Height = height,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	private void PublishImage(string portName, string childName, ImageData image)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"图像增强缺少输出端口 {portName}");
		}
		PublishOutputValue(port.Children[childName], new object[] { image });
		PublishOutputValue(port.Children[childName + "Width"], new object[] { image.Width });
		PublishOutputValue(port.Children[childName + "Height"], new object[] { image.Height });
		PublishOutputValue(port.Children[childName + "PixelFormat"], new object[] { Mono8PixelFormat });
	}

	private void PublishDetectRoi(RoiRect roi)
	{
		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("图像增强缺少输出端口 ROI");
		}
		PublishOutputValue(port.Children["DetectCenterX"], new object[] { (float)roi.CenterX });
		PublishOutputValue(port.Children["DetectCenterY"], new object[] { (float)roi.CenterY });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { (float)roi.Width });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { (float)roi.Height });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { (float)roi.AngleDeg });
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
			throw new InvalidOperationException($"图像增强 ROI 输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private static T ToStructure<T>(byte[] data) where T : struct
	{
		GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			return Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
		}
		finally
		{
			handle.Free();
		}
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"图像增强缺少参数 {key}（检查 IMVSImageEnhanceModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}
