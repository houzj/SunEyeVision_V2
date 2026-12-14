using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;
using PlatformRoiBox = SunEyeVision.PlatformSDKCS.RoiBox;

namespace SunEyeVision.Tool.CaliperCorner;

/// <summary>
/// 边缘交点模块（原厂 Location/IMVSCaliperCornerModu）。
/// 职责：读输入端口 → 两个检测区卡尺求边并拟合直线 → 交点/交角 → 发布输出端口；
/// 参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class CaliperCornerModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public CaliperCornerModule(object param)
		: base(param, "IMVSCaliperCornerModu")
	{
	}

	/// <summary>
	/// 创建后钩子：写入 DoubleBox 默认检测区（两条归一化 Box，中心 0.5/0.5、宽高 1/1、角度 0）。
	/// 证据：包内 IMVSCaliperCornerModuAlgorithm.xml:99-102 的 RoiType 默认值
	/// <c>0 Box 0.5 0.5 1.0 1.0 0.0 DoubleBox 0.5 0.5 1.0 1.0 0.0 0.5 0.5 1.0 1.0 0.0</c>；
	/// 参数页 ROISelection 为 <c>SeqBox DoubleBox</c> 且 FullScreenEnable=False
	/// （IMVSCaliperCornerModuAlgorithmTab.xml:20-28），不能写全屏头 [1][0]。
	/// 条目二进制布局：每条 22 字节（0x02 + 版本 0 + 5×float），见
	/// framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/RoiParamExtern.cs:11-27。
	/// 仅当参数不存在时写，重开方案不覆盖用户设置。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CaliperCornerParam toolParam = new CaliperCornerParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			WriteBinaryParam(toolParam, toolParam.RoiManager.RoiName, BuildDefaultDoubleBox());
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
	}

	/// <summary>执行：输入图像 + 两个检测区 → 卡尺求边 → 直线拟合 → 交点/交角 → 发布结果。</summary>
	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		CaliperCornerOptions options = ReadOptions();
		CaliperCornerBox box1 = ReadRoiBox("InputROI1", image, "Roi1", "ROI1", 1);
		CaliperCornerBox box2 = ReadRoiBox("InputROI2", image, "Roi2", "ROI2", 2);

		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		Func<double, double, bool> isBlindArea = blindAreas.Count == 0
			? null
			: (x, y) => IsInAnyPolygon(x, y, blindAreas);

		long started = Stopwatch.GetTimestamp();
		CaliperCornerOutcome outcome = CaliperCornerAlgorithm.Run(image, box1, box2, options, isBlindArea);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, box1, box2, runTime);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（framework/SunEyeVision.Core/Sev.Core/SevIO.cs:1322-1324）。
	/// </summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"边缘交点缺少输入端口 InputImage（检查 IMVSCaliperCornerModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"边缘交点缺少输入端口 InputImage/InImage（检查 IMVSCaliperCornerModu.xml 声明）");
		object raw = leaf.GetValue(ExecuteCount, 0);
		if (raw is ImageData direct && direct.ImageBuffer != null && direct.Width > 0 && direct.Height > 0)
		{
			return direct;
		}
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			byte[] buffer = chunk.GetData();
			int width = ReadLeafInt("InputImage", "InImageWidth");
			int height = ReadLeafInt("InputImage", "InImageHeight");
			int pixelFormat = ReadLeafInt("InputImage", "InImagePixelFormat");
			if (buffer == null || buffer.Length == 0 || width <= 0 || height <= 0)
			{
				throw new InvalidOperationException(
					$"边缘交点未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
					$"尺寸={width}x{height}，像素格式={pixelFormat}");
			}
			return new ImageData
			{
				ImageBuffer = buffer,
				Size = buffer.Length,
				Width = width,
				Height = height,
				PixelFormat = ImageData.GetPixelFormatByProtocol((uint)pixelFormat),
				DetailedPixelFormat = (uint)pixelFormat
			};
		}
		throw new InvalidOperationException(
			$"边缘交点未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private double ReadInputDouble(string leafName, double fallback)
	{
		object value = Inputs[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private bool IsConnected(string name)
	{
		return Inputs[name]?.RelateIO != null;
	}

	/// <summary>
	/// 生效检测区：输入端口（继承）优先，其次参数页绘制值。继承端口叶子名取自模块声明
	/// （IMVSCaliperCornerModu.xml:47-72：Roi1CenterX/Roi1CenterY/Roi1Width/Roi1Height/Roi1Angle）。
	/// 归一化二进制按图像宽高换算为像素（RoiParamExtern.cs:11-27）。
	/// </summary>
	private CaliperCornerBox ReadRoiBox(string portName, ImageData image, string leafPrefix, string label, int index)
	{
		string centerXName = leafPrefix + "CenterX";
		string centerYName = leafPrefix + "CenterY";
		string widthName = leafPrefix + "Width";
		string heightName = leafPrefix + "Height";
		string angleName = leafPrefix + "Angle";
		if (IsConnected(centerXName) || IsConnected(widthName) || IsConnected(heightName))
		{
			double centerX = ReadInputDouble(centerXName, 0);
			double centerY = ReadInputDouble(centerYName, 0);
			double width = ReadInputDouble(widthName, 0);
			double height = ReadInputDouble(heightName, 0);
			double angle = ReadInputDouble(angleName, 0);
			if (width > 0 && height > 0)
			{
				return new CaliperCornerBox(centerX, centerY, width, height, angle);
			}
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			throw new InvalidOperationException(
				$"边缘交点缺少检测区 {label}（RoiType 参数不存在）：请先绘制两个检测框。");
		}
		List<byte[]> entries = SevRoiCodec.ParseEntries(data);
		if (entries.Count == 1 && entries[0][0] == (byte)RoiType.ROI_TYPE_IMAGE)
		{
			return FullImageBox(image.Width, image.Height);
		}
		if (entries.Count < index || entries[index - 1][0] != (byte)RoiType.ROI_TYPE_BOX
			|| entries[index - 1].Length < Marshal.SizeOf(typeof(PlatformRoiBox)))
		{
			throw new InvalidOperationException(
				$"边缘交点检测区 {label} 类型不是矩形（RoiType 第 {index} 条）：请绘制两个矩形检测框。");
		}
		PlatformRoiBox box = SevRoiCodec.ToStructure<PlatformRoiBox>(entries[index - 1]);
		return new CaliperCornerBox(
			box.fCenterX * image.Width,
			box.fCenterY * image.Height,
			box.fWidth * image.Width,
			box.fHeight * image.Height,
			box.fAngle);
	}

	/// <summary>全屏检测区域：中心在图心、宽高为整幅图、角度 0。</summary>
	private static CaliperCornerBox FullImageBox(int imageWidth, int imageHeight)
	{
		return new CaliperCornerBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d);
	}

	private CaliperCornerOptions ReadOptions()
	{
		return new CaliperCornerOptions
		{
			Edge0Type = ParseInt("Edge0Type"),
			Edge0Polarity = ParseInt("Edge0Polarity"),
			Edge1Type = ParseInt("Edge1Type"),
			Edge1Polarity = ParseInt("Edge1Polarity"),
			EdgeStrength = ParseInt("EdgeStrength"),
			CaliperNum = ParseInt("CaliperNum"),
			KernelSize = ParseInt("KernelSize"),
			ProjectLen = ParseInt("ProjectLen"),
			RejectNum = ParseInt("RejectNum"),
			RejectDist = ParseInt("RejectDist"),
			FitInitType = ParseInt("FitInitType"),
			FitFun = ParseInt("FitFun"),
			CornerPointXLimitEnable = ParseBool("CornerPointXLimitEnable"),
			CornerPointXLimitLow = ParseDouble("CornerPointXLimitLow"),
			CornerPointXLimitHigh = ParseDouble("CornerPointXLimitHigh"),
			CornerPointYLimitEnable = ParseBool("CornerPointYLimitEnable"),
			CornerPointYLimitLow = ParseDouble("CornerPointYLimitLow"),
			CornerPointYLimitHigh = ParseDouble("CornerPointYLimitHigh"),
			CornerAngleLimitEnable = ParseBool("CornerAngleLimitEnable"),
			CornerAngleLimitLow = ParseDouble("CornerAngleLimitLow"),
			CornerAngleLimitHigh = ParseDouble("CornerAngleLimitHigh")
		};
	}

	/// <summary>回填输出（端口名照 IMVSCaliperCornerModu.xml Output 分类）。</summary>
	private void PublishResult(CaliperCornerOutcome outcome, CaliperCornerBox box1, CaliperCornerBox box2, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1 表示找到、0 表示失败；ModuStatus 端口由引擎按 ReportedResultOk 统一发布。
		ReportedResultOk = outcome.Status == 1;

		SevIO corner = RequireOutput("Caliper Corner");
		PublishOutputValue(corner.Children["CornerPointX"], new object[] { (float)(outcome.CornerPoint?.X ?? 0d) });
		PublishOutputValue(corner.Children["CornerPointY"], new object[] { (float)(outcome.CornerPoint?.Y ?? 0d) });
		PublishOutputValue(RequireOutput("CornerAngle"), new object[] { (float)outcome.CornerAngle });

		PublishLine("EdgeLine1", "Line1StartPoint", "Line1StartPointX", "Line1StartPointY",
			"Line1EndPoint", "Line1EndPointX", "Line1EndPointY", "Line1Angle", outcome.Line1);
		PublishLine("EdgeLine2", "Line2StartPoint", "Line2StartPointX", "Line2StartPointY",
			"Line2EndPoint", "Line2EndPointX", "Line2EndPointY", "Line2Angle", outcome.Line2);

		PublishPoints("Line 1 Contour Point", "Edge1PointX", "Edge1PointY", outcome.Points1,
			"Edge1PointNum", "Edge1PointStatus");
		PublishPoints("Line 2 Contour Point", "Edge2PointX", "Edge2PointY", outcome.Points2,
			"Edge2PointNum", "Edge2PointStatus");

		PublishDetectBox("ROI1", "Detect1RectCenterPoint", "Detect1CenterX", "Detect1CenterY", "Detect1Width",
			"Detect1Height", "Detect1Angle", box1);
		PublishDetectBox("ROI2", "Detect2RectCenterPoint", "Detect2CenterX", "Detect2CenterY", "Detect2Width",
			"Detect2Height", "Detect2Angle", box2);
	}

	private void PublishLine(string portName, string startName, string startXName, string startYName,
		string endName, string endXName, string endYName, string angleName, CaliperCornerLine line)
	{
		SevIO port = RequireOutput(portName);
		SevIO start = port.Children[startName];
		SevIO end = port.Children[endName];
		PublishOutputValue(start.Children[startXName], new object[] { (float)(line?.StartX ?? 0d) });
		PublishOutputValue(start.Children[startYName], new object[] { (float)(line?.StartY ?? 0d) });
		PublishOutputValue(end.Children[endXName], new object[] { (float)(line?.EndX ?? 0d) });
		PublishOutputValue(end.Children[endYName], new object[] { (float)(line?.EndY ?? 0d) });
		PublishOutputValue(RequireOutput(angleName), new object[] { (float)(line?.AngleDegrees ?? 0d) });
	}

	private void PublishPoints(string portName, string xName, string yName, List<CaliperCornerPoint> points,
		string countName, string statusName)
	{
		SevIO port = RequireOutput(portName);
		PublishOutputValue(port.Children[xName], points.Select(point => (object)(float)point.X).ToArray());
		PublishOutputValue(port.Children[yName], points.Select(point => (object)(float)point.Y).ToArray());
		PublishOutputValue(RequireOutput(countName), new object[] { points.Count });
		PublishOutputValue(RequireOutput(statusName), points.Select(_ => (object)1).ToArray());
	}

	private void PublishDetectBox(string portName, string centerName, string centerXName, string centerYName,
		string widthName, string heightName, string angleName, CaliperCornerBox box)
	{
		SevIO port = RequireOutput(portName);
		PublishOutputValue(port.Children[centerName].Children[centerXName], new object[] { (float)box.CenterX });
		PublishOutputValue(port.Children[centerName].Children[centerYName], new object[] { (float)box.CenterY });
		PublishOutputValue(port.Children[widthName], new object[] { (float)box.Width });
		PublishOutputValue(port.Children[heightName], new object[] { (float)box.Height });
		PublishOutputValue(port.Children[angleName], new object[] { (float)box.AngleDegrees });
	}

	/// <summary>
	/// 读屏蔽区多边形（<c>ExternRoiType</c>）：ROISelecter 写回归一化坐标，
	/// 未绘制时为 2 字节空头（[0][0]），解析结果为零条多边形（同 LineFindModule 口径）。
	/// </summary>
	private List<(float[] Xs, float[] Ys)> ReadBlindAreas(int width, int height)
	{
		List<(float[] Xs, float[] Ys)> areas = new List<(float[] Xs, float[] Ys)>();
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

	/// <summary>
	/// 读上游屏蔽区（<c>InputBlindPolygonString</c>）：端口按索引取字符串数组（每个元素一个多边形），
	/// 元素内是逗号分隔的扁平坐标 X0,Y0,...；口径同已交付 LineFindModule（原厂 IMVSBinaryModu.dll）。
	/// </summary>
	private List<(float[] Xs, float[] Ys)> ReadInheritedBlindAreas()
	{
		List<(float[] Xs, float[] Ys)> areas = new List<(float[] Xs, float[] Ys)>();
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

	private void PublishBlindAreas(List<(float[] Xs, float[] Ys)> areas)
	{
		SevIO polygonPort = RequireOutput("BlindPolygon");
		SevIO stringPort = RequireOutput("BlindPolygonString");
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
		PublishOutputValue(polygonPort.Children["BlindPolygonPointNum"], pointNums);
		PublishOutputValue(polygonPort.Children["BlindPolygonPoints"].Children["BlindPolygonPointsX"], xsByPolygon);
		PublishOutputValue(polygonPort.Children["BlindPolygonPoints"].Children["BlindPolygonPointsY"], ysByPolygon);
		PublishOutputValue(stringPort, strings);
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

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*，不做坐标换算
	/// （证据同 LineFindModule.PublishFixture：CVmAlgModuleBase::ProcessOutput 仅在状态为 1 时写 10 个叶子）。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("边缘交点缺少输出端口 Output Position Correction Info（位置修正夹具）");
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
			if (!IsConnected(sources[i]))
			{
				return;
			}
			object raw = Inputs[sources[i]].GetValue(ExecuteCount, 0);
			if (raw == null)
			{
				return;
			}
			values[i] = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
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

	private static double FixtureNormalizeAngle(double angle)
	{
		double value = angle;
		while (value > 180.0)
		{
			value -= 360.0;
		}
		while (value < -180.0)
		{
			value += 360.0;
		}
		return value;
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"边缘交点缺少输出端口 {portName}（检查 IMVSCaliperCornerModu.xml 声明）");
	}

	/// <summary>默认 DoubleBox：两条归一化 Box 条目拼接（Algorithm.xml:99-102 的默认值）。</summary>
	private static byte[] BuildDefaultDoubleBox()
	{
		byte[] first = SevRoiCodec.BuildEntry(new PlatformRoiBox
		{
			bRoiType = (byte)RoiType.ROI_TYPE_BOX,
			bVersion = 0,
			fCenterX = 0.5f,
			fCenterY = 0.5f,
			fWidth = 1f,
			fHeight = 1f,
			fAngle = 0f
		});
		byte[] second = SevRoiCodec.BuildEntry(new PlatformRoiBox
		{
			bRoiType = (byte)RoiType.ROI_TYPE_BOX,
			bVersion = 0,
			fCenterX = 0.5f,
			fCenterY = 0.5f,
			fWidth = 1f,
			fHeight = 1f,
			fAngle = 0f
		});
		byte[] combined = new byte[first.Length + second.Length];
		Buffer.BlockCopy(first, 0, combined, 0, first.Length);
		Buffer.BlockCopy(second, 0, combined, first.Length, second.Length);
		return combined;
	}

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

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"边缘交点缺少参数 {key}（检查 IMVSCaliperCornerModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"边缘交点参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"边缘交点缺少参数 {key}（检查 IMVSCaliperCornerModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"边缘交点缺少参数 {key}（检查 IMVSCaliperCornerModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}
}
