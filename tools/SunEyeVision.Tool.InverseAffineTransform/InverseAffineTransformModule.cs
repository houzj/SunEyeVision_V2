using System;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.InverseAffineTransform;

/// <summary>
/// 逆仿射变换模块（原厂 ImageProcessing/IMVSInverseAffineTransformModu）。
///
/// 端口与参数声明沿用原厂包（IMVSInverseAffineTransformModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：底图 + 输入小图 + 底图 ROI → 把小图映射进 ROI → 输出底图尺寸图像 + 检测区域。
/// ROI 只能来自输入端口（原厂参数页用「按区域/按参数」订阅，本模块不提供绘制 ROI 参数）。
/// 位置修正（FIXTURE 输入）本轮未迁移，连接即报错，不退化成无修正结果。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class InverseAffineTransformModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public InverseAffineTransformModule(object param)
		: base(param, "IMVSInverseAffineTransformModu")
	{
	}

	public override void ExecuteModule()
	{
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("逆仿射变换位置修正（夹具）尚未迁移（Fixture* 输入）");
		}

		ImageData input = Inputs["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (input?.ImageBuffer == null)
		{
			throw new InvalidOperationException("逆仿射变换未取到输入图像（InputImage.InImage，仿射变换后的小图）");
		}
		ImageData background = Inputs["InImageBack"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (background?.ImageBuffer == null)
		{
			throw new InvalidOperationException("逆仿射变换未取到底图（InputImageBack.InImageBack）");
		}

		RoiRect roi = ReadRoi();
		ImageData output = InverseAffineTransformAlgorithm.Run(input, background, roi);

		PublishImage("OutputImage", "OutImage", output);
		PublishDetectRoi(roi);
	}

	/// <summary>原厂 ROI 只由输入端口订阅（按区域或按参数），未连接时明确报错。</summary>
	private RoiRect ReadRoi()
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
		if (TryGetBinaryParam("RoiType", out byte[] data) && data != null && data.Length >= Marshal.SizeOf(typeof(RoiBox)))
		{
			RoiBox raw = ToStructure<RoiBox>(data);
			if (raw.bRoiType == 2 && raw.fWidth > 0 && raw.fHeight > 0)
			{
				// 绘制 ROI 的归一化值需要底图尺寸才能还原像素——此处没有底图，交由调用方报错。
				throw new InvalidOperationException("逆仿射变换 ROI 为绘制值，需要订阅像素口径的 ROI（连接 InputROI）");
			}
		}
		throw new InvalidOperationException("逆仿射变换缺少 ROI（连接 InputROI：roicenterx/roicentery/roiwidth/roiheight/roiangle）");
	}

	private void PublishImage(string portName, string childName, ImageData image)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"逆仿射变换缺少输出端口 {portName}");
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
			throw new InvalidOperationException("逆仿射变换缺少输出端口 ROI");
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
			throw new InvalidOperationException($"逆仿射变换 ROI 输入 {portName} 已连接但本次执行无值");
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
}
