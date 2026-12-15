using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;
using PlatformRoiBox = SunEyeVision.PlatformSDKCS.RoiBox;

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

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c>、屏蔽区读 <c>ExternRoiType</c> 的二进制，
	/// 参数不存在时 ROISelecter 读失败并置 GetParamErro，界面上就是黄框
	/// （ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=False（IMVSLineEdgeInspModuAlgorithmTab.xml），不能写全屏头 [1][0]；
	/// 按包内 IMVSLineEdgeInspModuAlgorithm.xml 的 RoiType 默认值 "0 Box 0.5 0.5 1.0 1.0 0.0"
	/// 写一条 Box 条目（bRoiType=2、bVersion=0 + 5 个归一化 float）。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Box");
		if (roi.TryReadRoiBinary() == null)
		{
			WriteBinaryParam(param, "RoiType", SevRoiCodec.BuildEntry(new PlatformRoiBox
			{
				bRoiType = (byte)RoiType.ROI_TYPE_BOX,
				bVersion = 0,
				fCenterX = 0.5f,
				fCenterY = 0.5f,
				fWidth = 1f,
				fHeight = 1f,
				fAngle = 0f,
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
			if (roi == null)
			{
				roi = ReadParamRoi(image.Width, image.Height);
			}
			if (roi == null)
			{
				throw new InvalidOperationException(
					"直线边缘缺陷检测未取到检测区域：未启用标准输入，也没有继承 ROI（roi* 输入）或参数页 ROI（RoiType）");
			}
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

		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		Func<double, double, bool> isBlindArea = blindAreas.Count == 0
			? null
			: (x, y) => IsInAnyPolygon(x, y, blindAreas);
		LineEdgeInspResultData result = LineEdgeInspAlgorithm.Run(image, standardLine, roi, options, isBlindArea);
		Publish(result);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	private void EnsureUnsupportedInputsAbsent()
	{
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

	/// <summary>
	/// 读参数页绘制的 ROI（二进制参数 <c>RoiType</c>）。
	/// 原厂同一份声明类：<c>ModuRoiManager = new LineEdgeInspRoiManager(this, "RoiType", "Box LineCaliper")</c>
	/// （IMVSLineEdgeInspModuCs.decompiled.cs:493），允许 Box 与 LineCaliper 两种；
	/// Box 归一化存储（中心/宽高 ÷ 图像宽高），由 <c>RoiManager.SetDrawRoi(RectBox, imgWidth, imgHeight)</c> 写入。
	/// 本工具算法入口只接受矩形区域，LineCaliper 形状显式拒绝，不猜换算。
	/// </summary>
	private RoiBox? ReadParamRoi(int imageWidth, int imageHeight)
	{
		if (imageWidth <= 0 || imageHeight <= 0)
		{
			throw new InvalidOperationException($"直线边缘缺陷检测图像尺寸无效：{imageWidth}x{imageHeight}");
		}
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length == 0)
		{
			return null;
		}
		foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
		{
			if (entry[0] == (byte)RoiType.ROI_TYPE_BOX)
			{
				PlatformRoiBox box = SevRoiCodec.ToStructure<PlatformRoiBox>(entry);
				return new RoiBox(box.fCenterX * imageWidth, box.fCenterY * imageHeight,
					box.fWidth * imageWidth, box.fHeight * imageHeight, box.fAngle);
			}
			if (entry[0] == (byte)RoiType.ROI_TYPE_LINECALIPER)
			{
				throw new NotSupportedException(
					"直线边缘缺陷检测参数页 ROI 选「直线卡尺」尚未迁移（RoiType=LineCaliper），当前只支持矩形 ROI");
			}
		}
		return null;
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
