using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.CircleEdgePairInsp;

/// <summary>
/// 圆弧对缺陷检测模块（原厂 DefectDetection/IMVSCircleEdgePairInspModu）。
///
/// 端口与参数声明沿用原厂包（IMVSCircleEdgePairInspModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入图像 + 扇环 → 环形分布卡尺各取一对边缘 → 拟合两条同心圆 → 宽度与「宽度合格范围」比较 →
/// 连续超差/缺失卡尺聚合成缺陷框，并汇总宽度统计。
/// 参数键与原生模块一致：StandardInput / FindMode / Edge0Polarity / Edge1Polarity / EdgeStrength /
/// CaliperWidth / RoughMinDis / RoughMaxDis / SizeEnable / RoughMinSize / AreaEnable / RoughMinArea /
/// CaliperHeight / IdeaWidth / HalfKernelSize / CaliperDistTraj / FitConcentricTol / FitCaliperNum /
/// FitRejectNum / FitRejectDist / TrackDistTol。
/// 未迁移输入（屏蔽多边形、位置修正）连接即报错，不静默忽略。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class CircleEdgePairInspModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public CircleEdgePairInspModule(object param)
		: base(param, "IMVSCircleEdgePairInspModu")
	{
	}

	public override void ExecuteModule()
	{
		EnsureUnsupportedInputsAbsent();

		ImageData image = Inputs["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("圆弧对缺陷检测未取到输入图像（InputImage.InImage）");
		}

		bool standardInput = ReadBool("StandardInput");
		AnnulusBox? standard1 = null;
		AnnulusBox? standard2 = null;
		if (standardInput)
		{
			standard1 = ReadAnnulus("Annulus1CenterX", "Annulus1CenterY", "Annulus1InnerRadius",
				"Annulus1OuterRadius", "Annulus1StartAngle", "Annulus1AngleExtend");
			standard2 = ReadAnnulus("Annulus2CenterX", "Annulus2CenterY", "Annulus2InnerRadius",
				"Annulus2OuterRadius", "Annulus2StartAngle", "Annulus2AngleExtend");
		}
		AnnulusBox? roiAnnulus = IsConnected("roiAnnulusOuterRadius")
			? ReadAnnulus("roiAnnulusCenterX", "roiAnnulusCenterY", "roiAnnulusInnerRadius",
				"roiAnnulusOuterRadius", "roiAnnulusStartAngle", "roiAnnulusAngleExtend")
			: (AnnulusBox?)null;

		CircleEdgePairInspOptions options = new CircleEdgePairInspOptions
		{
			FindMode = ReadInt("FindMode"),
			Edge0Polarity = ReadInt("Edge0Polarity"),
			Edge1Polarity = ReadInt("Edge1Polarity"),
			HalfKernelSize = ReadInt("HalfKernelSize"),
			EdgeStrength = ReadInt("EdgeStrength"),
			CaliperHeight = ReadInt("CaliperHeight"),
			CaliperWidth = ReadInt("CaliperWidth"),
			IdeaWidth = ReadInt("IdeaWidth"),
			RoughMinDis = ReadInt("RoughMinDis"),
			RoughMaxDis = ReadInt("RoughMaxDis"),
			SizeEnable = ReadBool("SizeEnable"),
			RoughMinSize = ReadInt("RoughMinSize"),
			AreaEnable = ReadBool("AreaEnable"),
			RoughMinArea = ReadInt("RoughMinArea"),
			CaliperNum = ReadInt("FitCaliperNum"),
			FitRejectNum = ReadInt("FitRejectNum"),
			FitRejectDist = ReadInt("FitRejectDist"),
			ConcentricTol = ReadInt("FitConcentricTol"),
			TrackDistTol = ReadInt("TrackDistTol")
		};

		CircleEdgePairInspResultData result = CircleEdgePairInspAlgorithm.Run(image, standard1, standard2, roiAnnulus, options);
		Publish(result);
	}

	private void EnsureUnsupportedInputsAbsent()
	{
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("圆弧对缺陷检测位置修正（夹具）尚未迁移（Fixture* 输入）");
		}
		string blind = Inputs["InputBlindPolygonString"]?.GetValue(ExecuteCount, 0) as string;
		if (!string.IsNullOrWhiteSpace(blind))
		{
			throw new NotSupportedException("圆弧对缺陷检测屏蔽多边形尚未迁移（InputBlindPolygonString）");
		}
	}

	private void Publish(CircleEdgePairInspResultData result)
	{
		PublishInt("FlawNum", result.Flaws.Count);
		PublishInts("FlawNums", new[] { result.Flaws.Count });

		SevIO detectAnnulusArray = Require("DetectROIAnnulus");
		PublishArray(detectAnnulusArray.Children["DetectROIAnnulusCenterX"], new object[] { (float)result.DetectAnnulus.CenterX });
		PublishArray(detectAnnulusArray.Children["DetectROIAnnulusCenterY"], new object[] { (float)result.DetectAnnulus.CenterY });
		PublishArray(detectAnnulusArray.Children["DetectROIAnnulusInnerRadius"], new object[] { (float)result.DetectAnnulus.InnerRadius });
		PublishArray(detectAnnulusArray.Children["DetectROIAnnulusOuterRadius"], new object[] { (float)result.DetectAnnulus.OuterRadius });
		PublishArray(detectAnnulusArray.Children["DetectROIAnnulusStartAngle"], new object[] { (float)result.DetectAnnulus.StartAngleDeg });
		PublishArray(detectAnnulusArray.Children["DetectROIAnnulusAngleExtend"], new object[] { (float)result.DetectAnnulus.AngleExtentDeg });

		SevIO detectAnnulus = Require("DetectAnnulus");
		PublishArray(detectAnnulus.Children["DetectAnnulusCenterX"], new object[] { (float)result.DetectAnnulus.CenterX });
		PublishArray(detectAnnulus.Children["DetectAnnulusCenterY"], new object[] { (float)result.DetectAnnulus.CenterY });
		PublishArray(detectAnnulus.Children["DetectAnnulusInnerRadius"], new object[] { (float)result.DetectAnnulus.InnerRadius });
		PublishArray(detectAnnulus.Children["DetectAnnulusOuterRadius"], new object[] { (float)result.DetectAnnulus.OuterRadius });
		PublishArray(detectAnnulus.Children["DetectAnnulusStartAngle"], new object[] { (float)result.DetectAnnulus.StartAngleDeg });
		PublishArray(detectAnnulus.Children["DetectAnnulusAngleExtend"], new object[] { (float)result.DetectAnnulus.AngleExtentDeg });

		SevIO flawRect = Require("FlawRect");
		PublishArray(flawRect.Children["FlawCenterX"], Select(result.Flaws, run => run.CenterX));
		PublishArray(flawRect.Children["FlawCenterY"], Select(result.Flaws, run => run.CenterY));
		PublishArray(flawRect.Children["FlawWidth"], Select(result.Flaws, run => run.Width));
		PublishArray(flawRect.Children["FlawHeight"], Select(result.Flaws, run => run.Height));
		PublishArray(flawRect.Children["FlawAngle"], Select(result.Flaws, run => run.AngleDeg));

		PublishInts("FlawRectIndex", Range(result.Flaws.Count));
		PublishFloats("DefectSize", Select(result.Flaws, run => run.Length));
		PublishFloats("DefectArea", Select(result.Flaws, run => run.Area));
		PublishInts("CaliperStart", SelectInt(result.Flaws, run => run.CaliperStart));
		PublishInts("CaliperEnd", SelectInt(result.Flaws, run => run.CaliperEnd));
		PublishInts("DefectType", SelectInt(result.Flaws, run => run.DefectType));

		SevIO detectRois = Require("DetectROIs");
		PublishArray(detectRois.Children["DetectROIsCenterX"], new object[] { (float)result.DetectRoi.CenterX });
		PublishArray(detectRois.Children["DetectROIsCenterY"], new object[] { (float)result.DetectRoi.CenterY });
		PublishArray(detectRois.Children["DetectROIsWidth"], new object[] { (float)result.DetectRoi.Width });
		PublishArray(detectRois.Children["DetectROIsHeight"], new object[] { (float)result.DetectRoi.Height });
		PublishArray(detectRois.Children["DetectROIsAngle"], new object[] { (float)result.DetectRoi.AngleDeg });

		SevIO legacyRoi = Require("ROI");
		PublishArray(legacyRoi.Children["DetectCenterX"], new object[] { (float)result.DetectRoi.CenterX });
		PublishArray(legacyRoi.Children["DetectCenterY"], new object[] { (float)result.DetectRoi.CenterY });
		PublishArray(legacyRoi.Children["DetectWidth"], new object[] { (float)result.DetectRoi.Width });
		PublishArray(legacyRoi.Children["DetectHeight"], new object[] { (float)result.DetectRoi.Height });
		PublishArray(legacyRoi.Children["DetectAngle"], new object[] { (float)result.DetectRoi.AngleDeg });

		PublishEdgePoints("Edge0Point", result, true);
		PublishEdgePoints("Edge1Point", result, false);

		SevIO caliperPoint = Require("Caliper Point");
		PublishArray(caliperPoint.Children["CalipIdeaPointX"], Select(result.Calipers, caliper => caliper.CenterX));
		PublishArray(caliperPoint.Children["CalipIdeaPointY"], Select(result.Calipers, caliper => caliper.CenterY));
		PublishInts("CalipIdeaPointStatus", result.CaliperStatus);
		PublishInt("CalipIdeaPointNum", result.Calipers.Count);
		PublishInts("CalipIdeaPointNums", new[] { result.Calipers.Count });

		SevIO standardCircle = Require("StandardCircle");
		PublishArray(standardCircle.Children["StandardCircleRadius"], SelectRadii(result));
		SevIO standardCirclePoint = standardCircle.Children["StandardCirclePoint"];
		PublishArray(standardCirclePoint.Children["StandardCircleCenterX"], SelectCenters(result, true));
		PublishArray(standardCirclePoint.Children["StandardCircleCenterY"], SelectCenters(result, false));

		SevIO standardAnnulus = Require("StandardAnnulus");
		SevIO standardAnnulusPoint = standardAnnulus.Children["StandardAnnulusCenterPoint"];
		PublishArray(standardAnnulusPoint.Children["StandardAnnulusCenterX"], SelectAnnulusCenters(result, true));
		PublishArray(standardAnnulusPoint.Children["StandardAnnulusCenterY"], SelectAnnulusCenters(result, false));
		PublishArray(standardAnnulus.Children["StandardAnnulusInnerRadius"], SelectAnnulusRadii(result, true));
		PublishArray(standardAnnulus.Children["StandardAnnulusOuterRadius"], SelectAnnulusRadii(result, false));
		PublishArray(standardAnnulus.Children["StandardAnnulusStartAngle"], SelectAnnulusAngles(result, true));
		PublishArray(standardAnnulus.Children["StandardAnnulusAngleExtend"], SelectAnnulusAngles(result, false));

		PublishStatistics(result.Statistics);

		SevIO blindPolygon = Require("BlindPolygon");
		PublishArray(blindPolygon.Children["BlindPolygonPointNum"], Array.Empty<object>());
		SevIO blindPoints = blindPolygon.Children["BlindPolygonPoints"];
		PublishArray(blindPoints.Children["BlindPolygonPointsX"], Array.Empty<object>());
		PublishArray(blindPoints.Children["BlindPolygonPointsY"], Array.Empty<object>());
		PublishArray(Require("BlindPolygonString"), Array.Empty<object>());
	}

	private void PublishEdgePoints(string parent, CircleEdgePairInspResultData result, bool first)
	{
		SevIO port = Require(parent);
		double[] xs = new double[result.Pairs.Count];
		double[] ys = new double[result.Pairs.Count];
		for (int index = 0; index < result.Pairs.Count; index++)
		{
			PairHit pair = result.Pairs[index];
			bool has = first ? pair.Has0 : pair.Has1;
			xs[index] = has ? (first ? pair.X0 : pair.X1) : result.Calipers[index].CenterX;
			ys[index] = has ? (first ? pair.Y0 : pair.Y1) : result.Calipers[index].CenterY;
		}
		string prefix = first ? "Edge0Point" : "Edge1Point";
		PublishArray(port.Children[prefix + "X"], xs);
		PublishArray(port.Children[prefix + "Y"], ys);
		PublishInts(prefix + "Status", first ? result.Edge0Status : result.Edge1Status);
		PublishInt(prefix + "Num", result.Pairs.Count);
		PublishInts(prefix + "Nums", new[] { result.Pairs.Count });
	}

	private static double[] SelectRadii(CircleEdgePairInspResultData result)
	{
		double[] values = new double[result.StandardCircles.Count];
		for (int index = 0; index < values.Length; index++)
		{
			values[index] = result.StandardCircles[index].Radius;
		}
		return values;
	}

	private static double[] SelectCenters(CircleEdgePairInspResultData result, bool xAxis)
	{
		double[] values = new double[result.StandardCircles.Count];
		for (int index = 0; index < values.Length; index++)
		{
			values[index] = xAxis ? result.StandardCircles[index].CenterX : result.StandardCircles[index].CenterY;
		}
		return values;
	}

	private static double[] SelectAnnulusCenters(CircleEdgePairInspResultData result, bool xAxis)
	{
		double[] values = new double[result.StandardAnnuli.Count];
		for (int index = 0; index < values.Length; index++)
		{
			values[index] = xAxis ? result.StandardAnnuli[index].CenterX : result.StandardAnnuli[index].CenterY;
		}
		return values;
	}

	private static double[] SelectAnnulusRadii(CircleEdgePairInspResultData result, bool inner)
	{
		double[] values = new double[result.StandardAnnuli.Count];
		for (int index = 0; index < values.Length; index++)
		{
			values[index] = inner ? result.StandardAnnuli[index].InnerRadius : result.StandardAnnuli[index].OuterRadius;
		}
		return values;
	}

	private static double[] SelectAnnulusAngles(CircleEdgePairInspResultData result, bool start)
	{
		double[] values = new double[result.StandardAnnuli.Count];
		for (int index = 0; index < values.Length; index++)
		{
			values[index] = start ? result.StandardAnnuli[index].StartAngleDeg : result.StandardAnnuli[index].AngleExtentDeg;
		}
		return values;
	}

	private void PublishStatistics(WidthStatistics statistics)
	{
		SevIO arrayPort = Require("DefectGeneralInfos");
		PublishArray(arrayPort.Children["MinWidths"], new object[] { (float)statistics.MinWidth });
		PublishArray(arrayPort.Children["MaxWidths"], new object[] { (float)statistics.MaxWidth });
		PublishArray(arrayPort.Children["AverageWidths"], new object[] { (float)statistics.AverageWidth });
		PublishArray(arrayPort.Children["ApproximateAreas"], new object[] { (float)statistics.ApproximateArea });
		PublishExtreme(arrayPort, "Min", statistics.MinHit, statistics.MinStatus, true);
		PublishExtreme(arrayPort, "Max", statistics.MaxHit, statistics.MaxStatus, true);

		SevIO port = Require("DefectGeneralInfo");
		PublishArray(port.Children["MinWidth"], new object[] { (float)statistics.MinWidth });
		PublishArray(port.Children["MaxWidth"], new object[] { (float)statistics.MaxWidth });
		PublishArray(port.Children["AverageWidth"], new object[] { (float)statistics.AverageWidth });
		PublishArray(port.Children["ApproximateArea"], new object[] { (float)statistics.ApproximateArea });
		PublishExtreme(port, "Min", statistics.MinHit, statistics.MinStatus, false);
		PublishExtreme(port, "Max", statistics.MaxHit, statistics.MaxStatus, false);
	}

	private void PublishExtreme(SevIO port, string prefix, PairHit hit, int status, bool array)
	{
		string suffix = array ? "s" : string.Empty;
		double x0 = hit?.X0 ?? 0;
		double y0 = hit?.Y0 ?? 0;
		double x1 = hit?.X1 ?? 0;
		double y1 = hit?.Y1 ?? 0;
		double score = hit == null ? 0 : (Math.Abs(hit.A0) + Math.Abs(hit.A1)) / 2d;
		double distance = hit?.Width ?? 0;
		SevIO point0 = port.Children[prefix + "EdgePoint0" + suffix];
		SevIO point1 = port.Children[prefix + "EdgePoint1" + suffix];
		PublishArray(point0.Children[prefix + "EdgePoint0" + suffix + "X"], new object[] { (float)x0 });
		PublishArray(point0.Children[prefix + "EdgePoint0" + suffix + "Y"], new object[] { (float)y0 });
		PublishArray(point1.Children[prefix + "EdgePoint1" + suffix + "X"], new object[] { (float)x1 });
		PublishArray(point1.Children[prefix + "EdgePoint1" + suffix + "Y"], new object[] { (float)y1 });
		PublishArray(port.Children[prefix + "EdgePolarity0" + suffix], new object[] { hit?.Polarity0 ?? 0 });
		PublishArray(port.Children[prefix + "EdgePolarity1" + suffix], new object[] { hit?.Polarity1 ?? 0 });
		PublishArray(port.Children[prefix + "EdgeScore" + suffix], new object[] { (float)score });
		PublishArray(port.Children[prefix + "EdgeDistance" + suffix], new object[] { (float)distance });
		PublishArray(port.Children[prefix + "EdgeStatus" + suffix], new object[] { status });
	}

	private AnnulusBox ReadAnnulus(string centerXName, string centerYName, string innerName, string outerName,
		string startName, string extentName)
	{
		return new AnnulusBox(ReadInputDouble(centerXName), ReadInputDouble(centerYName),
			ReadInputDouble(innerName), ReadInputDouble(outerName),
			ReadInputDouble(startName), ReadInputDouble(extentName));
	}

	private static object[] Select(List<DefectRun> runs, Func<DefectRun, double> selector)
	{
		object[] payload = new object[runs.Count];
		for (int index = 0; index < runs.Count; index++)
		{
			payload[index] = (float)selector(runs[index]);
		}
		return payload;
	}

	private static int[] SelectInt(List<DefectRun> runs, Func<DefectRun, int> selector)
	{
		int[] payload = new int[runs.Count];
		for (int index = 0; index < runs.Count; index++)
		{
			payload[index] = selector(runs[index]);
		}
		return payload;
	}

	private static object[] Select(List<CaliperPlacement> calipers, Func<CaliperPlacement, double> selector)
	{
		object[] payload = new object[calipers.Count];
		for (int index = 0; index < calipers.Count; index++)
		{
			payload[index] = (float)selector(calipers[index]);
		}
		return payload;
	}

	private static int[] Range(int count)
	{
		int[] values = new int[count];
		for (int index = 0; index < count; index++)
		{
			values[index] = index;
		}
		return values;
	}

	private void PublishInt(string portName, int value)
	{
		PublishArray(Require(portName), new object[] { value });
	}

	private void PublishInts(string portName, IReadOnlyList<int> values)
	{
		object[] payload = new object[values.Count];
		for (int index = 0; index < values.Count; index++)
		{
			payload[index] = values[index];
		}
		PublishArray(Require(portName), payload);
	}

	private void PublishFloats(string portName, object[] values)
	{
		PublishArray(Require(portName), values);
	}

	private void PublishArray(SevIO port, System.Collections.IEnumerable payload)
	{
		if (port == null)
		{
			throw new InvalidOperationException("圆弧对缺陷检测输出端口缺失（检查 IMVSCircleEdgePairInspModu.xml 声明）");
		}
		object[] values = payload as object[];
		if (values == null)
		{
			List<object> buffer = new List<object>();
			foreach (object value in payload)
			{
				buffer.Add(value);
			}
			values = buffer.ToArray();
		}
		PublishOutputValue(port, values);
	}

	private SevIO Require(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"圆弧对缺陷检测缺少输出端口 {portName}（检查 IMVSCircleEdgePairInspModu.xml 声明）");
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
			throw new InvalidOperationException($"圆弧对缺陷检测输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"圆弧对缺陷检测缺少参数 {key}（检查 IMVSCircleEdgePairInspModuAlgorithm.xml 声明）");
		}
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"圆弧对缺陷检测参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key), MidpointRounding.AwayFromZero);
	}

	private bool ReadBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"圆弧对缺陷检测缺少参数 {key}（检查 IMVSCircleEdgePairInspModuAlgorithm.xml 声明）");
		}
		text = text.Trim();
		if (bool.TryParse(text, out bool value))
		{
			return value;
		}
		if (text == "1")
		{
			return true;
		}
		if (text == "0")
		{
			return false;
		}
		throw new InvalidOperationException($"圆弧对缺陷检测参数 {key} 不是布尔值：{text}");
	}
}
