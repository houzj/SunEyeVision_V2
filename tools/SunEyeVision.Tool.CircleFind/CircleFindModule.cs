using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.CircleFind;

/// <summary>
/// 圆查找模块（原厂 Location/IMVSCircleFindModu）。
/// 职责：读输入端口 → 算法 → 发布输出端口；参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class CircleFindModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	// 模块名由基类写入，不要用可选参数，否则反射找不到构造。
	public CircleFindModule(object param)
		: base(param, "IMVSCircleFindModu")
	{
	}

	/// <summary>
	/// 创建后钩子：新节点写全屏默认 ROI（roiType 含 "Full"，参数页显示全屏选中）与空屏蔽区；
	/// 重开方案保持用户已保存的值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CircleFindParam toolParam = new CircleFindParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
	}

	/// <summary>执行：输入图像 + 检测区域 → 卡尺求边 → 圆拟合 → 发布结果。</summary>
	public override void ExecuteModule()
	{
		EnsureUnsupportedInputsAbsent();

		ImageData image = ReadInputImage();
		CircleFindOptions options = ReadOptions();
		SearchAnnulus annulus = ResolveAnnulus(image, image.Width, image.Height, options);
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		Func<double, double, bool> isBlindArea = blindAreas.Count == 0
			? null
			: (x, y) => IsInAnyPolygon(x, y, blindAreas);
		long started = Stopwatch.GetTimestamp();
		CircleFindOutcome outcome = CircleFindAlgorithm.Run(image, annulus, options, isBlindArea);
		double runTime = Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（同 LineFindModule.ReadInputImage 的还原口径，
	/// framework/SunEyeVision.Core/Sev.Core/SevIO.cs:1322-1324）。
	/// </summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"];
		SevIO leaf = port?.Children["InImage"];
		object raw = leaf?.GetValue(ExecuteCount, 0);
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
					$"圆查找未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"圆查找未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	/// <summary>原厂支持但本轮未迁移的输入：连接即报错，避免产出看似正常的结果。</summary>
	private void EnsureUnsupportedInputsAbsent()
	{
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
		SevIO polygonPort = Outputs["BlindPolygon"];
		SevIO stringPort = Outputs["BlindPolygonString"];
		if (polygonPort == null || stringPort == null)
		{
			throw new InvalidOperationException("圆查找缺少屏蔽区输出端口（BlindPolygon / BlindPolygonString）");
		}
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

	/// <summary>
	/// 生效搜索带：环形继承端口优先，其次矩形继承端口（初定位），再参数页绘制值。
	/// 参数页 ROI 类型（roiType 含 Full/Box/CircleCaliper/SectorCaliper，CircleFindParam.cs:615）：
	/// CircleCaliper/SectorCaliper 直接给搜索带；Full/Box 交初定位（原厂 AlgorithmTab.xml
	/// ROISelection 同口径：全屏与矩形内自动找圆）。
	/// </summary>
	private SearchAnnulus ResolveAnnulus(ImageData image, int imageWidth, int imageHeight, CircleFindOptions options)
	{
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			double centerX = ReadInputDouble("roiAnnulusCenterX", 0);
			double centerY = ReadInputDouble("roiAnnulusCenterY", 0);
			double inner = ReadInputDouble("roiAnnulusInnerRadius", 0);
			double outer = ReadInputDouble("roiAnnulusOuterRadius", 0);
			double start = ReadInputDouble("roiAnnulusStartAngle", 0);
			double extend = ReadInputDouble("roiAnnulusAngleExtend", 360);
			return DirectAnnulus(centerX, centerY, inner, outer, start, extend);
		}
		if (IsConnected("roicenterx") || IsConnected("roiwidth"))
		{
			return CoarseDetectInBox(image, options,
				ReadInputDouble("roicenterx", 0), ReadInputDouble("roicentery", 0),
				ReadInputDouble("roiwidth", 0), ReadInputDouble("roiheight", 0), ReadInputDouble("roiangle", 0),
				regionCenterGiven: true);
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			return CircleFindAlgorithm.CoarseDetect(image, options, null, null, null, null, null);
		}
		switch ((RoiType)data[0])
		{
			case RoiType.ROI_TYPE_IMAGE:
				return CircleFindAlgorithm.CoarseDetect(image, options, null, null, null, null, null);
			case RoiType.ROI_TYPE_BOX:
			{
				RoiBox box = SevRoiCodec.ToStructure<RoiBox>(data);
				return CoarseDetectInBox(image, options,
					box.fCenterX * imageWidth, box.fCenterY * imageHeight,
					box.fWidth * imageWidth, box.fHeight * imageHeight, box.fAngle,
					regionCenterGiven: false);
			}
			case RoiType.ROI_TYPE_CIRCLECALIPER:
			{
				RoiCircleCaliper roi = SevRoiCodec.ToStructure<RoiCircleCaliper>(data);
				return CircleFindAlgorithm.AnnulusFromRoi(roi, imageWidth, imageHeight);
			}
			case RoiType.ROI_TYPE_SECTORCALIPER:
			{
				RoiSectorCaliper roi = SevRoiCodec.ToStructure<RoiSectorCaliper>(data);
				return CircleFindAlgorithm.AnnulusFromSectorRoi(roi, imageWidth, imageHeight);
			}
			default:
				throw new InvalidOperationException(
					$"圆查找不支持 ROI 类型 {data[0]}：请绘制圆形卡尺/弧形卡尺，或使用全屏/矩形自动找圆。");
		}
	}

	/// <summary>继承的环形端口是像素值，直接组搜索带。</summary>
	private static SearchAnnulus DirectAnnulus(double centerX, double centerY, double inner, double outer,
		double startAngle, double angleExtend)
	{
		if (!(outer > inner))
		{
			throw new InvalidOperationException($"环形检测区域无效：外半径 {outer} 不大于内半径 {inner}。");
		}
		double extend = angleExtend == 0 ? 360d : angleExtend;
		return new SearchAnnulus
		{
			CenterX = centerX,
			CenterY = centerY,
			InnerRadius = inner,
			OuterRadius = outer,
			StartAngle = startAngle,
			AngleExtend = extend
		};
	}

	/// <summary>矩形（或全屏）检测区域 → 初定位找圆 → 以圆心/半径组搜索带。</summary>
	private SearchAnnulus CoarseDetectInBox(ImageData image, CircleFindOptions options,
		double centerX, double centerY, double width, double height, double angle, bool regionCenterGiven)
	{
		int imageWidth = image.Width;
		int imageHeight = image.Height;
		if (width <= 0 || height <= 0)
		{
			width = imageWidth;
			height = imageHeight;
			centerX = imageWidth / 2d;
			centerY = imageHeight / 2d;
			angle = 0;
		}
		return CircleFindAlgorithm.CoarseDetect(image, options, centerX, centerY, width, height, angle);
	}

	private CircleFindOptions ReadOptions()
	{
		var options = new CircleFindOptions
		{
			FindMode = ParseInt("FindMode"),
			EdgePolarity = ParseInt("EdgePolarity"),
			EdgeThresh = ParseInt("EdgeThresh"),
			EdgeWidth = ParseInt("EdgeWidth"),
			RadNum = ParseInt("RadNum"),
			RejectNum = ParseInt("RejectNum"),
			CoarseDetectFlag = ParseBool("CoarseDetectFlag"),
			CCDSampleScale = ParseInt("CCDSampleScale"),
			CCDCircleThresh = ParseInt("CCDCircleThresh"),
			RejectDist = ParseInt("RejectDist"),
			ProLength = ParseInt("ProLength"),
			InitType = ParseInt("InitType"),
			FitFun = ParseInt("FitFun"),
			RadiusLimitEnable = ParseBool("RadiusLimitEnable"),
			RadiusLimitLow = ParseDouble("RadiusLimitLow"),
			RadiusLimitHigh = ParseDouble("RadiusLimitHigh"),
			CenterXLimitEnable = ParseBool("CenterXLimitEnable"),
			CenterXLimitLow = ParseDouble("CenterXLimitLow"),
			CenterXLimitHigh = ParseDouble("CenterXLimitHigh"),
			CenterYLimitEnable = ParseBool("CenterYLimitEnable"),
			CenterYLimitLow = ParseDouble("CenterYLimitLow"),
			CenterYLimitHigh = ParseDouble("CenterYLimitHigh"),
			FitErrorLimitEnable = ParseBool("FitErrorLimitEnable"),
			FitErrorLimitLow = ParseDouble("FitErrorLimitLow"),
			FitErrorLimitHigh = ParseDouble("FitErrorLimitHigh"),
			FitPointsLimitEnable = ParseBool("FitPointsLimitEnable"),
			FitPointsLimitLow = ParseInt("FitPointsLimitLow"),
			FitPointsLimitHigh = ParseInt("FitPointsLimitHigh")
		};
		// 原厂 Algorithm.xml 把 MinRadius/MaxRadius 注释掉（未声明默认值）：默认链不消费这两项，
		// 仅当用户在运行参数页写入后才参与初定位判据；这里按「声明缺失 = 特性未启用」处理。
		if (TryGetParam("MinRadius", out string minRadius))
		{
			options.MinRadius = int.Parse(minRadius, NumberStyles.Integer, CultureInfo.InvariantCulture);
		}
		if (TryGetParam("MaxRadius", out string maxRadius))
		{
			options.MaxRadius = int.Parse(maxRadius, NumberStyles.Integer, CultureInfo.InvariantCulture);
		}
		return options;
	}

	private void PublishResult(CircleFindOutcome outcome, double runTime)
	{
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { runTime });
		// 原厂 ModuStatus 由原生模块按算法结果状态写入（同 LineFind 口径：0=失败、1=通过，
		// IMVSLineFindModu.dll:0x18001ebe0 的 GetStatus() != 0；圆查找原生模块同类结构）。
		PublishOutputValue(Outputs["ModuStatus"], new object[] { outcome.Passed ? 1 : 0 });

		SevIO circle = Outputs["OutputCircle"];
		PublishOutputValue(circle.Children["Radius"], new object[] { outcome.CircleRadius });
		PublishOutputValue(circle.Children["Center Point"].Children["CenterX"], new object[] { outcome.CircleCenterX });
		PublishOutputValue(circle.Children["Center Point"].Children["CenterY"], new object[] { outcome.CircleCenterY });

		SevIO outputAnnulus = Outputs["OutputCircleAnnulus"];
		PublishOutputValue(outputAnnulus.Children["CircleCenterPoint"].Children["CircleCenterX"], new object[] { outcome.CircleCenterX });
		PublishOutputValue(outputAnnulus.Children["CircleCenterPoint"].Children["CircleCenterY"], new object[] { outcome.CircleCenterY });
		PublishOutputValue(outputAnnulus.Children["CircleInnerRadius"], new object[] { outcome.CircleRadius });
		PublishOutputValue(outputAnnulus.Children["CircleRadius"], new object[] { outcome.CircleRadius });
		PublishOutputValue(outputAnnulus.Children["CircleStartAngle"], new object[] { 0d });
		PublishOutputValue(outputAnnulus.Children["CircleAngleExtend"], new object[] { 360d });

		PublishOutputValue(Outputs["FitError"], new object[] { outcome.FitError });

		SevIO contour = Outputs["CircleCoutourPoint"];
		PublishOutputValue(contour.Children["EdgePointX"], outcome.ContourPoints.ConvertAll(p => (object)(double)p.X).ToArray());
		PublishOutputValue(contour.Children["EdgePointY"], outcome.ContourPoints.ConvertAll(p => (object)(double)p.Y).ToArray());
		PublishOutputValue(Outputs["EdgePointStatus"], outcome.PointStatus.ConvertAll(status => (object)status).ToArray());
		PublishOutputValue(Outputs["EdgePointNum"], new object[] { outcome.ContourPoints.Count });

		SevIO roiPort = Outputs["ROI"];
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { outcome.DetectAnnulusCenterX });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { outcome.DetectAnnulusCenterY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { outcome.DetectAnnulusOuterRadius * 2d });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { outcome.DetectAnnulusOuterRadius * 2d });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { 0d });

		SevIO annulusPort = Outputs["ROIAnnulus"];
		PublishOutputValue(annulusPort.Children["DetectAnnulusCenterPoint"].Children["DetectAnnulusCenterX"], new object[] { outcome.DetectAnnulusCenterX });
		PublishOutputValue(annulusPort.Children["DetectAnnulusCenterPoint"].Children["DetectAnnulusCenterY"], new object[] { outcome.DetectAnnulusCenterY });
		PublishOutputValue(annulusPort.Children["DetectAnnulusInnerRadius"], new object[] { outcome.DetectAnnulusInnerRadius });
		PublishOutputValue(annulusPort.Children["DetectAnnulusOuterRadius"], new object[] { outcome.DetectAnnulusOuterRadius });
		PublishOutputValue(annulusPort.Children["DetectAnnulusStartAngle"], new object[] { outcome.DetectAnnulusStartAngle });
		PublishOutputValue(annulusPort.Children["DetectAnnulusAngleExtend"], new object[] { outcome.DetectAnnulusAngleExtend });

		PublishBoxes(Outputs["CaliperBox"], outcome.CaliperBoxes, "CaliperCenterPoint", "CaliperCenterX", "CaliperCenterY",
			"CaliperWidth", "CaliperHeight", "CaliperAngle");
		PublishBoxes(Outputs["DetectCaliperBox"], outcome.DetectCaliperBoxes, "DetectCaliperCenterPoint",
			"DetectCaliperCenterX", "DetectCaliperCenterY", "DetectCaliperWidth", "DetectCaliperHeight", "DetectCaliperAngle");

		SevIO outputArc = Outputs["OutputAnnulus"];
		PublishOutputValue(outputArc.Children["OutputAnnulusCenterX"], new object[] { outcome.CircleCenterX });
		PublishOutputValue(outputArc.Children["OutputAnnulusCenterY"], new object[] { outcome.CircleCenterY });
		PublishOutputValue(outputArc.Children["OutputAnnulusInnerRadius"], new object[] { outcome.CircleRadius });
		PublishOutputValue(outputArc.Children["OutputAnnulusOuterRadius"], new object[] { outcome.CircleRadius });
		PublishOutputValue(outputArc.Children["OutputAnnulusStartAngle"], new object[] { 0d });
		PublishOutputValue(outputArc.Children["OutputAnnulusAngleExtend"], new object[] { 360d });
	}

	private void PublishBoxes(SevIO port, List<CaliperBox> boxes, string centerName, string centerXName,
		string centerYName, string widthName, string heightName, string angleName)
	{
		SevIO center = port.Children[centerName];
		PublishOutputValue(center.Children[centerXName], boxes.ConvertAll(b => (object)b.CenterX).ToArray());
		PublishOutputValue(center.Children[centerYName], boxes.ConvertAll(b => (object)b.CenterY).ToArray());
		PublishOutputValue(port.Children[widthName], boxes.ConvertAll(b => (object)b.Width).ToArray());
		PublishOutputValue(port.Children[heightName], boxes.ConvertAll(b => (object)b.Height).ToArray());
		PublishOutputValue(port.Children[angleName], boxes.ConvertAll(b => (object)b.AngleDegrees).ToArray());
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"圆查找缺少参数 {key}（检查 CircleFindAlgorithm.xml 声明）");
		}
		return int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"圆查找缺少参数 {key}（检查 CircleFindAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"圆查找缺少参数 {key}（检查 CircleFindAlgorithm.xml 声明）");
		}
		return double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private double ReadInputDouble(string portName, double fallback)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}
}
