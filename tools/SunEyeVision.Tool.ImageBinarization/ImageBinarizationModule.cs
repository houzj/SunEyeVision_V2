using System.Runtime.InteropServices;
using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageBinarization;

/// <summary>
/// 图像二值化模块（原厂 ImageProcessing/IMVSBinaryModu）。
///
/// 端口与参数声明沿用原厂（包内 ImageBinarization.xml / ImageBinarizationAlgorithm.xml / ImageBinarizationAlgorithmTab.xml / ImageBinarizationDisplay.xml）。
/// 执行链：输入图像 + ROI → 五种二值化之一 → 输出图像/掩膜 + 检测区结果。
/// 未迁移的输入（扇环 ROI、夹具修正、屏蔽多边形）在连接时会明确报错，不静默忽略。
/// </summary>
public class ImageBinarizationModule : SevModule
{
	private const int Mono8PixelFormat = 17301505;

	private ImageBinarizationParam _param;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	// 模块名由基类写入（CreatModuleByInfo 另外再赋 StrModuleName），不要用可选参数，否则反射找不到构造。
	public ImageBinarizationModule(object param)
		: base(param, "ImageBinarization")
	{
	}

	/// <summary>
	/// 创建后建立参数对象：新节点写 ROI 默认（全图）与空屏蔽区；
	/// 重开方案时保持用户已保存的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		ImageBinarizationParam binaryParam = EnsureParam();
		if (!HasBinaryParam(binaryParam.RoiManager.RoiName))
		{
			binaryParam.RoiManager.SetDrawRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			binaryParam.EnsureEmptyExternRoi();
		}
	}

	private ImageBinarizationParam EnsureParam()
	{
		if (_param == null)
		{
			_param = new ImageBinarizationParam(ID);
		}
		return _param;
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		ImageData image = Inputs["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("二值化未取到输入图像（InputImage.InImage）");
		}

		EnsureUnsupportedInputsAbsent();

		BinaryOptions options = ReadOptions();
		RoiSelection roi = ReadRoi(image);
		ImageData mask = Inputs["InMask"]?.GetValue(ExecuteCount, 0) as ImageData;

		BinaryOutput output = ImageBinarizationAlgorithm.Run(image, options, roi, mask);

		PublishImage("OutputImage", "OutImage", output.Image);
		PublishImage("OutputMask", "OutMask", output.Mask);
		PublishDetectRoi(roi.IsFullImage
			? new RoiSelection { CenterX = image.Width / 2.0, CenterY = image.Height / 2.0, Width = image.Width, Height = image.Height, AngleDeg = 0 }
			: roi);

		watch.Stop();
		PublishOutputValue(Outputs["ModuStatus"], new object[] { 0 });
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	/// <summary>原厂支持但本轮未迁移的输入：连接即报错，避免产出看似正常的结果。</summary>
	private void EnsureUnsupportedInputsAbsent()
	{
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			throw new NotSupportedException("二值化扇环 ROI 尚未迁移（InputROIAnnulus）");
		}
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("二值化位置修正（夹具）尚未迁移（Fixture* 输入）");
		}
		string blind = Inputs["InputBlindPolygonString"]?.GetValue(ExecuteCount, 0) as string;
		if (!string.IsNullOrWhiteSpace(blind))
		{
			throw new NotSupportedException("二值化屏蔽多边形尚未迁移（InputBlindPolygonString）");
		}
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	private BinaryOptions ReadOptions()
	{
		return new BinaryOptions
		{
			BinaryType = ReadInt("BinaryType"),
			CompareType = ReadInt("CompareType"),
			NonRoiType = ReadInt("NonROIPrcType"),
			LowThreshold = ReadDouble("LowThreshold"),
			HighThreshold = ReadDouble("HighThreshold"),
			ThresholdOffset = ReadDouble("ThresholdOffset"),
			KernelWidth = ReadInt("KernelWidth"),
			KernelHeight = ReadInt("KernelHeight"),
			GaussKernelSize = ReadInt("GaussKernelSize"),
			GaussSigma = ReadDouble("GaussSigma"),
			SauvolaAdjustCoef = ReadDouble("SauvolaAdjustCoef"),
			SauvolaRange = ReadDouble("SauvolaRange"),
			SauvolaSegType = ReadInt("SauvolaSegType"),
			SauvolaWinWidth = ReadInt("SauvolaWinWidth"),
			SauvolaWinHeight = ReadInt("SauvolaWinHeight")
		};
	}

	/// <summary>
	/// ROI 优先级：输入端口（继承）→ 参数页绘制 → 整幅图。
	/// 绘制的扇环/多边形尚未迁移，命中即报错，不退化成整幅图。
	/// </summary>
	private RoiSelection ReadRoi(ImageData image)
	{
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			RoiSelection portRoi = new RoiSelection
			{
				CenterX = ReadInputDouble("roicenterx", 0),
				CenterY = ReadInputDouble("roicentery", 0),
				Width = ReadInputDouble("roiwidth", 0),
				Height = ReadInputDouble("roiheight", 0),
				AngleDeg = ReadInputDouble("roiangle", 0)
			};
			if (!portRoi.IsFullImage)
			{
				return portRoi;
			}
		}

		if (TryReadDrawBox((uint)image.Width, (uint)image.Height, out RectBox box))
		{
			return new RoiSelection
			{
				CenterX = box.CenterPoint.X,
				CenterY = box.CenterPoint.Y,
				Width = box.BoxWidth,
				Height = box.BoxHeight,
				AngleDeg = box.Angle
			};
		}
		byte? roiKind = ReadRoiKind();
		if (roiKind == (byte)RoiType.ROI_TYPE_ANNULUS || roiKind == (byte)RoiType.ROI_TYPE_POLYGON)
		{
			throw new NotSupportedException($"二值化 ROI 类型 {roiKind} 尚未迁移（参数页绘制）");
		}
		return new RoiSelection();
	}

	/// <summary>
	/// 读取参数 <c>RoiType</c> 的首字节（原厂 ROI 二进制第一个字节就是 ROI 形状类型，
	/// 见 RoiBox.bRoiType / RoiType.cs 的 ROIType 取值）。
	/// </summary>
	private byte? ReadRoiKind()
	{
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length == 0)
		{
			return null;
		}
		return data[0];
	}

	/// <summary>
	/// 读取参数页绘制的矩形 ROI。原厂 ROI 二进制布局即 RoiBox 结构本身：
	/// <c>[bRoiType][bVersion][fCenterX][fCenterY][fWidth][fHeight][fAngle]</c>（归一化），
	/// 这里按图像尺寸还原成像素；未绘制或不是矩形时返回 false。
	/// </summary>
	private bool TryReadDrawBox(uint imageWidth, uint imageHeight, out RectBox box)
	{
		box = null;
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null
			|| data.Length < Marshal.SizeOf(typeof(RoiBox))
			|| data[0] != (byte)RoiType.ROI_TYPE_BOX)
		{
			return false;
		}
		RoiBox raw = ToStructure<RoiBox>(data);
		if (raw.fWidth <= 0 || raw.fHeight <= 0)
		{
			return false;
		}
		box = new RectBox
		{
			CenterPoint = new PointF { X = raw.fCenterX * imageWidth, Y = raw.fCenterY * imageHeight },
			BoxWidth = raw.fWidth * imageWidth,
			BoxHeight = raw.fHeight * imageHeight,
			Angle = raw.fAngle
		};
		return true;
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

	private void PublishImage(string portName, string childName, ImageData image)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"二值化缺少输出端口 {portName}");
		}
		PublishOutputValue(port.Children[childName], new object[] { image });
		PublishOutputValue(port.Children[childName + "Width"], new object[] { image.Width });
		PublishOutputValue(port.Children[childName + "Height"], new object[] { image.Height });
		PublishOutputValue(port.Children[childName + "PixelFormat"], new object[] { Mono8PixelFormat });
	}

	private void PublishDetectRoi(RoiSelection roi)
	{
		PublishOutputValue(Outputs["DetectCenterX"], new object[] { roi.CenterX });
		PublishOutputValue(Outputs["DetectCenterY"], new object[] { roi.CenterY });
		PublishOutputValue(Outputs["DetectWidth"], new object[] { roi.Width });
		PublishOutputValue(Outputs["DetectHeight"], new object[] { roi.Height });
		PublishOutputValue(Outputs["DetectAngle"], new object[] { roi.AngleDeg });
		PublishOutputValue(Outputs["ROIsCenterX"], new object[] { roi.CenterX });
		PublishOutputValue(Outputs["ROIsCenterY"], new object[] { roi.CenterY });
		PublishOutputValue(Outputs["ROIsWidth"], new object[] { roi.Width });
		PublishOutputValue(Outputs["ROIsHeight"], new object[] { roi.Height });
		PublishOutputValue(Outputs["ROIsAngle"], new object[] { roi.AngleDeg });
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"二值化缺少参数 {key}（检查 ImageBinarizationAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}

	private double ReadInputDouble(string portName, double missing)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return missing;
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}
}
