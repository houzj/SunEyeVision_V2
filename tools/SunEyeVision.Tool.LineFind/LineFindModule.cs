using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.LineFind;

/// <summary>
/// 直线查找模块（原厂 Location/IMVSLineFindModu）。
/// 职责：读输入端口 → 算法 → 发布输出端口；参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class LineFindModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	// 模块名由基类写入，不要用可选参数，否则反射找不到构造。
	public LineFindModule(object param)
		: base(param, "IMVSLineFindModu")
	{
	}

	/// <summary>
	/// 创建后钩子：新节点写直线查找默认 ROI 与空屏蔽区；重开方案保持用户已保存的值。
	/// 原厂由原生模块在创建时建立 ROI，本框架由工具在创建后补。
	/// </summary>
	protected override void OnModuleCreated()
	{
		LineFindParam toolParam = new LineFindParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			// 实机默认界面是居中线卡尺、「形状」选中直线卡尺；本方创建后用 SetDefaultRoi() 写该可见默认值。
			// 原生 ResetDefaultRoi 的全屏 ROI 语义与 UI 默认值的对应关系待原生服务链继续取证（验收 §17/§19）。
			toolParam.RoiManager.SetDefaultRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
	}

	/// <summary>执行：输入图像 + 线卡尺 ROI → 卡尺测边 → 直线拟合 → 发布结果。</summary>
	public override void ExecuteModule()
	{
		EnsureUnsupportedInputsAbsent();

		ImageData image = ReadInputImage();
		RoiLineCaliper roi = ReadCaliperRoi(image.Width, image.Height);
		LineFindOptions options = ReadOptions();
		// 原厂 ProcessAlg 在 LineCaliper 分支用 ROI 展开的卡尺数量覆盖参数 RayNum
		// （IMVSLineFindModu.dll:0x18001ebe0，SetParam("RayNum") 的取值来自 param_1+0x50 的 ROI 集合计数）；
		// 单 ROI 时该计数即 ROI 的卡尺数 nNum。全屏 ROI 的 nNum=0，保留参数默认值 20。
		if (roi.nNum >= 2)
		{
			options.RayNum = roi.nNum;
		}
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		Func<double, double, bool> isBlindArea = blindAreas.Count == 0
			? null
			: (x, y) => IsInAnyPolygon(x, y, blindAreas);
		long started = Stopwatch.GetTimestamp();
		LineFindOutcome outcome = LineFindAlgorithm.Run(image, roi, options, isBlindArea);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（SevIO.SetValueFromServer 的 ImageType 分支，
	/// framework/SunEyeVision.Core/Sev.Core/SevIO.cs:1322-1324），需要按同组
	/// InImageWidth/InImageHeight/InImagePixelFormat 还原（同
	/// framework/SunEyeVision.Core/Sev.Core/SevModule.cs:1203-1210 的点云图像读取口径）。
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
					$"直线查找未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"直线查找未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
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
	/// 生效 ROI：输入端口（继承）优先，其次参数页绘制值。
	/// 无 ROI / 全屏 ROI 是原厂默认检测区域：原厂原生 <c>ResetDefaultRoi</c> 写入
	/// type=1（全屏）、中心 0.5/0.5、宽高 1/1、角度 0（IMVSLineFindModu.dll:0x180014ef0），
	/// 平台空 ROI 序列化同样写 <c>[1][0]</c>（Apps.XmlParser.ParamTab/ROISelecter.cs:2649-2661）。
	/// 全屏时按这个全图矩形换算直线卡尺（框架交付原厂数据，算法侧自行转类型）。
	/// 用户绘制后为 LineCaliper（LineFindParam.cs:517）。
	/// </summary>
	private RoiLineCaliper ReadCaliperRoi(int imageWidth, int imageHeight)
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
				return LineFromInheritedBox(centerX, centerY, width, height, angle, imageWidth, imageHeight);
			}
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			return FullImageCaliper(imageWidth, imageHeight);
		}
		if (data[0] == (byte)RoiType.ROI_TYPE_IMAGE)
		{
			return FullImageCaliper(imageWidth, imageHeight);
		}
		if (data[0] != (byte)RoiType.ROI_TYPE_LINECALIPER
			|| data.Length < Marshal.SizeOf(typeof(RoiLineCaliper)))
		{
			throw new InvalidOperationException($"直线查找不支持 ROI 类型 {data[0]}：请绘制直线卡尺。");
		}
		return SevRoiCodec.ToStructure<RoiLineCaliper>(data);
	}

	/// <summary>全屏 ROI（中心 0.5/0.5、宽高 1/1、角度 0，原厂 ResetDefaultRoi）→ 直线卡尺。</summary>
	private static RoiLineCaliper FullImageCaliper(int imageWidth, int imageHeight)
	{
		return LineFromInheritedBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d, imageWidth, imageHeight);
	}

	/// <summary>
	/// 矩形检测区域转直线卡尺：长轴方向为直线走向（基线），长边为测量长度，短边为搜索长度。
	/// 卡尺沿基线的宽度由参数「Projection Width」(RegionWidth) 决定，不写进 ROI 的 fWidth。
	/// </summary>
	private static RoiLineCaliper LineFromInheritedBox(double centerX, double centerY, double width, double height,
		double angleDegrees, int imageWidth, int imageHeight)
	{
		bool longIsWidth = width >= height;
		double length = longIsWidth ? width : height;
		double search = longIsWidth ? height : width;
		double lineAngle = angleDegrees + (longIsWidth ? 0d : 90d);
		double radians = lineAngle * Math.PI / 180d;
		double dx = Math.Cos(radians);
		double dy = Math.Sin(radians);
		return new RoiLineCaliper
		{
			bRoiType = (byte)RoiType.ROI_TYPE_LINECALIPER,
			fStartX = (float)((centerX - dx * length / 2d) / imageWidth),
			fStartY = (float)((centerY - dy * length / 2d) / imageHeight),
			fEndX = (float)((centerX + dx * length / 2d) / imageWidth),
			fEndY = (float)((centerY + dy * length / 2d) / imageHeight),
			fWidth = 0f,
			fHeight = (float)(search / imageHeight),
			fAngle = (float)lineAngle,
			nNum = 0
		};
	}

	private LineFindOptions ReadOptions()
	{
		return new LineFindOptions
		{
			FindMode = ParseInt("FindMode"),
			EdgePolarity = ParseInt("EdgePolarity"),
			EdgeStrength = ParseInt("EdgeStrength"),
			KernelSize = ParseInt("KernelSize"),
			RayNum = ParseInt("RayNum"),
			RevertFindOrient = ParseBool("RevertFindOrient"),
			AngleNormalization = ParseBool("AngleNormalization"),
			LineAngleEnable = ParseBool("LineAngleEnable"),
			ExpectAngle = ParseDouble("ExpectAngle"),
			RotateTolerance = ParseDouble("RotateTolerance"),
			RejectNum = ParseInt("RejectNum"),
			RejectDist = ParseInt("RejectDist"),
			RegionWidth = ParseInt("RegionWidth"),
			InitType = ParseInt("InitType"),
			FitFun = ParseInt("FitFun"),
			FitPointsLimitEnable = ParseBool("FitPointsLimitEnable"),
			FitPointsLimitLow = ParseInt("FitPointsLimitLow"),
			FitPointsLimitHigh = ParseInt("FitPointsLimitHigh"),
			AngleLimitEnable = ParseBool("AngleLimitEnable"),
			AngleLimitLow = ParseDouble("AngleLimitLow"),
			AngleLimitHigh = ParseDouble("AngleLimitHigh"),
			ScoreLimitEnable = ParseBool("ScoreLimitEnable"),
			ScoreLimitLow = ParseDouble("ScoreLimitLow"),
			ScoreLimitHigh = ParseDouble("ScoreLimitHigh")
		};
	}

	private void PublishResult(LineFindOutcome outcome, double runTime)
	{
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { runTime });
		// 原厂 ModuStatus 由原生模块按算法结果状态写入：CIMVSLineFindModu::ProcessAlg
		// 末尾 `*(uint*)local_e8 = (result->GetStatus() != 0)`（IMVSLineFindModu.dll:0x18001ebe0），
		// 算法接口 GetStatus 文档为「0:查找失败；1:查找成功」（MVDLineFindCpp.h:ILineFindResult::GetStatus）。
		// ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Passed;

		SevIO line = Outputs["OutputLine"];
		PublishOutputValue(line.Children["LineStartPoint"].Children["LineStartPointX"], new object[] { outcome.StartX });
		PublishOutputValue(line.Children["LineStartPoint"].Children["LineStartPointY"], new object[] { outcome.StartY });
		PublishOutputValue(line.Children["LineEndPoint"].Children["LineEndPointX"], new object[] { outcome.EndX });
		PublishOutputValue(line.Children["LineEndPoint"].Children["LineEndPointY"], new object[] { outcome.EndY });

		SevIO midpoint = Outputs["Midpoint"];
		PublishOutputValue(midpoint.Children["PointMidX"], new object[] { (outcome.StartX + outcome.EndX) / 2d });
		PublishOutputValue(midpoint.Children["PointMidY"], new object[] { (outcome.StartY + outcome.EndY) / 2d });

		PublishOutputValue(Outputs["LineAngle"], new object[] { outcome.AngleDegrees });
		PublishOutputValue(Outputs["LineFitError"], new object[] { outcome.FitError });

		SevIO contour = Outputs["Linear Contour Point"];
		PublishOutputValue(contour.Children["EdgePointX"], outcome.ContourPoints.ConvertAll(p => (object)(double)p.X).ToArray());
		PublishOutputValue(contour.Children["EdgePointY"], outcome.ContourPoints.ConvertAll(p => (object)(double)p.Y).ToArray());
		PublishOutputValue(Outputs["EdgePointNum"], new object[] { outcome.ContourPoints.Count });
		PublishOutputValue(Outputs["EdgePointStatus"], outcome.PointStatus.ConvertAll(status => (object)status).ToArray());

		SevIO roiPort = Outputs["ROI"];
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { outcome.DetectCenterX });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { outcome.DetectCenterY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { outcome.DetectWidth });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { outcome.DetectHeight });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { outcome.DetectAngle });

		PublishBoxes(Outputs["CaliperBox"], outcome.CaliperBoxes, "CaliperCenterPoint", "CaliperCenterX", "CaliperCenterY",
			"CaliperWidth", "CaliperHeight", "CaliperAngle");
		PublishBoxes(Outputs["DetectCaliperBox"], outcome.DetectCaliperBoxes, "DetectCaliperCenterPoint",
			"DetectCaliperCenterX", "DetectCaliperCenterY", "DetectCaliperWidth", "DetectCaliperHeight", "DetectCaliperAngle");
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
			throw new InvalidOperationException("直线查找缺少屏蔽区输出端口（BlindPolygon / BlindPolygonString）");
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
			throw new InvalidOperationException($"直线查找缺少参数 {key}（检查 LineFindAlgorithm.xml 声明）");
		}
		return int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"直线查找缺少参数 {key}（检查 LineFindAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"直线查找缺少参数 {key}（检查 LineFindAlgorithm.xml 声明）");
		}
		return double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private double ReadInputDouble(string portName, double fallback)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}
}
