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

namespace SunEyeVision.Tool.PairLine;

/// <summary>
/// 平行线查找模块（原厂 Location/IMVSPairLineModu）。
/// 职责：输入图像 + 检测区 → 卡尺取边缘对 → 两条边缘线/中线/线宽 → 发布输出端口；
/// 参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class PairLineModule : SevModule
{
	public PairLineModule(object param)
		: base(param, "IMVSPairLineModu")
	{
	}

	/// <summary>
	/// 创建后写默认检测区：原厂 <c>PairLineRoiManager(this, "RoiType", "Box")</c>（decompiled.cs:648），
	/// 参数页 FullScreenEnable=False（IMVSPairLineModuAlgorithmTab.xml:20-28），包内 Algorithm.xml 未声明
	/// RoiType 默认值；按同选择器 Box 工具已取证默认口径写全幅 Box（中心 0.5/0.5、宽高 1/1、角度 0）
	/// （tools/SunEyeVision.Tool.EdgePosTrendAnaly/EdgePosTrendAnalyModule.cs:35-51）。
	/// 仅当参数不存在时写，重开方案不覆盖用户设置。
	/// </summary>
	protected override void OnModuleCreated()
	{
		PairLineParam toolParam = new PairLineParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			WriteBinaryParam(toolParam, toolParam.RoiManager.RoiName, SevRoiCodec.BuildEntry(new PlatformRoiBox
			{
				bRoiType = (byte)RoiType.ROI_TYPE_BOX,
				bVersion = 0,
				fCenterX = 0.5f,
				fCenterY = 0.5f,
				fWidth = 1f,
				fHeight = 1f,
				fAngle = 0f
			}));
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		PairLineBox box = ReadRoiBox(image.Width, image.Height);
		PairLineOptions options = ReadOptions();
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		Func<double, double, bool> isBlindArea = blindAreas.Count == 0
			? null
			: (x, y) => IsInAnyPolygon(x, y, blindAreas);

		long started = Stopwatch.GetTimestamp();
		PairLineOutcome outcome = PairLineAlgorithm.Run(image, box, options, isBlindArea);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, box, runTime);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"平行线查找缺少输入端口 InputImage（检查 IMVSPairLineModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"平行线查找缺少输入端口 InputImage/InImage（检查 IMVSPairLineModu.xml 声明）");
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
					$"平行线查找未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"平行线查找未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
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
	/// 生效检测区：输入端口（继承）优先，其次参数页绘制值。
	/// 原厂 roiType 为 "Box"（不含 Full），但创建时写入的统一全幅 Box 亦按整幅图解析（同 LineEdgeInsp 口径）。
	/// </summary>
	private PairLineBox ReadRoiBox(int imageWidth, int imageHeight)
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
				return new PairLineBox(centerX, centerY, width, height, angle);
			}
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			throw new InvalidOperationException("平行线查找缺少检测区（RoiType 参数不存在）：请先绘制检测区域。");
		}
		if (data[0] == (byte)RoiType.ROI_TYPE_IMAGE)
		{
			return FullImageBox(imageWidth, imageHeight);
		}
		if (data[0] != (byte)RoiType.ROI_TYPE_BOX || data.Length < Marshal.SizeOf(typeof(PlatformRoiBox)))
		{
			throw new InvalidOperationException(
				$"平行线查找不支持 ROI 类型 {data[0]}：原厂 roiType 为 \"Box\"（矩形检测区）");
		}
		PlatformRoiBox box = SevRoiCodec.ToStructure<PlatformRoiBox>(data);
		return new PairLineBox(
			box.fCenterX * imageWidth,
			box.fCenterY * imageHeight,
			box.fWidth * imageWidth,
			box.fHeight * imageHeight,
			box.fAngle);
	}

	private static PairLineBox FullImageBox(int imageWidth, int imageHeight)
	{
		return new PairLineBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d);
	}

	private PairLineOptions ReadOptions()
	{
		return new PairLineOptions
		{
			EdgeType = ParseInt("EdgeType"),
			Edge0Polarity = ParseInt("Edge0Polarity"),
			Edge1Polarity = ParseInt("Edge1Polarity"),
			EdgeStrength = ParseInt("EdgeStrength"),
			CaliperNum = ParseInt("CaliperNum"),
			IdeaWidth = ParseInt("IdeaWidth"),
			AngleTol = ParseInt("AngleTol"),
			RejectNum = ParseInt("RejectNum"),
			RejectDist = ParseInt("RejectDist"),
			KernelSize = ParseInt("KernelSize"),
			ProjectLen = ParseInt("ProjectLen"),
			FitInitType = ParseInt("FitInitType"),
			FitFun = ParseInt("FitFun"),
			LineWidthLimitEnable = ParseBool("LineWidthLimitEnable"),
			LineWidthLimitLow = ParseDouble("LineWidthLimitLow"),
			LineWidthLimitHigh = ParseDouble("LineWidthLimitHigh"),
			Angle0LimitEnable = ParseBool("Angle0LimitEnable"),
			Angle0LimitLow = ParseDouble("Angle0LimitLow"),
			Angle0LimitHigh = ParseDouble("Angle0LimitHigh"),
			Angle1LimitEnable = ParseBool("Angle1LimitEnable"),
			Angle1LimitLow = ParseDouble("Angle1LimitLow"),
			Angle1LimitHigh = ParseDouble("Angle1LimitHigh")
		};
	}

	private void PublishResult(PairLineOutcome outcome, PairLineBox box, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		ReportedResultOk = outcome.Status == 1;
		PublishOutputValue(RequireOutput("DetectStatus"), new object[] { outcome.Status });
		PublishOutputValue(RequireOutput("LineWidth"), new object[] { (float)outcome.LineWidth });

		PublishLine("EdgeLine0", "Line0StartPoint", "Line0StartPointX", "Line0StartPointY",
			"Line0EndPoint", "Line0EndPointX", "Line0EndPointY", "Line0Angle", outcome.Line0);
		PublishLine("EdgeLine1", "Line1StartPoint", "Line1StartPointX", "Line1StartPointY",
			"Line1EndPoint", "Line1EndPointX", "Line1EndPointY", "Line1Angle", outcome.Line1);
		PublishLine("EdgeMidLine", "MidLineStartPoint", "LineMidStartPointX", "LineMidStartPointY",
			"MidLineEndPoint", "LineMidEndPointX", "LineMidEndPointY", "LineMidAngle", outcome.MidLine);

		PublishPoints("Line 0 Contour Point", "Edge0PointX", "Edge0PointY", outcome.Points0, "Edge0PointStatus");
		PublishPoints("Line 1 Contour Point", "Edge1PointX", "Edge1PointY", outcome.Points1, "Edge1PointStatus");
		List<PairLinePoint> midPoints = new List<PairLinePoint>(outcome.Points0.Count);
		for (int i = 0; i < outcome.Points0.Count; i++)
		{
			midPoints.Add(new PairLinePoint(
				(outcome.Points0[i].X + outcome.Points1[i].X) / 2d,
				(outcome.Points0[i].Y + outcome.Points1[i].Y) / 2d));
		}
		PublishPoints("MidLineCoutourPoint", "EdgeMidPointX", "EdgeMidPointY", midPoints, "EdgeMidPointStatus");
		PublishOutputValue(RequireOutput("EdgePointNum"), new object[] { outcome.Points0.Count });

		SevIO roiPort = RequireOutput("ROI");
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { (float)box.CenterX });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { (float)box.CenterY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { (float)box.Width });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { (float)box.Height });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { (float)box.AngleDegrees });
	}

	private void PublishLine(string portName, string startName, string startXName, string startYName,
		string endName, string endXName, string endYName, string angleName, PairLineLine line)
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

	private void PublishPoints(string portName, string xName, string yName, List<PairLinePoint> points, string statusName)
	{
		SevIO port = RequireOutput(portName);
		PublishOutputValue(port.Children[xName], points.Select(point => (object)(float)point.X).ToArray());
		PublishOutputValue(port.Children[yName], points.Select(point => (object)(float)point.Y).ToArray());
		PublishOutputValue(RequireOutput(statusName), points.Select(_ => (object)1).ToArray());
	}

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

	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("平行线查找缺少输出端口 Output Position Correction Info（位置修正夹具）");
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
			$"平行线查找缺少输出端口 {portName}（检查 IMVSPairLineModu.xml 声明）");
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
			throw new InvalidOperationException($"平行线查找缺少参数 {key}（检查 IMVSPairLineModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"平行线查找参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"平行线查找缺少参数 {key}（检查 IMVSPairLineModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"平行线查找缺少参数 {key}（检查 IMVSPairLineModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}
}
