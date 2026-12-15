using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.DivideImage;

/// <summary>
/// 划片拆分模块（原厂 SplitCombination/IMVSDivideImageModu）。
///
/// 端口与参数声明沿用原厂包（IMVSDivideImageModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：检测区域 Box → 按 X/Y 划片数与重叠率切分 → 分片矩形多值端口 + 划片个数 + 检测区域。
/// 参数键与原厂声明一致：NumX / NumY / OverlaprateX / OverlaprateY。
/// 未迁移输入（位置修正）连接即报错，不静默忽略。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class DivideImageModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public DivideImageModule(object param)
		: base(param, "IMVSDivideImageModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c> 二进制，参数不存在时 ROISelecter 读失败
	/// 并置 GetParamErro，界面上就是黄框（ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True（IMVSDivideImageModuAlgorithmTab.xml），默认写全屏头 [1][0]，
	/// 与已验证工具（CircleFind/ImageBinarization/PixelCountVA/ContourMatch）同口径。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full Box");
		if (roi.TryReadRoiBinary() == null)
		{
			roi.SetDefaultRoi();
		}
	}

	public override void ExecuteModule()
	{
		Box roi = ResolveRoi();

		int numX = ReadInt("NumX");
		int numY = ReadInt("NumY");
		double overlapX = ReadDouble("OverlaprateX");
		double overlapY = ReadDouble("OverlaprateY");

		List<Box> slices = DivideImageAlgorithm.Divide(roi, numX, numY, overlapX, overlapY);

		PublishDetectRoi(roi);
		PublishSlices(slices);
	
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



	/// <summary>
	/// 检测区域取值顺序：已连接的 ROI 输入端口（像素值）→ 参数页所画形状（<c>RoiType</c> 二进制，归一化值按输入图像尺寸换算）。
	/// 参数页声明 <c>ROISelection=Box</c>（IMVSDivideImageModuAlgorithmTab.xml），支持旋转角度。
	/// 端口声明 InputImage.InImage 为必连（IMVSDivideImageModu.xml），无图像时无法换算归一化 ROI，直接报错不猜测。
	/// </summary>
	private Box ResolveRoi()
	{
		if (IsConnected("roiwidth") || IsConnected("roicenterx"))
		{
			return new Box(
				ReadInputDouble("roicenterx"),
				ReadInputDouble("roicentery"),
				ReadInputDouble("roiwidth"),
				ReadInputDouble("roiheight"),
				ReadInputDouble("roiangle"));
		}
		ImageData image = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
		if (image == null || image.Width <= 0 || image.Height <= 0)
		{
			throw new InvalidOperationException("划片拆分未取到输入图像（InputImage.InImage），无法把参数页 ROI 的归一化坐标换算为像素");
		}
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length == 0)
		{
			throw new InvalidOperationException("划片拆分未取到检测区域（InputROI 未连接且参数页无 RoiType 二进制）");
		}
		bool sawUnsupported = false;
		foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
		{
			if (entry[0] == (byte)RoiType.ROI_TYPE_IMAGE)
			{
				return new Box(image.Width / 2.0, image.Height / 2.0, image.Width, image.Height, 0);
			}
			if (entry[0] != (byte)RoiType.ROI_TYPE_BOX)
			{
				sawUnsupported = true;
				continue;
			}
			RoiBox raw = SevRoiCodec.ToStructure<RoiBox>(entry);
			if (raw.fWidth > 0 && raw.fHeight > 0)
			{
				return new Box(
					raw.fCenterX * image.Width,
					raw.fCenterY * image.Height,
					raw.fWidth * image.Width,
					raw.fHeight * image.Height,
					raw.fAngle);
			}
		}
		if (sawUnsupported)
		{
			throw new NotSupportedException("划片拆分 ROI 类型不受执行侧支持（仅矩形或全屏）");
		}
		throw new InvalidOperationException("划片拆分参数页 ROI 条目为空或尺寸非法");
	}

	private void PublishSlices(List<Box> slices)
	{
		SevIO port = Outputs["DivideRect"];
		if (port == null)
		{
			throw new InvalidOperationException("划片拆分缺少输出端口 DivideRect");
		}
		PublishOutputValue(port.Children["DivideRectCenterX"], ToValues(slices, box => box.CenterX));
		PublishOutputValue(port.Children["DivideRectCenterY"], ToValues(slices, box => box.CenterY));
		PublishOutputValue(port.Children["DivideRectWidth"], ToValues(slices, box => box.Width));
		PublishOutputValue(port.Children["DivideRectHeight"], ToValues(slices, box => box.Height));
		PublishOutputValue(port.Children["DivideRectAngle"], ToValues(slices, box => box.AngleDeg));

		SevIO countPort = Outputs["DivideCount"];
		if (countPort == null)
		{
			throw new InvalidOperationException("划片拆分缺少输出端口 DivideCount");
		}
		PublishOutputValue(countPort, new object[] { slices.Count });
	}

	private static object[] ToValues(List<Box> slices, Func<Box, double> selector)
	{
		object[] values = new object[slices.Count];
		for (int i = 0; i < slices.Count; i++)
		{
			values[i] = selector(slices[i]);
		}
		return values;
	}

	private void PublishDetectRoi(Box roi)
	{
		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("划片拆分缺少输出端口 ROI");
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
			return 0;
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"划片拆分缺少参数 {key}（检查 IMVSDivideImageModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}
