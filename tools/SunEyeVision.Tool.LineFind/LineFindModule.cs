using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.LineFind;

/// <summary>
/// 直线查找模块（原厂 Location/IMVSLineFindModu）。
/// 职责：读输入端口 → 算法 → 发布输出端口；参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class LineFindModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	// 模块名由基类写入，不要用可选参数，否则反射找不到构造。
	public LineFindModule(object param)
		: base(param, "LineFind")
	{
	}

	/// <summary>
	/// 创建后钩子：新节点写 ROI 默认（整幅图）与空屏蔽区；重开方案保持用户已保存的值。
	/// 原厂由原生模块在创建时建立 ROI，本框架由工具在创建后补。
	/// </summary>
	protected override void OnModuleCreated()
	{
		LineFindParam toolParam = new LineFindParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDrawRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
	}

	/// <summary>执行：输入图像 + 线卡尺 ROI → 卡尺测边 → 直线拟合 → 发布结果。</summary>
	public override void ExecuteModule()
	{
		EnsureUnsupportedInputsAbsent();

		ImageData image = Inputs["InputImage"]?.Children["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null || image.Width <= 0 || image.Height <= 0)
		{
			throw new InvalidOperationException("直线查找未取到输入图像（InputImage.InImage）。");
		}

		RoiLineCaliper roi = ReadCaliperRoi(image.Width, image.Height);
		LineFindOptions options = ReadOptions();
		long started = Stopwatch.GetTimestamp();
		LineFindOutcome outcome = LineFindAlgorithm.Run(image, roi, options);
		double runTime = Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
	}

	/// <summary>原厂支持但本轮未迁移的输入：连接即报错，避免产出看似正常的结果。</summary>
	private void EnsureUnsupportedInputsAbsent()
	{
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("直线查找位置修正（夹具）尚未迁移（Fixture* 输入）");
		}
		string blind = Inputs["InputBlindPolygonString"]?.GetValue(ExecuteCount, 0) as string;
		if (!string.IsNullOrWhiteSpace(blind))
		{
			throw new NotSupportedException("直线查找屏蔽区尚未迁移（InputBlindPolygonString）");
		}
		if (TryGetBinaryParam("ExternRoiType", out byte[] externRoi) && externRoi != null
			&& externRoi.Length >= 2 && (externRoi[0] != 0 || externRoi[1] != 0))
		{
			throw new NotSupportedException("直线查找参数页屏蔽区尚未迁移（ExternRoiType 非空）");
		}
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	/// <summary>
	/// 生效 ROI：输入端口（继承）优先，其次参数页绘制的直线卡尺。
	/// 原厂该工具的 ROI 形状只有 LineCaliper（LineFindParam.cs:517）。
	/// </summary>
	private RoiLineCaliper ReadCaliperRoi(int imageWidth, int imageHeight)
	{
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			double centerX = ReadInputDouble("roicenterx", 0);
			double centerY = ReadInputDouble("roicentery", 0);
			double width = ReadInputDouble("roiwidth", 0);
			double height = ReadInputDouble("roiheight", 0);
			double angle = ReadInputDouble("roiangle", 0);
			if (width > 0 && height > 0)
			{
				return LineFromInheritedBox(centerX, centerY, width, height, angle, imageWidth, imageHeight);
			}
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			throw new InvalidOperationException("直线查找未取到 ROI（RoiType）：请在参数页绘制直线卡尺。");
		}
		if (data[0] == (byte)RoiType.ROI_TYPE_IMAGE)
		{
			throw new InvalidOperationException("检测区域是全幅图：原厂该工具没有整图模式，请先绘制直线卡尺。");
		}
		if (data[0] != (byte)RoiType.ROI_TYPE_LINECALIPER
			|| data.Length < Marshal.SizeOf(typeof(RoiLineCaliper)))
		{
			throw new InvalidOperationException($"直线查找不支持 ROI 类型 {data[0]}：请绘制直线卡尺。");
		}
		return ToStructure<RoiLineCaliper>(data);
	}

	/// <summary>
	/// 继承矩形转直线卡尺：长轴方向为直线走向，长边为测量长度，短边为搜索长度，
	/// 卡尺宽度取相邻卡尺间距的一半（不沿用圆卡尺的弧长公式）。
	/// </summary>
	private static RoiLineCaliper LineFromInheritedBox(double centerX, double centerY, double width, double height,
		double angleDegrees, int imageWidth, int imageHeight)
	{
		bool longIsWidth = width >= height;
		double length = longIsWidth ? width : height;
		double search = longIsWidth ? height : width;
		double lineAngle = angleDegrees + (longIsWidth ? 0d : 90d);
		double radians = lineAngle * Math.PI / 180d;
		double dx = Math.Cos(radians);
		double dy = Math.Sin(radians);
		double boxWidth = Math.Max(2d, length / 4d);
		return new RoiLineCaliper
		{
			bRoiType = (byte)RoiType.ROI_TYPE_LINECALIPER,
			fStartX = (float)((centerX - dx * length / 2d) / imageWidth),
			fStartY = (float)((centerY - dy * length / 2d) / imageHeight),
			fEndX = (float)((centerX + dx * length / 2d) / imageWidth),
			fEndY = (float)((centerY + dy * length / 2d) / imageHeight),
			fWidth = (float)(boxWidth / imageWidth),
			fHeight = (float)(search / imageHeight),
			fAngle = (float)lineAngle,
			nNum = 0
		};
	}

	private LineFindOptions ReadOptions()
	{
		return new LineFindOptions
		{
			FindMode = ParseInt("FindMode"),
			EdgePolarity = ParseInt("EdgePolarity"),
			EdgeStrength = ParseInt("EdgeStrength"),
			KernelSize = ParseInt("KernelSize"),
			RayNum = ParseInt("RayNum"),
			RevertFindOrient = ParseBool("RevertFindOrient"),
			AngleNormalization = ParseBool("AngleNormalization"),
			LineAngleEnable = ParseBool("LineAngleEnable"),
			ExpectAngle = ParseDouble("ExpectAngle"),
			RotateTolerance = ParseDouble("RotateTolerance"),
			RejectNum = ParseInt("RejectNum"),
			RejectDist = ParseInt("RejectDist"),
			RegionWidth = ParseInt("RegionWidth"),
			InitType = ParseInt("InitType"),
			FitFun = ParseInt("FitFun"),
			FitPointsLimitEnable = ParseBool("FitPointsLimitEnable"),
			FitPointsLimitLow = ParseInt("FitPointsLimitLow"),
			FitPointsLimitHigh = ParseInt("FitPointsLimitHigh"),
			AngleLimitEnable = ParseBool("AngleLimitEnable"),
			AngleLimitLow = ParseDouble("AngleLimitLow"),
			AngleLimitHigh = ParseDouble("AngleLimitHigh"),
			ScoreLimitEnable = ParseBool("ScoreLimitEnable"),
			ScoreLimitLow = ParseDouble("ScoreLimitLow"),
			ScoreLimitHigh = ParseDouble("ScoreLimitHigh")
		};
	}

	private void PublishResult(LineFindOutcome outcome, double runTime)
	{
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { runTime });
		// 原厂 LineFindResult.ModuStatus 由原生模块赋值，静态证据未给出 0/1 的方向；
		// 这里按 0=通过、1=判据不通过 发布，使 FitPoints/Angle/FitError/LineAngle 四项判据在结果图上可见。
		PublishOutputValue(Outputs["ModuStatus"], new object[] { outcome.Passed ? 0 : 1 });

		SevIO line = Outputs["OutputLine"];
		PublishOutputValue(line.Children["LineStartPoint"].Children["LineStartPointX"], new object[] { outcome.StartX });
		PublishOutputValue(line.Children["LineStartPoint"].Children["LineStartPointY"], new object[] { outcome.StartY });
		PublishOutputValue(line.Children["LineEndPoint"].Children["LineEndPointX"], new object[] { outcome.EndX });
		PublishOutputValue(line.Children["LineEndPoint"].Children["LineEndPointY"], new object[] { outcome.EndY });

		SevIO midpoint = Outputs["Midpoint"];
		PublishOutputValue(midpoint.Children["PointMidX"], new object[] { (outcome.StartX + outcome.EndX) / 2d });
		PublishOutputValue(midpoint.Children["PointMidY"], new object[] { (outcome.StartY + outcome.EndY) / 2d });

		PublishOutputValue(Outputs["LineAngle"], new object[] { outcome.AngleDegrees });
		PublishOutputValue(Outputs["LineFitError"], new object[] { outcome.FitError });

		SevIO contour = Outputs["Linear Contour Point"];
		PublishOutputValue(contour.Children["EdgePointX"], outcome.ContourPoints.ConvertAll(p => (object)(double)p.X).ToArray());
		PublishOutputValue(contour.Children["EdgePointY"], outcome.ContourPoints.ConvertAll(p => (object)(double)p.Y).ToArray());
		PublishOutputValue(Outputs["EdgePointNum"], new object[] { outcome.ContourPoints.Count });
		PublishOutputValue(Outputs["EdgePointStatus"], outcome.PointStatus.ConvertAll(status => (object)status).ToArray());

		SevIO roiPort = Outputs["ROI"];
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { outcome.DetectCenterX });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { outcome.DetectCenterY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { outcome.DetectWidth });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { outcome.DetectHeight });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { outcome.DetectAngle });

		PublishBoxes(Outputs["CaliperBox"], outcome.CaliperBoxes, "CaliperCenterPoint", "CaliperCenterX", "CaliperCenterY",
			"CaliperWidth", "CaliperHeight", "CaliperAngle");
		PublishBoxes(Outputs["DetectCaliperBox"], outcome.DetectCaliperBoxes, "DetectCaliperCenterPoint",
			"DetectCaliperCenterX", "DetectCaliperCenterY", "DetectCaliperWidth", "DetectCaliperHeight", "DetectCaliperAngle");

		SevIO blind = Outputs["BlindPolygon"];
		PublishOutputValue(blind.Children["BlindPolygonPointNum"], Array.Empty<object>());
		PublishOutputValue(blind.Children["BlindPolygonPoints"].Children["BlindPolygonPointsX"], Array.Empty<object>());
		PublishOutputValue(blind.Children["BlindPolygonPoints"].Children["BlindPolygonPointsY"], Array.Empty<object>());
		PublishOutputValue(Outputs["BlindPolygonString"], Array.Empty<object>());
	}

	private void PublishBoxes(SevIO port, List<CaliperBox> boxes, string centerName, string centerXName,
		string centerYName, string widthName, string heightName, string angleName)
	{
		SevIO center = port.Children[centerName];
		PublishOutputValue(center.Children[centerXName], boxes.ConvertAll(b => (object)b.CenterX).ToArray());
		PublishOutputValue(center.Children[centerYName], boxes.ConvertAll(b => (object)b.CenterY).ToArray());
		PublishOutputValue(port.Children[widthName], boxes.ConvertAll(b => (object)b.Width).ToArray());
		PublishOutputValue(port.Children[heightName], boxes.ConvertAll(b => (object)b.Height).ToArray());
		PublishOutputValue(port.Children[angleName], boxes.ConvertAll(b => (object)b.AngleDegrees).ToArray());
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"直线查找缺少参数 {key}（检查 LineFindAlgorithm.xml 声明）");
		}
		return int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"直线查找缺少参数 {key}（检查 LineFindAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"直线查找缺少参数 {key}（检查 LineFindAlgorithm.xml 声明）");
		}
		return double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private double ReadInputDouble(string portName, double fallback)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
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
