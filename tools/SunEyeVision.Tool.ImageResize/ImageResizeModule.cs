using System;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageResize;

/// <summary>
/// 图像缩放模块（原厂 ImageProcessing/IMVSImageResizeModu）。
///
/// 端口与参数声明沿用原厂包（IMVSImageResizeModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入图像 → 缩放（最邻近/双线性/双三次）→ 输出图像 + 检测区（ROI 随图缩放）。
/// 原厂参数键由原生模块读取：WidthValue / HeightValue / InterType / AntiAliasing
/// （IMVSImageResizeModu.dll 内字符串，与 IMVSImageResizeModuAlgorithm.xml 的 ParamItem 同名）。
/// 未迁移的输入（抗混叠、非矩形 ROI、位置修正）在命中时明确报错，不静默忽略。
/// </summary>
public class ImageResizeModule : SevModule
{
	private const int Mono8PixelFormat = 17301505;

	private const byte RoiTypeBox = 2;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ImageResizeModule(object param)
		: base(param, "IMVSImageResizeModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c> 二进制，参数不存在时 ROISelecter 读失败
	/// 并置 GetParamErro，界面上就是黄框（ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True、ROISelection=Box（IMVSImageResizeModuAlgorithmTab.xml），
	/// 按归一化全幅矩形写一条 Box 条目（与已验证工具的默认 ROI 语义一致）。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full Box");
		if (roi.TryReadRoiBinary() == null)
		{
			WriteBinaryParam(param, "RoiType", BuildFullFrameRoiBytes());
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
		ImageData image = Inputs["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("图像缩放未取到输入图像（InputImage.InImage）");
		}

		ResizeOptions options = ReadOptions();

		RoiBox roi = ReadRoi(image);

		ImageData output = ImageResizeAlgorithm.Run(image, options);

		PublishImage("OutputImage", "OutImage", output);
		PublishDetectRoi(ScaleRoi(roi, options));
	}

	private ResizeOptions ReadOptions()
	{
		return new ResizeOptions
		{
			Width = ReadInt("WidthValue"),
			Height = ReadInt("HeightValue"),
			InterType = ReadInt("InterType"),
			AntiAliasing = ReadBool("AntiAliasing")
		};
	}

	/// <summary>
	/// 读取参数页绘制的矩形 ROI。原厂 ROI 二进制即 RoiBox 结构（归一化）：
	/// [bRoiType][bVersion][fCenterX][fCenterY][fWidth][fHeight][fAngle]。
	/// 未绘制时按全幅处理；其它 ROI 形状尚未迁移，命中即报错。
	/// </summary>
	private RoiBox ReadRoi(ImageData image)
	{
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length == 0)
		{
			return FullFrameRoi();
		}
		if (data.Length < Marshal.SizeOf(typeof(RoiBox)))
		{
			// 原厂全图 ROI 只写 2 字节头（bRoiType=1），按全幅处理。
			if (data.Length >= 1 && data[0] == 1)
			{
				return FullFrameRoi();
			}
			throw new InvalidOperationException($"图像缩放 ROI 数据长度 {data.Length} 小于 RoiBox 结构长度");
		}
		RoiBox roi = ToStructure<RoiBox>(data);
		if (roi.bRoiType == 1)
		{
			return FullFrameRoi();
		}
		if (roi.bRoiType != RoiTypeBox)
		{
			throw new NotSupportedException($"图像缩放 ROI 类型 {roi.bRoiType} 尚未迁移（仅矩形 ROI）");
		}
		return roi;
	}

	/// <summary>
	/// 输出「检测区域」按原厂口径回到像素坐标（同二值化参考实现：Detect* 是图像内像素坐标）：
	/// ROI 在图像中的相对位置不变，乘以输出宽高即得输出图像上的像素值。
	/// </summary>
	private static RectBox ScaleRoi(RoiBox roi, ResizeOptions options)
	{
		return new RectBox
		{
			CenterPoint = new PointF { X = roi.fCenterX * options.Width, Y = roi.fCenterY * options.Height },
			BoxWidth = roi.fWidth * options.Width,
			BoxHeight = roi.fHeight * options.Height,
			Angle = roi.fAngle
		};
	}

	private void PublishImage(string portName, string childName, ImageData image)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"图像缩放缺少输出端口 {portName}");
		}
		PublishOutputValue(port.Children[childName], new object[] { image });
		PublishOutputValue(port.Children[childName + "Width"], new object[] { image.Width });
		PublishOutputValue(port.Children[childName + "Height"], new object[] { image.Height });
		PublishOutputValue(port.Children[childName + "PixelFormat"], new object[] { Mono8PixelFormat });
	}

	private void PublishDetectRoi(RectBox roi)
	{
		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("图像缩放缺少输出端口 ROI");
		}
		PublishOutputValue(port.Children["DetectCenterX"], new object[] { roi.CenterPoint.X });
		PublishOutputValue(port.Children["DetectCenterY"], new object[] { roi.CenterPoint.Y });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { roi.BoxWidth });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { roi.BoxHeight });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { roi.Angle });
	}

	private static RoiBox FullFrameRoi()
	{
		return new RoiBox
		{
			bRoiType = RoiTypeBox,
			fCenterX = 0.5f,
			fCenterY = 0.5f,
			fWidth = 1f,
			fHeight = 1f,
			fAngle = 0f
		};
	}

	private static byte[] BuildFullFrameRoiBytes()
	{
		RoiBox roi = FullFrameRoi();
		byte[] buffer = new byte[Marshal.SizeOf(typeof(RoiBox))];
		GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
		try
		{
			Marshal.StructureToPtr(roi, handle.AddrOfPinnedObject(), false);
		}
		finally
		{
			handle.Free();
		}
		return buffer;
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
			throw new InvalidOperationException($"图像缩放缺少参数 {key}（检查 IMVSImageResizeModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}

	private bool ReadBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"图像缩放缺少参数 {key}（检查 IMVSImageResizeModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}
}
