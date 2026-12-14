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

namespace SunEyeVision.Tool.MultiLineFind;

/// <summary>
/// 多直线查找模块（原厂 Location/IMVSMultiLineFindModu）。
/// 职责：输入图像 + 检测区 → 亚像素边缘 → 多条直线 → 发布输出端口；
/// 参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class MultiLineFindModule : SevModule
{
	public MultiLineFindModule(object param)
		: base(param, "IMVSMultiLineFindModu")
	{
	}

	/// <summary>
	/// 创建后写默认值：ROI 全屏头与空屏蔽区。
	/// 原厂 <c>MultiLineFindParam</c> 构造建立 <c>new MultiLineFindRoiManager(this, "RoiType", "Full Box")</c>
	/// （ToolPackages/Location-MultiLineFind/IMVSMultiLineFindModuCs.decompiled.cs:539），
	/// 参数页 FullScreenEnable=True（IMVSMultiLineFindModuAlgorithmTab.xml:14-22）。
	/// </summary>
	protected override void OnModuleCreated()
	{
		MultiLineFindParam toolParam = new MultiLineFindParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		MultiLineFindBox box = ReadRoiBox(image.Width, image.Height);
		MultiLineFindOptions options = ReadOptions();
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);

		long started = Stopwatch.GetTimestamp();
		MultiLineFindOutcome outcome = MultiLineFindAlgorithm.Run(image, box, options, blindAreas);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, box, runTime);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"多直线查找缺少输入端口 InputImage（检查 IMVSMultiLineFindModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"多直线查找缺少输入端口 InputImage/InImage（检查 IMVSMultiLineFindModu.xml 声明）");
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
					$"多直线查找未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"多直线查找未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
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
	/// 生效检测区：继承端口优先，其次参数页绘制值。
	/// 缺省或全屏头为整幅图（roiType "Full Box"，参数页 FullScreenEnable=True）。
	/// </summary>
	private MultiLineFindBox ReadRoiBox(int imageWidth, int imageHeight)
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
				return new MultiLineFindBox(centerX, centerY, width, height, angle);
			}
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			return FullImageBox(imageWidth, imageHeight);
		}
		if (data[0] == (byte)RoiType.ROI_TYPE_IMAGE)
		{
			return FullImageBox(imageWidth, imageHeight);
		}
		if (data[0] != (byte)RoiType.ROI_TYPE_BOX || data.Length < Marshal.SizeOf(typeof(PlatformRoiBox)))
		{
			throw new NotSupportedException(
				$"多直线查找不支持 ROI 类型 {data[0]}：原厂 MVD 仅支持矩形 ROI（MVDMultiLineFindCpp.dll \"Only rectangle as ROI supported\"），" +
				"roiType 为 \"Full Box\"（整幅图或矩形）");
		}
		PlatformRoiBox box = SevRoiCodec.ToStructure<PlatformRoiBox>(data);
		return new MultiLineFindBox(
			box.fCenterX * imageWidth,
			box.fCenterY * imageHeight,
			box.fWidth * imageWidth,
			box.fHeight * imageHeight,
			box.fAngle);
	}

	private static MultiLineFindBox FullImageBox(int imageWidth, int imageHeight)
	{
		return new MultiLineFindBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d);
	}

	private MultiLineFindOptions ReadOptions()
	{
		return new MultiLineFindOptions
		{
			GradientFieldSize = ParseInt("GradientFieldSize"),
			ProjectionLength = ParseInt("ProjectionLength"),
			EdgeThreshold = ParseInt("EdgeThreshold"),
			NormalContrast = ParseInt("NormalContrast"),
			EdgePolarity = ParseInt("EdgePolarity"),
			EdgeAngleTolerance = ParseInt("EdgeAngleTolerance"),
			EdgeDistTolerance = ParseInt("EdgeDistTolerance"),
			LineMaxNum = ParseInt("LineMaxNum"),
			LineCoverage = ParseInt("LineCoverage"),
			LineRotationTolerance = ParseInt("LineRotationTolerance"),
			LineFitFun = ParseInt("LineFitFun"),
			SortType = ParseInt("SortType"),
			EdgesNumMax = ParseInt("EdgesNumMax"),
			EdgePointsNumLimitEnable = ParseBool("EdgePointsNumLimitEnable"),
			EdgePointsNumLimitLow = ParseInt("EdgePointsNumLimitLow"),
			EdgePointsNumLimitHigh = ParseInt("EdgePointsNumLimitHigh"),
			LineNumLimitEnable = ParseBool("LineNumLimitEnable"),
			LineNumLimitLow = ParseInt("LineNumLimitLow"),
			LineNumLimitHigh = ParseInt("LineNumLimitHigh")
		};
	}

	/// <summary>回填输出（端口名照 IMVSMultiLineFindModu.xml Output 分类逐字对应）。</summary>
	private void PublishResult(MultiLineFindOutcome outcome, MultiLineFindBox box, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		ReportedResultOk = outcome.Status == 1;
		PublishOutputValue(RequireOutput("LineNum"), new object[] { outcome.Lines.Count });
		PublishOutputValue(RequireOutput("EdgePointNum"), new object[] { outcome.Edges.Count });

		SevIO linesInfo = RequireOutput("LinesInfo");
		PublishOutputValue(linesInfo.Children["LineStartPoint"].Children["StartPointX"], outcome.Lines.Select(line => (object)(float)line.StartX).ToArray());
		PublishOutputValue(linesInfo.Children["LineStartPoint"].Children["StartPointY"], outcome.Lines.Select(line => (object)(float)line.StartY).ToArray());
		PublishOutputValue(linesInfo.Children["LineEndPoint"].Children["EndPointX"], outcome.Lines.Select(line => (object)(float)line.EndX).ToArray());
		PublishOutputValue(linesInfo.Children["LineEndPoint"].Children["EndPointY"], outcome.Lines.Select(line => (object)(float)line.EndY).ToArray());
		PublishOutputValue(RequireOutput("LineAngle"), outcome.Lines.Select(line => (object)(float)line.AngleDegrees).ToArray());
		PublishOutputValue(RequireOutput("LineFitError"), outcome.Lines.Select(line => (object)(float)line.FitError).ToArray());
		PublishOutputValue(RequireOutput("LineIntensity"), outcome.Lines.Select(line => (object)(float)line.Intensity).ToArray());
		PublishOutputValue(RequireOutput("CoverageScore"), outcome.Lines.Select(line => (object)(float)line.CoverageScore).ToArray());
		PublishOutputValue(RequireOutput("InliersNum"), outcome.Lines.Select(line => (object)line.InliersNum).ToArray());
		PublishOutputValue(RequireOutput("LineIndex"), outcome.Lines.Select(line => (object)line.LineIndex).ToArray());

		SevIO edgesInfo = RequireOutput("EdgesInfo");
		PublishOutputValue(edgesInfo.Children["EdgePoint"].Children["EdgePointX"], outcome.Edges.Select(edge => (object)(float)edge.X).ToArray());
		PublishOutputValue(edgesInfo.Children["EdgePoint"].Children["EdgePointY"], outcome.Edges.Select(edge => (object)(float)edge.Y).ToArray());
		PublishOutputValue(edgesInfo.Children["EdgePolarity"], outcome.Edges.Select(edge => (object)edge.Polarity).ToArray());
		PublishOutputValue(edgesInfo.Children["EdgeMagnitude"], outcome.Edges.Select(edge => (object)(float)edge.Magnitude).ToArray());
		PublishOutputValue(edgesInfo.Children["EdgeOrientation"], outcome.Edges.Select(edge => (object)(float)edge.Orientation).ToArray());
		PublishOutputValue(edgesInfo.Children["EdgeDist"], outcome.Edges.Select(edge => (object)(float)edge.Dist).ToArray());
		PublishOutputValue(edgesInfo.Children["EdgeStatus"], outcome.Edges.Select(edge => (object)edge.Status).ToArray());
		PublishOutputValue(edgesInfo.Children["EdgeCaliperIndex"], outcome.Edges.Select(edge => (object)edge.CaliperIndex).ToArray());
		PublishOutputValue(edgesInfo.Children["EdgeLineIndex"], outcome.Edges.Select(edge => (object)edge.LineIndex).ToArray());

		SevIO roiPort = RequireOutput("ROI");
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { (float)box.CenterX });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { (float)box.CenterY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { (float)box.Width });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { (float)box.Height });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { (float)box.AngleDegrees });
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

	private void PublishBlindAreas(List<(float[] Xs, float[] Ys)> areas)
	{
		SevIO polygonPort = RequireOutput("BlindPolygon");
		SevIO stringPort = RequireOutput("BlindPolygonString");
		object[] pointNums = new object[areas.Count];
		object[] xsByPolygon = new object[areas.Count];
		object[] ysByPolygon = new object[areas.Count];
		object[] strings = new object[areas.Count];
		for (int i = 0; i < areas.Count; i++)
		{
			(float[] xs, float[] ys) = areas[i];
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
			throw new InvalidOperationException("多直线查找缺少输出端口 Output Position Correction Info（位置修正夹具）");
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
			$"多直线查找缺少输出端口 {portName}（检查 IMVSMultiLineFindModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"多直线查找缺少参数 {key}（检查 IMVSMultiLineFindModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"多直线查找参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"多直线查找缺少参数 {key}（检查 IMVSMultiLineFindModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}
}
