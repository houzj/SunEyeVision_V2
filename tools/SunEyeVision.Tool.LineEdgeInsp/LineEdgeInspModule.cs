using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.LineEdgeInsp;

/// <summary>
/// 直线边缘缺陷检测模块（原厂 DefectDetection/IMVSLineEdgeInspModu）。
///
/// 端口与参数声明沿用原厂包（IMVSLineEdgeInspModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入图像 + 轨迹（标准输入直线或矩形 ROI）→ N 个卡尺沿轨迹法向求边 → 拟合标准直线 →
/// 偏差超限的边缘点聚合成缺陷框。
/// 参数键与原生模块一致：StandardInput / FindMode / EdgePolarity / HalfKernelSize / EdgeStrength /
/// CaliperHeight / CaliperWidth / CaliperDistTraj / FlawPolarityEnable / RoughMinDis / SizeEnable /
/// RoughMinSize / AreaEnable / RoughMinArea / LineCaliperNum / FitRejectNum / FitRejectDist / TrackDistTol。
/// 未迁移输入（屏蔽多边形、位置修正）连接即报错，不静默忽略。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class LineEdgeInspModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public LineEdgeInspModule(object param)
		: base(param, "IMVSLineEdgeInspModu")
	{
	}

	public override void ExecuteModule()
	{
		EnsureUnsupportedInputsAbsent();

		ImageData image = Inputs["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("直线边缘缺陷检测未取到输入图像（InputImage.InImage）");
		}

		bool standardInput = ReadBool("StandardInput");
		LineSegment? standardLine = null;
		RoiBox? roi = null;
		if (standardInput)
		{
			standardLine = ReadInputLine("LinePointStartX", "LinePointStartY", "LinePointEndX", "LinePointEndY");
		}
		else
		{
			roi = ReadRoi();
		}

		LineEdgeInspOptions options = new LineEdgeInspOptions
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
			CaliperNum = ReadInt("LineCaliperNum"),
			FitRejectNum = ReadInt("FitRejectNum"),
			FitRejectDist = ReadInt("FitRejectDist"),
			TrackDistTol = ReadInt("TrackDistTol")
		};

		LineEdgeInspResultData result = LineEdgeInspAlgorithm.Run(image, standardLine, roi, options);
		Publish(result);
	}

	private void EnsureUnsupportedInputsAbsent()
	{
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("直线边缘缺陷检测位置修正（夹具）尚未迁移（Fixture* 输入）");
		}
		string blind = Inputs["InputBlindPolygonString"]?.GetValue(ExecuteCount, 0) as string;
		if (!string.IsNullOrWhiteSpace(blind))
		{
			throw new NotSupportedException("直线边缘缺陷检测屏蔽多边形尚未迁移（InputBlindPolygonString）");
		}
	}

	private void Publish(LineEdgeInspResultData result)
	{
		PublishIntScalar("FlawNum", result.Flaws.Count);
		PublishIntArray("FlawNums", new[] { result.Flaws.Count });

		SevIO flawRect = Require("FlawRect");
		PublishArray(flawRect.Children["FlawCenterX"], Floats(result.Flaws, run => run.CenterX));
		PublishArray(flawRect.Children["FlawCenterY"], Floats(result.Flaws, run => run.CenterY));
		PublishArray(flawRect.Children["FlawWidth"], Floats(result.Flaws, run => run.Width));
		PublishArray(flawRect.Children["FlawHeight"], Floats(result.Flaws, run => run.Height));
		PublishArray(flawRect.Children["FlawAngle"], Floats(result.Flaws, run => run.AngleDeg));

		PublishIntArray("FlawRectIndex", Range(result.Flaws.Count));
		PublishFloatArray("DefectSize", Floats(result.Flaws, run => run.Length));
		PublishFloatArray("DefectArea", Floats(result.Flaws, run => run.Area));
		PublishIntArray("CaliperStart", Flaws(result.Flaws, run => run.CaliperStart));
		PublishIntArray("CaliperEnd", Flaws(result.Flaws, run => run.CaliperEnd));
		PublishIntArray("DefectType", Flaws(result.Flaws, run => run.DefectType));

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
		PublishArray(edgePoints.Children["EdgePointX"], Floats(result.Edges, hit => hit.X));
		PublishArray(edgePoints.Children["EdgePointY"], Floats(result.Edges, hit => hit.Y));
		PublishIntArray("EdgePointStatus", result.EdgeStatus);
		PublishIntScalar("EdgePointNum", result.Edges.Count);
		PublishIntArray("EdgePointNums", new[] { result.Edges.Count });

		SevIO caliperPoint = Require("Caliper Point");
		PublishArray(caliperPoint.Children["CalipIdeaPointX"], Floats(result.Calipers, caliper => caliper.CenterX));
		PublishArray(caliperPoint.Children["CalipIdeaPointY"], Floats(result.Calipers, caliper => caliper.CenterY));
		PublishIntArray("CalipIdeaPointStatus", result.CaliperStatus);
		PublishIntScalar("CalipIdeaPointNum", result.Calipers.Count);
		PublishIntArray("CalipIdeaPointNums", new[] { result.Calipers.Count });

		SevIO caliperBox = Require("CaliperBox");
		PublishArray(caliperBox.Children["CaliperCenterX"], Floats(result.Calipers, caliper => caliper.CenterX));
		PublishArray(caliperBox.Children["CaliperCenterY"], Floats(result.Calipers, caliper => caliper.CenterY));
		PublishArray(caliperBox.Children["CaliperWidth"], Floats(result.Calipers, caliper => caliper.Width));
		PublishArray(caliperBox.Children["CaliperHeight"], Floats(result.Calipers, caliper => caliper.Height));
		PublishArray(caliperBox.Children["CaliperAngle"], Floats(result.Calipers, caliper => caliper.AngleDeg));

		SevIO standardLine = Require("StandardLine");
		PublishArray(standardLine.Children["StandardLinePointStartX"], new object[] { (float)result.StandardLine.StartX });
		PublishArray(standardLine.Children["StandardLinePointStartY"], new object[] { (float)result.StandardLine.StartY });
		PublishArray(standardLine.Children["StandardLinePointEndX"], new object[] { (float)result.StandardLine.EndX });
		PublishArray(standardLine.Children["StandardLinePointEndY"], new object[] { (float)result.StandardLine.EndY });
		PublishScalar("StandardLineAngle", result.StandardLineAngle);

		SevIO blindPolygon = Require("BlindPolygon");
		PublishArray(blindPolygon.Children["BlindPolygonPointNum"], Array.Empty<object>());
		SevIO blindPoints = blindPolygon.Children["BlindPolygonPoints"];
		PublishArray(blindPoints.Children["BlindPolygonPointsX"], Array.Empty<object>());
		PublishArray(blindPoints.Children["BlindPolygonPointsY"], Array.Empty<object>());
		PublishArray(Require("BlindPolygonString"), Array.Empty<object>());
	}

	private LineSegment ReadInputLine(string startXName, string startYName, string endXName, string endYName)
	{
		return new LineSegment(
			ReadInputDouble(startXName),
			ReadInputDouble(startYName),
			ReadInputDouble(endXName),
			ReadInputDouble(endYName));
	}

	private RoiBox? ReadRoi()
	{
		if (!IsConnected("roiwidth"))
		{
			return null;
		}
		double angle = IsConnected("roiangle") ? ReadInputDouble("roiangle") : 0d;
		return new RoiBox(ReadInputDouble("roicenterx"), ReadInputDouble("roicentery"),
			ReadInputDouble("roiwidth"), ReadInputDouble("roiheight"), angle);
	}

	private static double[] Floats(List<DefectRun> runs, Func<DefectRun, double> selector)
	{
		double[] values = new double[runs.Count];
		for (int index = 0; index < runs.Count; index++)
		{
			values[index] = selector(runs[index]);
		}
		return values;
	}

	private static double[] Floats(List<EdgeHit> edges, Func<EdgeHit, double> selector)
	{
		double[] values = new double[edges.Count];
		for (int index = 0; index < edges.Count; index++)
		{
			values[index] = selector(edges[index]);
		}
		return values;
	}

	private static double[] Floats(List<CaliperPlacement> calipers, Func<CaliperPlacement, double> selector)
	{
		double[] values = new double[calipers.Count];
		for (int index = 0; index < calipers.Count; index++)
		{
			values[index] = selector(calipers[index]);
		}
		return values;
	}

	private static int[] Flaws(List<DefectRun> runs, Func<DefectRun, int> selector)
	{
		int[] values = new int[runs.Count];
		for (int index = 0; index < runs.Count; index++)
		{
			values[index] = selector(runs[index]);
		}
		return values;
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

	private void PublishScalar(string portName, double value)
	{
		PublishArray(Require(portName), new object[] { (float)value });
	}

	private void PublishIntScalar(string portName, int value)
	{
		PublishArray(Require(portName), new object[] { value });
	}

	private void PublishFloatArray(string portName, double[] values)
	{
		object[] payload = new object[values.Length];
		for (int index = 0; index < values.Length; index++)
		{
			payload[index] = (float)values[index];
		}
		PublishArray(Require(portName), payload);
	}

	private void PublishIntArray(string portName, IReadOnlyList<int> values)
	{
		object[] payload = new object[values.Count];
		for (int index = 0; index < values.Count; index++)
		{
			payload[index] = values[index];
		}
		PublishArray(Require(portName), payload);
	}

	private void PublishArray(SevIO port, System.Collections.IEnumerable payload)
	{
		if (port == null)
		{
			throw new InvalidOperationException("直线边缘缺陷检测输出端口缺失（检查 IMVSLineEdgeInspModu.xml 声明）");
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
			$"直线边缘缺陷检测缺少输出端口 {portName}（检查 IMVSLineEdgeInspModu.xml 声明）");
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
			throw new InvalidOperationException($"直线边缘缺陷检测输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"直线边缘缺陷检测缺少参数 {key}（检查 IMVSLineEdgeInspModuAlgorithm.xml 声明）");
		}
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"直线边缘缺陷检测参数 {key} 取值无法解析：{text}");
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
			throw new InvalidOperationException($"直线边缘缺陷检测缺少参数 {key}（检查 IMVSLineEdgeInspModuAlgorithm.xml 声明）");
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
		throw new InvalidOperationException($"直线边缘缺陷检测参数 {key} 不是布尔值：{text}");
	}
}
