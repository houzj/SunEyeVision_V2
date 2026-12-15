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

		ImageData input = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
		if (input?.ImageBuffer == null)
		{
			throw new InvalidOperationException("逆仿射变换未取到输入图像（InputImage.InImage，仿射变换后的小图）");
		}
		ImageData background = ReadInputImageValue(null, "InImageBack", "InImageBackWidth", "InImageBackHeight", "InImageBackPixelFormat");
		if (background?.ImageBuffer == null)
		{
			throw new InvalidOperationException("逆仿射变换未取到底图（InputImageBack.InImageBack）");
		}

		RoiRect roi = ReadRoi();
		ImageData output = InverseAffineTransformAlgorithm.Run(input, background, roi);

		PublishImage("OutputImage", "OutImage", output);
		PublishDetectRoi(roi);
	
		PublishFixture();
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*。
	/// 证据：IMVSCircleFindModu.dll <c>FUN_18000bba0 @0x18000bba0</c>（CVmAlgModuleBase::ProcessOutput）
	/// 仅当 moduleState+0xc == 1 时写 10 个 OutputFixture* 叶子，不做坐标换算；
	/// 取值与归一化见 IMVSImageFixtureModu.dll <c>FUN_180008100 @0x180008100</c>：
	/// 逐项取值（任一缺失即无效）、角度归一到 (-180,180]、缩放 0 按 1。
	/// 工具层不做坐标变换（原厂亦不做），下游按该信息自行修正。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("缺少输出端口 Output Position Correction Info（位置修正夹具）");
		}
		string[] sources =
		{
			"FixtureInitPointX", "FixtureInitPointY", "FixtureInitAngle", "FixtureInitScaleX", "FixtureInitScaleY",
			"FixtureRunPointX", "FixtureRunPointY", "FixtureRunAngle", "FixtureRunScaleX", "FixtureRunScaleY"
		};
		string[] targets =
		{
			"OutputFixtureInitPointX", "OutputFixtureInitPointY", "OutputFixtureInitAngle",
			"OutputFixtureInitScaleX", "OutputFixtureInitScaleY",
			"OutputFixtureRunPointX", "OutputFixtureRunPointY", "OutputFixtureRunAngle",
			"OutputFixtureRunScaleX", "OutputFixtureRunScaleY"
		};
		double[] values = new double[sources.Length];
		for (int i = 0; i < sources.Length; i++)
		{
			if (Inputs[sources[i]]?.RelateIO == null)
			{
				return;
			}
			object raw = Inputs[sources[i]].GetValue(ExecuteCount, 0);
			if (raw == null)
			{
				return;
			}
			values[i] = Convert.ToDouble(raw, System.Globalization.CultureInfo.InvariantCulture);
		}
		values[2] = FixtureNormalizeAngle(values[2]);
		values[7] = FixtureNormalizeAngle(values[7]);
		for (int i = 0; i < values.Length; i++)
		{
			if ((i == 3 || i == 4 || i == 8 || i == 9) && values[i] == 0.0)
			{
				values[i] = 1.0;
			}
		}
		for (int i = 0; i < targets.Length; i++)
		{
			PublishOutputValue(port.Children[targets[i]], new object[] { (float)values[i] });
		}
	}

	/// <summary>角度归一到 (-180,180]（原厂 IMVSImageFixtureModu.dll FUN_180008100 口径）。</summary>
	private static double FixtureNormalizeAngle(double angle)
	{
		while (angle > 180.0)
		{
			angle -= 360.0;
		}
		while (angle < -180.0)
		{
			angle += 360.0;
		}
		return angle;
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
