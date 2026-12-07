using System;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ColorMeasure;

/// <summary>
/// 颜色测量模块（原厂 ColorProcessing/IMVSColorMeasureModu）。
///
/// 端口与参数声明沿用原厂包（IMVSColorMeasureModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：RGB 图像 + ROI → 指定颜色空间下三通道最小值/最大值/均值/标准差/直方图 + 检测区域。
/// 参数键与原生模块一致：ColorSpace（1 RGB / 2 HSV / 3 HSI）。
/// ROI 支持全图/矩形/圆环（端口或 RoiType 二进制参数）；位置修正（Fixture*）未迁移，连接即报错。
/// 限值判定（C1~C3 的 Max/Min/Mean/Std 限值）影响的 ModuStatus 需要平台模块级 NG 通路，本工具未实现。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class ColorMeasureModule : SevModule
{
	private const byte RoiTypeFull = 1;

	private const byte RoiTypeBox = 2;

	private const byte RoiTypeAnnulus = 3;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ColorMeasureModule(object param)
		: base(param, "IMVSColorMeasureModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c> 二进制，参数不存在时 ROISelecter 读失败
	/// 并置 GetParamErro，界面上就是黄框（ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True（IMVSColorMeasureModuAlgorithmTab.xml），默认写全屏头 [1][0]，
	/// 与已验证工具（CircleFind/ImageBinarization/PixelCountVA/ContourMatch）同口径。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full Box SectorRing");
		if (roi.TryReadRoiBinary() == null)
		{
			roi.SetDefaultRoi();
		}
	}

	public override void ExecuteModule()
	{
		EnsureFixtureAbsent();

		ImageData source = Inputs["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (source?.ImageBuffer == null)
		{
			throw new InvalidOperationException("颜色测量未取到输入图像（InputImage.InImage）");
		}

		ColorMeasureRoi roi = ReadRoi(source);
		ColorMeasureResult result = ColorMeasureAlgorithm.Run(source, roi, ReadInt("ColorSpace"));

		PublishChannel("C1", result, 0);
		PublishChannel("C2", result, 1);
		PublishChannel("C3", result, 2);

		PublishFloat("DetectCenterX", roi.Type == 1 ? source.Width / 2.0 : roi.CenterX);
		PublishFloat("DetectCenterY", roi.Type == 1 ? source.Height / 2.0 : roi.CenterY);
		PublishFloat("DetectWidth", roi.Type == 1 ? source.Width : roi.Type == 2 ? roi.Width : roi.OuterRadius * 2.0);
		PublishFloat("DetectHeight", roi.Type == 1 ? source.Height : roi.Type == 2 ? roi.Height : roi.OuterRadius * 2.0);
		PublishFloat("DetectAngle", roi.Type == 2 ? roi.Angle : 0.0);

		if (roi.Type == 3)
		{
			PublishFloat("DetectAnnulusCenterX", roi.CenterX);
			PublishFloat("DetectAnnulusCenterY", roi.CenterY);
			PublishFloat("DetectAnnulusInnerRadius", roi.InnerRadius);
			PublishFloat("DetectAnnulusOuterRadius", roi.OuterRadius);
			PublishFloat("DetectAnnulusStartAngle", roi.StartAngle);
			PublishFloat("DetectAnnulusAngleExtend", roi.AngleExtend);
		}
	}

	private void EnsureFixtureAbsent()
	{
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("颜色测量位置修正（Fixture* 输入）尚未迁移");
		}
	}

	private ColorMeasureRoi ReadRoi(ImageData image)
	{
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			return new ColorMeasureRoi
			{
				Type = RoiTypeBox,
				CenterX = ReadInputDouble("roicenterx"),
				CenterY = ReadInputDouble("roicentery"),
				Width = ReadInputDouble("roiwidth"),
				Height = ReadInputDouble("roiheight"),
				Angle = ReadInputDouble("roiangle")
			};
		}

		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			return new ColorMeasureRoi
			{
				Type = RoiTypeAnnulus,
				CenterX = ReadInputDouble("roiAnnulusCenterX"),
				CenterY = ReadInputDouble("roiAnnulusCenterY"),
				InnerRadius = ReadInputDouble("roiAnnulusInnerRadius"),
				OuterRadius = ReadInputDouble("roiAnnulusOuterRadius"),
				StartAngle = ReadInputDouble("roiAnnulusStartAngle"),
				AngleExtend = ReadInputDouble("roiAnnulusAngleExtend")
			};
		}

		if (TryGetBinaryParam("RoiType", out byte[] data) && data != null && data.Length > 0)
		{
			// 参数页写回的是 ROI 条目流（可含多条）：逐条按类型取，不能只解码首条。
			bool sawUnsupported = false;
			foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
			{
				if (entry[0] == RoiTypeFull)
				{
					return ColorMeasureRoi.FullFrame();
				}
				if (entry[0] == RoiTypeBox)
				{
					RoiBox box = SevRoiCodec.ToStructure<RoiBox>(entry);
					return new ColorMeasureRoi
					{
						Type = RoiTypeBox,
						CenterX = box.fCenterX * image.Width,
						CenterY = box.fCenterY * image.Height,
						Width = box.fWidth * image.Width,
						Height = box.fHeight * image.Height,
						Angle = box.fAngle
					};
				}
				if (entry[0] == RoiTypeAnnulus)
				{
					RoiAnnulus annulus = SevRoiCodec.ToStructure<RoiAnnulus>(entry);
					double startAngle = annulus.fStartAngle;
					double endAngle = annulus.fEndAngle;
					return new ColorMeasureRoi
					{
						Type = RoiTypeAnnulus,
						CenterX = annulus.stCenterPoint.fX * image.Width,
						CenterY = annulus.stCenterPoint.fY * image.Height,
						InnerRadius = annulus.fInnerRadius * image.Width,
						OuterRadius = annulus.fOuterRadius * image.Width,
						StartAngle = startAngle,
						AngleExtend = Math.Abs(endAngle - startAngle) < 1e-4 ? 360.0 : endAngle - startAngle
					};
				}
				sawUnsupported = true;
			}
			if (sawUnsupported)
			{
				throw new NotSupportedException("颜色测量 ROI 类型不受执行侧支持（全图/矩形/圆环）");
			}
		}
		return ColorMeasureRoi.FullFrame();
	}

	private void PublishChannel(string prefix, ColorMeasureResult result, int channel)
	{
		PublishInt($"{prefix}Min", result.Min[channel]);
		PublishInt($"{prefix}Max", result.Max[channel]);
		PublishFloat($"{prefix}Mean", result.Mean[channel]);
		PublishFloat($"{prefix}Std", result.Std[channel]);
		PublishIntArray($"{prefix}Hist", result.Histogram[channel]);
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
			throw new InvalidOperationException($"颜色测量 ROI 输入 {portName} 已连接但本次执行无值");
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

	private void PublishFloat(string portName, double value)
	{
		SevIO io = RequireOutput(portName);
		PublishOutputValue(io, new object[] { (float)value });
	}

	private void PublishInt(string portName, int value)
	{
		SevIO io = RequireOutput(portName);
		PublishOutputValue(io, new object[] { value });
	}

	private void PublishIntArray(string portName, int[] values)
	{
		SevIO io = RequireOutput(portName);
		object[] payload = new object[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			payload[i] = values[i];
		}
		PublishOutputValue(io, payload);
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException($"颜色测量缺少输出端口 {portName}（检查 IMVSColorMeasureModu.xml 声明）");
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"颜色测量缺少参数 {key}（检查 IMVSColorMeasureModuAlgorithm.xml 声明）");
		}
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"颜色测量参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key), MidpointRounding.AwayFromZero);
	}
}
