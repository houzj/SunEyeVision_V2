using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;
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
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("划片拆分位置修正（夹具）尚未迁移（Fixture* 输入）");
		}
		if (!IsConnected("roicenterx") && !IsConnected("roiwidth") && !IsConnected("roiheight"))
		{
			throw new InvalidOperationException("划片拆分未取到检测区域（InputROI 未连接）");
		}

		Box roi = new Box(
			ReadInputDouble("roicenterx"),
			ReadInputDouble("roicentery"),
			ReadInputDouble("roiwidth"),
			ReadInputDouble("roiheight"),
			ReadInputDouble("roiangle"));

		int numX = ReadInt("NumX");
		int numY = ReadInt("NumY");
		double overlapX = ReadDouble("OverlaprateX");
		double overlapY = ReadDouble("OverlaprateY");

		List<Box> slices = DivideImageAlgorithm.Divide(roi, numX, numY, overlapX, overlapY);

		PublishDetectRoi(roi);
		PublishSlices(slices);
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
