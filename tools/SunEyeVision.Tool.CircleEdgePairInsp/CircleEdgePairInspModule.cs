using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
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

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c>、屏蔽区读 <c>ExternRoiType</c> 的二进制，
	/// 参数不存在时 ROISelecter 读失败并置 GetParamErro，界面上就是黄框
	/// （ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=False（IMVSCircleEdgePairInspModuAlgorithmTab.xml），不能写全屏头 [1][0]；
	/// 按包内 IMVSCircleEdgePairInspModuAlgorithm.xml 的 RoiType 默认值 "0 SectorRing 0.5 0.5 0.1 0.3 0.0 0.0"
	/// 写一条扇环条目（bRoiType=3、bVersion=0 + 圆心/内外半径/起止角 6 个归一化 float）。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "SectorRing Sector");
		if (roi.TryReadRoiBinary() == null)
		{
			WriteBinaryParam(param, "RoiType", SevRoiCodec.BuildEntry(new RoiAnnulus
			{
				bRoiType = (byte)RoiType.ROI_TYPE_ANNULUS,
				bVersion = 0,
				stCenterPoint = new RoiPoint { fX = 0.5f, fY = 0.5f },
				fInnerRadius = 0.1f,
				fOuterRadius = 0.3f,
				fStartAngle = 0f,
				fEndAngle = 0f,
			}));
		}
		RoiManager blind = new RoiManager(param, "ExternRoiType", "Polygon");
		if (blind.TryReadRoiBinary() == null)
		{
			// [0][0]：ROIType.Avoid + 条目数 0，表示「未绘制屏蔽区」（与已验证工具同口径）。
			WriteBinaryParam(param, "ExternRoiType", new byte[2]);
		}
	}

	/// <summary>经 SDK seam 写二进制参数（双进程下转发服务端引擎参数表），写入失败直接抛，不静默吞掉。</summary>
	private static void WriteBinaryParam(CModuleParamBase param, string name, byte[] data)
	{
		IntPtr buffer = Marshal.AllocHGlobal(data.Length);
		try
		{
			Marshal.Copy(data, 0, buffer, data.Length);
			int code = param.SetBinaryData(name, buffer, (uint)data.Length);
			if (code != 0)
			{
				throw new SevCoreException(code);
			}
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	public override void ExecuteModule()
	{
		EnsureUnsupportedInputsAbsent();

		ImageData image = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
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
		if (roiAnnulus == null)
		{
			roiAnnulus = ReadParamAnnulus(image.Width, image.Height);
		}
		if (roiAnnulus == null)
		{
			throw new InvalidOperationException(
				"圆弧对缺陷检测未取到检测区域：既没有继承 ROI（roiAnnulus* 输入）也没有参数页 ROI（RoiType）");
		}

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

		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		Func<double, double, bool> isBlindArea = blindAreas.Count == 0
			? null
			: (x, y) => IsInAnyPolygon(x, y, blindAreas);
		CircleEdgePairInspResultData result = CircleEdgePairInspAlgorithm.Run(image, standard1, standard2, roiAnnulus, options, isBlindArea);
		Publish(result);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	private void EnsureUnsupportedInputsAbsent()
	{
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
	}

	/// <summary>
	/// 读屏蔽区多边形（<c>ExternRoiType</c>）：ROISelecter 写回归一化坐标
	/// （ROISelecter.cs:2585-2610 → <c>GetNormalizeParseBytes</c>），按图像尺寸换算为像素。
	/// 未绘制屏蔽区时参数为 2 字节空头（[0][0]），解析结果为零条多边形。
	/// </summary>
	/// <summary>
	/// 读上游屏蔽区（<c>InputBlindPolygonString</c>）。口径来自原厂 IMVSBinaryModu.dll
	/// <c>FUN_18001bb20 @0x18001bb20</c>：端口按索引取字符串数组（每个元素一个多边形），
	/// 元素内是逗号分隔的扁平坐标 X0,Y0,X1,Y1,...；坐标必须成对（奇数即返回 0xe000030b）、
	/// 单个多边形最多 32 点、最多 64 个多边形，坐标为像素值（atof 直接取用，无归一化换算）。
	/// </summary>
	private List<(float[] Xs, float[] Ys)> ReadInheritedBlindAreas()
	{
		List<(float[] Xs, float[] Ys)> areas = new();
		SevIO port = Inputs["InputBlindPolygonString"];
		if (port?.RelateIO == null)
		{
			return areas;
		}
		int count = port.GetCurValueCount();
		if (count == 0)
		{
			if (port.GetValue(ExecuteCount, 0) is string single && !string.IsNullOrWhiteSpace(single))
			{
				areas.Add(ParseInheritedBlindArea(single));
			}
			return areas;
		}
		if (count > 64)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串数量 {count} 超过原厂上限 64");
		}
		for (int i = 0; i < count; i++)
		{
			if (port.GetValue(ExecuteCount, i) is string text && !string.IsNullOrWhiteSpace(text))
			{
				areas.Add(ParseInheritedBlindArea(text));
			}
		}
		return areas;
	}

	private static (float[] Xs, float[] Ys) ParseInheritedBlindArea(string text)
	{
		string[] tokens = text.Split(',');
		if (tokens.Length % 2 != 0)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串坐标不成对（{tokens.Length} 个数值）：{text}");
		}
		int points = tokens.Length / 2;
		if (points < 3)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串多边形点数不足 3（{points}）：{text}");
		}
		if (points > 32)
		{
			throw new InvalidOperationException($"上游屏蔽区字符串多边形点数超过原厂上限 32（{points}）：{text}");
		}
		float[] xs = new float[points];
		float[] ys = new float[points];
		for (int i = 0; i < points; i++)
		{
			xs[i] = ParseInheritedCoordinate(tokens[i * 2], text);
			ys[i] = ParseInheritedCoordinate(tokens[i * 2 + 1], text);
		}
		return (xs, ys);
	}

	private static float ParseInheritedCoordinate(string token, string source)
	{
		if (!float.TryParse(token.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			throw new InvalidOperationException($"上游屏蔽区字符串含无法解析的坐标 \"{token}\"：{source}");
		}
		return value;
	}

	private List<(float[] Xs, float[] Ys)> ReadBlindAreas(int width, int height)
	{
		List<(float[] Xs, float[] Ys)> areas = new();
		if (TryGetBinaryParam("ExternRoiType", out byte[] data) && data != null && data.Length > 0)
		{
			foreach (RoiPolygon polygon in SevRoiCodec.ParseBlindAreas(data))
			{
				int count = (int)polygon.nVertexNum;
				if (count < 3)
				{
					continue;
				}
				float[] xs = new float[count];
				float[] ys = new float[count];
				for (int i = 0; i < count; i++)
				{
					xs[i] = polygon.stVertexPoints[i].fX * width;
					ys[i] = polygon.stVertexPoints[i].fY * height;
				}
				areas.Add((xs, ys));
			}
		}
		areas.AddRange(ReadInheritedBlindAreas());
		return areas;
	}

	private static bool IsInAnyPolygon(double x, double y, List<(float[] Xs, float[] Ys)> areas)
	{
		foreach ((float[] xs, float[] ys) in areas)
		{
			if (IsInPolygon(x, y, xs, ys))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>奇偶射线法（与 HALCON select_region_point 的闭合多边形口径一致）。</summary>
	private static bool IsInPolygon(double x, double y, float[] xs, float[] ys)
	{
		bool inside = false;
		for (int i = 0, j = xs.Length - 1; i < xs.Length; j = i++)
		{
			if ((ys[i] > y) != (ys[j] > y) &&
				x < (xs[j] - xs[i]) * (y - ys[i]) / (ys[j] - ys[i]) + xs[i])
			{
				inside = !inside;
			}
		}
		return inside;
	}

	/// <summary>发布屏蔽区结果端口（多边形点数 / 顶点 X-Y / 字符串）。</summary>
	private void PublishBlindAreas(List<(float[] Xs, float[] Ys)> areas)
	{
		SevIO blindPolygon = Require("BlindPolygon");
		int total = 0;
		foreach ((float[] xs, _) in areas)
		{
			total += xs.Length;
		}
		float[] allXs = new float[total];
		float[] allYs = new float[total];
		object[] pointNums = new object[areas.Count];
		object[] xsByPolygon = new object[areas.Count];
		object[] ysByPolygon = new object[areas.Count];
		object[] strings = new object[areas.Count];
		int offset = 0;
		for (int i = 0; i < areas.Count; i++)
		{
			(float[] xs, float[] ys) = areas[i];
			Array.Copy(xs, 0, allXs, offset, xs.Length);
			Array.Copy(ys, 0, allYs, offset, ys.Length);
			offset += xs.Length;
			pointNums[i] = xs.Length;
			xsByPolygon[i] = xs;
			ysByPolygon[i] = ys;
			strings[i] = FormatPolygonString(xs, ys);
		}
		PublishArray(blindPolygon.Children["BlindPolygonPointNum"], pointNums);
		SevIO blindPoints = blindPolygon.Children["BlindPolygonPoints"];
		PublishArray(blindPoints.Children["BlindPolygonPointsX"], xsByPolygon);
		PublishArray(blindPoints.Children["BlindPolygonPointsY"], ysByPolygon);
		PublishArray(Require("BlindPolygonString"), strings);
	}

	private static string FormatPolygonString(float[] xs, float[] ys)
	{
		string[] pairs = new string[xs.Length];
		for (int i = 0; i < xs.Length; i++)
		{
			pairs[i] = xs[i].ToString("0.###", CultureInfo.InvariantCulture) + "," + ys[i].ToString("0.###", CultureInfo.InvariantCulture);
		}
		return string.Join(",", pairs);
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

	/// <summary>
	/// 读参数页绘制的 ROI（二进制参数 <c>RoiType</c>）。
	/// 原厂同一份声明类：<c>ModuRoiManager = new CircleEdgePairInspRoiManager(this, "RoiType", "SectorRing Sector SectorCaliper")</c>
	/// （IMVSCircleEdgePairInspModuCs.decompiled.cs:493）；扇形环归一化存储（中心 ÷ 宽高、半径 ÷ 图像宽）。
	/// 算法入口只接受扇形环，SectorCaliper 等形状显式拒绝。
	/// </summary>
	private AnnulusBox? ReadParamAnnulus(int imageWidth, int imageHeight)
	{
		if (imageWidth <= 0 || imageHeight <= 0)
		{
			throw new InvalidOperationException($"圆弧对缺陷检测图像尺寸无效：{imageWidth}x{imageHeight}");
		}
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length == 0)
		{
			return null;
		}
		foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
		{
			if (entry[0] == (byte)RoiType.ROI_TYPE_ANNULUS)
			{
				RoiAnnulus annulus = SevRoiCodec.ToStructure<RoiAnnulus>(entry);
				return new AnnulusBox(annulus.stCenterPoint.fX * imageWidth, annulus.stCenterPoint.fY * imageHeight,
					annulus.fInnerRadius * imageWidth, annulus.fOuterRadius * imageWidth,
					annulus.fStartAngle, annulus.fEndAngle - annulus.fStartAngle);
			}
			if (entry[0] == (byte)RoiType.ROI_TYPE_SECTORCALIPER)
			{
				throw new NotSupportedException(
					"圆弧对缺陷检测参数页 ROI 选「扇形卡尺」尚未迁移（RoiType=SectorCaliper），当前只支持扇形环");
			}
		}
		return null;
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
