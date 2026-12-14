using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.RectFind;

/// <summary>
/// 矩形检测模块（原厂 Location/IMVSRectFindModu）。
/// 职责：输入图像 + 检测区 → 四边卡尺求边 → 四条直线组装矩形 → 发布输出端口；
/// 参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class RectFindModule : SevModule
{
	public RectFindModule(object param)
		: base(param, "IMVSRectFindModu")
	{
	}

	/// <summary>
	/// 创建后写默认检测区：原厂 <c>RectFindRoiManager(this, "RoiType", "Full Box")</c>
	/// （ToolPackages/Location-RectFind/IMVSRectFindModuCs.decompiled.cs:822），
	/// 参数页 FullScreenEnable=True（IMVSRectFindModuAlgorithmTab.xml:20-30），
	/// 因此写全屏头 [1][0]（framework/.../RoiManager.cs:99-113 SetDefaultRoi）。
	/// 仅当参数不存在时写，重开方案不覆盖用户设置。
	/// </summary>
	protected override void OnModuleCreated()
	{
		RectFindParam toolParam = new RectFindParam(ID);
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
		RectFindBox box = ReadRoiBox(image.Width, image.Height);
		RectFindOptions options = ReadOptions();
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		Func<double, double, bool> isBlindArea = blindAreas.Count == 0
			? null
			: (x, y) => IsInAnyPolygon(x, y, blindAreas);

		long started = Stopwatch.GetTimestamp();
		RectFindOutcome outcome = RectFindAlgorithm.Run(image, box, options, isBlindArea);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, box, runTime);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"矩形检测缺少输入端口 InputImage（检查 IMVSRectFindModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"矩形检测缺少输入端口 InputImage/InImage（检查 IMVSRectFindModu.xml 声明）");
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
					$"矩形检测未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"矩形检测未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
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
	/// 全屏头 [1][0] 与原厂 "Full Box" 默认等价于整幅图（RoiManager.cs:196-210）。
	/// </summary>
	private RectFindBox ReadRoiBox(int imageWidth, int imageHeight)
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
				return new RectFindBox(centerX, centerY, width, height, angle);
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
		if (data[0] != (byte)RoiType.ROI_TYPE_BOX || data.Length < Marshal.SizeOf(typeof(RoiBox)))
		{
			throw new InvalidOperationException(
				$"矩形检测不支持 ROI 类型 {data[0]}：原厂 roiType 为 \"Full Box\"（整幅图或矩形）");
		}
		RoiBox box = SevRoiCodec.ToStructure<RoiBox>(data);
		return new RectFindBox(
			box.fCenterX * imageWidth,
			box.fCenterY * imageHeight,
			box.fWidth * imageWidth,
			box.fHeight * imageHeight,
			box.fAngle);
	}

	private static RectFindBox FullImageBox(int imageWidth, int imageHeight)
	{
		return new RectFindBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d);
	}

	private RectFindOptions ReadOptions()
	{
		return new RectFindOptions
		{
			EdgeType = ParseInt("EdgeType"),
			EdgeUpPolarity = ParseInt("EdgeUpPolarity"),
			EdgeDownPolarity = ParseInt("EdgeDownPolarity"),
			EdgeLeftPolarity = ParseInt("EdgeLeftPolarity"),
			EdgeRightPolarity = ParseInt("EdgeRightPolarity"),
			EdgeStrength = ParseInt("EdgeStrength"),
			CaliperNum = ParseInt("CaliperNum"),
			IdeaWidth = ParseInt("IdeaWidth"),
			IdeaHeight = ParseInt("IdeaHeight"),
			KernelSize = ParseInt("KernelSize"),
			ProjectLen = ParseInt("ProjectLen"),
			RejectNum = ParseInt("RejectNum"),
			RejectDist = ParseInt("RejectDist"),
			FitInitType = ParseInt("FitInitType"),
			FitFun = ParseInt("FitFun"),
			AngleLimitEnable = ParseBool("AngleLimitEnable"),
			AngleLimitLow = ParseDouble("AngleLimitLow"),
			AngleLimitHigh = ParseDouble("AngleLimitHigh"),
			CenterXLimitEnable = ParseBool("CenterXLimitEnable"),
			CenterXLimitLow = ParseDouble("CenterXLimitLow"),
			CenterXLimitHigh = ParseDouble("CenterXLimitHigh"),
			CenterYLimitEnable = ParseBool("CenterYLimitEnable"),
			CenterYLimitLow = ParseDouble("CenterYLimitLow"),
			CenterYLimitHigh = ParseDouble("CenterYLimitHigh"),
			RectWidthLimitEnable = ParseBool("RectWidthLimitEnable"),
			RectWidthLimitLow = ParseDouble("RectWidthLimitLow"),
			RectWidthLimitHigh = ParseDouble("RectWidthLimitHigh"),
			RectHeightLimitEnable = ParseBool("RectHeightLimitEnable"),
			RectHeightLimitLow = ParseDouble("RectHeightLimitLow"),
			RectHeightLimitHigh = ParseDouble("RectHeightLimitHigh")
		};
	}

	private void PublishResult(RectFindOutcome outcome, RectFindBox box, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		ReportedResultOk = outcome.Status == 1;

		SevIO rectPort = RequireOutput("RectBox");
		PublishOutputValue(rectPort.Children["Rectangular Certral Point"].Children["RectCenterX"],
			new object[] { (float)(outcome.Rect?.CenterX ?? 0d) });
		PublishOutputValue(rectPort.Children["Rectangular Certral Point"].Children["RectCenterY"],
			new object[] { (float)(outcome.Rect?.CenterY ?? 0d) });
		PublishOutputValue(rectPort.Children["RectWidth"], new object[] { (float)(outcome.Rect?.Width ?? 0d) });
		PublishOutputValue(rectPort.Children["RectHeight"], new object[] { (float)(outcome.Rect?.Height ?? 0d) });
		PublishOutputValue(rectPort.Children["RectAngle"], new object[] { (float)(outcome.Rect?.AngleDegrees ?? 0d) });

		SevIO contour = RequireOutput("Contour Point");
		PublishOutputValue(contour.Children["EdgePointX"], outcome.Points.Select(point => (object)(float)point.X).ToArray());
		PublishOutputValue(contour.Children["EdgePointY"], outcome.Points.Select(point => (object)(float)point.Y).ToArray());
		PublishOutputValue(RequireOutput("EdgePointNum"), new object[] { outcome.Points.Count });
		PublishOutputValue(RequireOutput("EdgePointStatus"), outcome.Points.Select(_ => (object)1).ToArray());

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
			throw new InvalidOperationException("矩形检测缺少输出端口 Output Position Correction Info（位置修正夹具）");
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
			$"矩形检测缺少输出端口 {portName}（检查 IMVSRectFindModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"矩形检测缺少参数 {key}（检查 IMVSRectFindModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"矩形检测参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"矩形检测缺少参数 {key}（检查 IMVSRectFindModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"矩形检测缺少参数 {key}（检查 IMVSRectFindModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}
}
