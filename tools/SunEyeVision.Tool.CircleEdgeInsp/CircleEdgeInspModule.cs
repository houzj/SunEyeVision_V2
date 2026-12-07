using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.CircleEdgeInsp;

/// <summary>
/// 圆弧边缘缺陷检测模块（原厂 DefectDetection/IMVSCircleEdgeInspModu）。
///
/// 端口与参数声明沿用原厂包（IMVSCircleEdgeInspModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入图像 + 扇环（标准输入的圆环或绘制的 ROI 扇环）→ 环形分布 N 个卡尺 → 每卡尺沿径向取一个边缘点 →
/// 拟合标准圆 → 径向偏差超限的边缘点聚合成缺陷框。
/// 参数键与原生模块一致：StandardInput / FindMode / EdgePolarity / HalfKernelSize / EdgeStrength /
/// CaliperHeight / CaliperWidth / CaliperDistTraj / FlawPolarityEnable / RoughMinDis / SizeEnable /
/// RoughMinSize / AreaEnable / RoughMinArea / CircleCaliperNum / FitRejectNum / FitRejectDist / TrackDistTol。
/// 未迁移输入（屏蔽多边形、位置修正）连接即报错，不静默忽略。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class CircleEdgeInspModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public CircleEdgeInspModule(object param)
		: base(param, "IMVSCircleEdgeInspModu")
	{
	}

	public override void ExecuteModule()
	{
		EnsureUnsupportedInputsAbsent();

		ImageData image = Inputs["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("圆弧边缘缺陷检测未取到输入图像（InputImage.InImage）");
		}

		bool standardInput = ReadBool("StandardInput");
		AnnulusBox? standardAnnulus = null;
		AnnulusBox? roiAnnulus = null;
		if (standardInput)
		{
			standardAnnulus = ReadAnnulus("AnnulusCenterX", "AnnulusCenterY", "AnnulusInnerRadius",
				"AnnulusOuterRadius", "AnnulusStartAngle", "AnnulusAngleExtend");
		}
		else
		{
			roiAnnulus = IsConnected("roiAnnulusOuterRadius")
				? ReadAnnulus("roiAnnulusCenterX", "roiAnnulusCenterY", "roiAnnulusInnerRadius",
					"roiAnnulusOuterRadius", "roiAnnulusStartAngle", "roiAnnulusAngleExtend")
				: (AnnulusBox?)null;
		}

		CircleEdgeInspOptions options = new CircleEdgeInspOptions
		{
			FindMode = ReadInt("FindMode"),
			EdgePolarity = ReadInt("EdgePolarity"),
			HalfKernelSize = ReadInt("HalfKernelSize"),
			EdgeStrength = ReadInt("EdgeStrength"),
			CaliperHeight = ReadInt("CaliperHeight"),
			CaliperWidth = ReadInt("CaliperWidth"),
			FlawPolarityEnable = ReadInt("FlawPolarityEnable"),
			RoughMinDis = ReadInt("RoughMinDis"),
			SizeEnable = ReadBool("SizeEnable"),
			RoughMinSize = ReadInt("RoughMinSize"),
			AreaEnable = ReadBool("AreaEnable"),
			RoughMinArea = ReadInt("RoughMinArea"),
			CaliperNum = ReadInt("CircleCaliperNum"),
			FitRejectNum = ReadInt("FitRejectNum"),
			FitRejectDist = ReadInt("FitRejectDist"),
			TrackDistTol = ReadInt("TrackDistTol")
		};

		CircleEdgeInspResultData result = CircleEdgeInspAlgorithm.Run(image, standardAnnulus, roiAnnulus, options);
		Publish(result);
	}

	private void EnsureUnsupportedInputsAbsent()
	{
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("圆弧边缘缺陷检测位置修正（夹具）尚未迁移（Fixture* 输入）");
		}
		string blind = Inputs["InputBlindPolygonString"]?.GetValue(ExecuteCount, 0) as string;
		if (!string.IsNullOrWhiteSpace(blind))
		{
			throw new NotSupportedException("圆弧边缘缺陷检测屏蔽多边形尚未迁移（InputBlindPolygonString）");
		}
	}

	private void Publish(CircleEdgeInspResultData result)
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

		SevIO edgePoints = Require("EdgePoints");
		PublishArray(edgePoints.Children["EdgePointX"], Select(result.Edges, hit => hit.X));
		PublishArray(edgePoints.Children["EdgePointY"], Select(result.Edges, hit => hit.Y));
		PublishInts("EdgePointStatus", result.EdgeStatus);
		PublishInt("EdgePointNum", result.Edges.Count);
		PublishInts("EdgePointNums", new[] { result.Edges.Count });

		SevIO caliperPoint = Require("Caliper Point");
		PublishArray(caliperPoint.Children["CalipIdeaPointX"], Select(result.Calipers, caliper => caliper.CenterX));
		PublishArray(caliperPoint.Children["CalipIdeaPointY"], Select(result.Calipers, caliper => caliper.CenterY));
		PublishInts("CalipIdeaPointStatus", result.CaliperStatus);
		PublishInt("CalipIdeaPointNum", result.Calipers.Count);
		PublishInts("CalipIdeaPointNums", new[] { result.Calipers.Count });

		SevIO standardCircle = Require("StandardCircle");
		PublishArray(standardCircle.Children["StandardCircleRadius"], new object[] { (float)result.StandardCircle.Radius });
		SevIO standardCirclePoint = standardCircle.Children["StandardCirclePoint"];
		PublishArray(standardCirclePoint.Children["StandardCircleCenterX"], new object[] { (float)result.StandardCircle.CenterX });
		PublishArray(standardCirclePoint.Children["StandardCircleCenterY"], new object[] { (float)result.StandardCircle.CenterY });

		SevIO standardAnnulus = Require("StandardAnnulus");
		SevIO standardAnnulusPoint = standardAnnulus.Children["StandardAnnulusCenterPoint"];
		PublishArray(standardAnnulusPoint.Children["StandardAnnulusCenterX"], new object[] { (float)result.StandardAnnulus.CenterX });
		PublishArray(standardAnnulusPoint.Children["StandardAnnulusCenterY"], new object[] { (float)result.StandardAnnulus.CenterY });
		PublishArray(standardAnnulus.Children["StandardAnnulusInnerRadius"], new object[] { (float)result.StandardAnnulus.InnerRadius });
		PublishArray(standardAnnulus.Children["StandardAnnulusOuterRadius"], new object[] { (float)result.StandardAnnulus.OuterRadius });
		PublishArray(standardAnnulus.Children["StandardAnnulusStartAngle"], new object[] { (float)result.StandardAnnulus.StartAngleDeg });
		PublishArray(standardAnnulus.Children["StandardAnnulusAngleExtend"], new object[] { (float)result.StandardAnnulus.AngleExtentDeg });

		SevIO blindPolygon = Require("BlindPolygon");
		PublishArray(blindPolygon.Children["BlindPolygonPointNum"], Array.Empty<object>());
		SevIO blindPoints = blindPolygon.Children["BlindPolygonPoints"];
		PublishArray(blindPoints.Children["BlindPolygonPointsX"], Array.Empty<object>());
		PublishArray(blindPoints.Children["BlindPolygonPointsY"], Array.Empty<object>());
		PublishArray(Require("BlindPolygonString"), Array.Empty<object>());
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

	private static object[] Select(List<EdgeHit> edges, Func<EdgeHit, double> selector)
	{
		object[] payload = new object[edges.Count];
		for (int index = 0; index < edges.Count; index++)
		{
			payload[index] = (float)selector(edges[index]);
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
			throw new InvalidOperationException("圆弧边缘缺陷检测输出端口缺失（检查 IMVSCircleEdgeInspModu.xml 声明）");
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
			$"圆弧边缘缺陷检测缺少输出端口 {portName}（检查 IMVSCircleEdgeInspModu.xml 声明）");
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
			throw new InvalidOperationException($"圆弧边缘缺陷检测输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"圆弧边缘缺陷检测缺少参数 {key}（检查 IMVSCircleEdgeInspModuAlgorithm.xml 声明）");
		}
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"圆弧边缘缺陷检测参数 {key} 取值无法解析：{text}");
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
			throw new InvalidOperationException($"圆弧边缘缺陷检测缺少参数 {key}（检查 IMVSCircleEdgeInspModuAlgorithm.xml 声明）");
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
		throw new InvalidOperationException($"圆弧边缘缺陷检测参数 {key} 不是布尔值：{text}");
	}
}
