using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.EllipseFind;

/// <summary>
/// 椭圆查找模块（原厂 Location/IMVSEllipseFindModu）。
/// 职责：读输入端口 → 椭圆环射线求边 + 拟合 → 发布输出端口；参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class EllipseFindModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public EllipseFindModule(object param)
		: base(param, "IMVSEllipseFindModu")
	{
	}

	/// <summary>
	/// 创建后钩子：新节点写全屏默认 ROI（roiType 含 "Full"，参数页显示全屏选中）与空屏蔽区；
	/// 重开方案保持用户已保存的值。原厂 ROI 管理器见 EllipseFindParam.cs:224。
	/// </summary>
	protected override void OnModuleCreated()
	{
		EllipseFindParam toolParam = new EllipseFindParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
	}

	/// <summary>执行：输入图像 + 检测区域 → 椭圆环射线求边 → 椭圆拟合 → 发布结果。</summary>
	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		EllipseFindOptions options = ReadOptions();
		EllipseFindBox box = ReadRoiBox(image.Width, image.Height);
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		Func<double, double, bool> isBlindArea = blindAreas.Count == 0
			? null
			: (x, y) => IsInAnyPolygon(x, y, blindAreas);

		long started = Stopwatch.GetTimestamp();
		EllipseFindOutcome outcome = EllipseFindAlgorithm.Run(image, box, options, isBlindArea);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, box, runTime);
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
			"椭圆查找缺少输入端口 InputImage（检查 IMVSEllipseFindModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"椭圆查找缺少输入端口 InputImage/InImage（检查 IMVSEllipseFindModu.xml 声明）");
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
					$"椭圆查找未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"椭圆查找未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private double ReadInputDouble(string portName, double fallback)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	/// <summary>
	/// 生效检测区域：输入端口（继承）优先，其次参数页绘制值；无 ROI / 全屏 ROI 按整幅图。
	/// 默认 ROI 由 RoiManager.SetDefaultRoi 写全屏头（framework/.../RoiManager.cs:99-113）；
	/// 用户绘制后为矩形 ROI（ROI_TYPE_BOX）。继承端口为像素值（同 CircleFindModule.DirectAnnulus 口径）。
	/// </summary>
	private EllipseFindBox ReadRoiBox(int imageWidth, int imageHeight)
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
				return new EllipseFindBox(centerX, centerY, width, height, angle);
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
				$"椭圆查找不支持 ROI 类型 {data[0]}：原厂 roiType 为 \"Full Box\"（整幅图或矩形）");
		}
		RoiBox box = SevRoiCodec.ToStructure<RoiBox>(data);
		return new EllipseFindBox(
			box.fCenterX * imageWidth,
			box.fCenterY * imageHeight,
			box.fWidth * imageWidth,
			box.fHeight * imageHeight,
			box.fAngle);
	}

	/// <summary>全屏检测区域：中心在图心、宽高为整幅图、角度 0。</summary>
	private static EllipseFindBox FullImageBox(int imageWidth, int imageHeight)
	{
		return new EllipseFindBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d);
	}

	private EllipseFindOptions ReadOptions()
	{
		return new EllipseFindOptions
		{
			EllipseFindMode = ParseInt("EllipseFindMode"),
			EdgePolarity = ParseInt("EdgePolarity"),
			EdgeThresh = ParseInt("EdgeThresh"),
			RaysNum = ParseInt("RaysNum"),
			EdgeWidth = ParseInt("EdgeWidth"),
			ScaleInside = ParseDouble("ScaleInside"),
			ScaleOutside = ParseDouble("ScaleOutside"),
			RegionWidth = ParseInt("RegionWidth"),
			FitErrorTolerance = ParseDouble("FitErrorTolerance")
		};
	}

	/// <summary>回填输出（端口名照 IMVSEllipseFindModu.xml Output 分类与托管结果类 EllipseFindResult.cs:17-62）。</summary>
	private void PublishResult(EllipseFindOutcome outcome, EllipseFindBox box, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1 表示找到、0 表示未找到；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		SevIO contour = RequireOutput("EllipseCoutourPoint");
		PublishOutputValue(contour.Children["EllipseCoutourPointX"],
			outcome.Points.ConvertAll(point => (object)(float)point.X).ToArray());
		PublishOutputValue(contour.Children["EllipseCoutourPointY"],
			outcome.Points.ConvertAll(point => (object)(float)point.Y).ToArray());
		PublishOutputValue(RequireOutput("EdgePointStatus"),
			outcome.Points.ConvertAll(point => (object)point.Status).ToArray());
		PublishOutputValue(RequireOutput("EdgePointNum"), new object[] { outcome.Points.Count });

		SevIO ellipse = RequireOutput("OutputEllipse");
		PublishOutputValue(ellipse.Children["Center Point"].Children["OutputEllipseCenterX"], new object[] { (float)outcome.Ellipse.CenterX });
		PublishOutputValue(ellipse.Children["Center Point"].Children["OutputEllipseCenterY"], new object[] { (float)outcome.Ellipse.CenterY });
		PublishOutputValue(ellipse.Children["OutputEllipseMajorRadius"], new object[] { (float)outcome.Ellipse.MajorRadius });
		PublishOutputValue(ellipse.Children["OutputEllipseMinorRadius"], new object[] { (float)outcome.Ellipse.MinorRadius });
		PublishOutputValue(ellipse.Children["OutputEllipseAngle"], new object[] { (float)outcome.Ellipse.AngleDegrees });

		SevIO ring = RequireOutput("OutputEllipseRing");
		PublishOutputValue(ring.Children["RCenter Point"].Children["OutputEllipseRingCenterX"],
			outcome.Ring.ConvertAll(item => (object)(float)item.CenterX).ToArray());
		PublishOutputValue(ring.Children["RCenter Point"].Children["OutputEllipseRingCenterY"],
			outcome.Ring.ConvertAll(item => (object)(float)item.CenterY).ToArray());
		PublishOutputValue(ring.Children["OutputEllipseRingMajorRadius"],
			outcome.Ring.ConvertAll(item => (object)(float)item.MajorRadius).ToArray());
		PublishOutputValue(ring.Children["OutputEllipseRingMinorRadius"],
			outcome.Ring.ConvertAll(item => (object)(float)item.MinorRadius).ToArray());
		PublishOutputValue(ring.Children["OutputEllipseRingAngle"],
			outcome.Ring.ConvertAll(item => (object)(float)item.AngleDegrees).ToArray());

		SevIO roiPort = RequireOutput("ROI");
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { (float)box.CenterX });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { (float)box.CenterY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { (float)box.Width });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { (float)box.Height });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { (float)box.AngleDegrees });
	}

	/// <summary>
	/// 读屏蔽区多边形（<c>ExternRoiType</c>）：ROISelecter 写回归一化坐标，按图像尺寸换算为像素
	/// （ROISelecter.cs:2585-2610 → GetNormalizeParseBytes）。未绘制屏蔽区时参数为 2 字节空头（[0][0]）。
	/// </summary>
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

	/// <summary>
	/// 读上游屏蔽区（<c>InputBlindPolygonString</c>）。口径来自原厂 IMVSBinaryModu.dll FUN_18001bb20：
	/// 端口按索引取字符串数组（每个元素一个多边形），元素内是逗号分隔的扁平像素坐标 X0,Y0,X1,Y1,...；
	/// 坐标必须成对（奇数即返回 0xe000030b）、单个多边形最多 32 点、最多 64 个多边形。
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
	/// （证据同 LineFindModule.PublishFixture）。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("椭圆查找缺少输出端口 Output Position Correction Info（位置修正夹具）");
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
			$"椭圆查找缺少输出端口 {portName}（检查 IMVSEllipseFindModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"椭圆查找缺少参数 {key}（检查 IMVSEllipseFindModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"椭圆查找参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"椭圆查找缺少参数 {key}（检查 IMVSEllipseFindModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}
}
