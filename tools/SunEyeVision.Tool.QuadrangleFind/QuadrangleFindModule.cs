using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.QuadrangleFind;

/// <summary>
/// 四边形查找模块（原厂 Location/IMVSQuadrangleFindModu）。
/// 职责：读输入端口 → 4 个检测区测边拟合 → 组成四边形并发布输出端口；参数页与结果显示由声明包驱动，本类不建 UI。
///
/// 输出缺口登记（本实现不代填、不造假值）：
///   · OutputMask（OutMask/OutMaskWidth/OutMaskHeight/OutMaskPixelFormat）：原厂掩膜内容语义（是检测区掩膜、
///     四边形区域掩膜还是输入掩膜透传）无托管/原生证据，且参数页开关 OutputMaskImage 由组控件提供
///     （modules/Group.xml:2605-2619，默认 False），本实现不发布该端口，报告逐条登记；
///   · AngleBisectorIntersection / AngleBisector1 / AngleBisector1Angle / AngleBisector2 / AngleBisector2Angle：
///     「对边角平分线」存在两种同样合理的几何定义（对边所在直线夹角的平分线 vs 对角顶点角的平分线），
///     原生实现不可取证，本实现发布空数组，报告逐条登记。
/// </summary>
public class QuadrangleFindModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public QuadrangleFindModule(object param)
		: base(param, "IMVSQuadrangleFindModu")
	{
	}

	/// <summary>
	/// 创建后钩子：补屏蔽区空头 + 写 RoiType 原厂默认四框。
	///
	/// RoiType 取证：本工具原厂原生 DLL 有自有 ResetDefaultRoi 覆写
	/// （CIMVSQuadrangleFindModu::ResetDefaultRoi，IMVSQuadrangleFindModu.dll 0x1800252c0，
	/// mangled ?ResetDefaultRoi@CIMVSQuadrangleFindModu@@EEAAHPEAU_BASE_MODU_ROI_DATA@CVmAlgModuleBase@@@Z，
	/// REA/Ghidra 反编译 + 原始指令双重核对；原始记录 .tmp/quadrangle-yellow/decomp/functions/0x1800252c0.c
	/// 与 .tmp/quadrangle-yellow/instructions.json）。四边形是多边形类，但原厂此覆写把
	/// iRoiTypeIndex 写为 IMVS_ROI_TYPE_BOX(2)，压入 4 条归一化矩形（非 polygon、非基类 IMAGE(1)），
	/// 每条 5×float（CenterX,CenterY,Width,Height,Angle；单位 float32 小端）：
	///   ①(0.5, 0.35, 0.25, 0.25, 0)   ②(0.75, 0.5, 0.5, 0.15, 90)
	///   ③(0.5, 0.65, 0.25, 0.25, 0)   ④(0.25, 0.5, 0.5, 0.15, 90)
	/// 按原厂 GenerateMultipleROIMsg 口径（同族 EdgeWidthFind 已验证的序列化）：
	/// 每条 [2][0] + 20B 载荷 = 22B，4 条共 88 字节。
	/// 仅键不存在时写，重开方案不覆盖用户已保存值。
	///
	/// ExternRoiType 取证：参数页经 GroupLinkItem 引入 Group.xml 的 ExternROITypeGroup
	/// （其 ROISelecter_Extern Name="ExternRoiType"），屏蔽区控件读取二进制参数 ExternRoiType；
	/// 本类 EnsureEmptyExternRoi（QuadrangleFindParam.cs）写空头 [0][0]，口径同 EdgeWidthFindModule.cs:42-45。
	/// </summary>
	protected override void OnModuleCreated()
	{
		QuadrangleFindParam toolParam = new QuadrangleFindParam(ID);
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
		SetBinaryParamDefault("RoiType", new byte[]
		{
			// ① Center(0.5,0.35) W0.25 H0.25 A0
			0x02, 0x00,
			0x00, 0x00, 0x00, 0x3F,
			0x33, 0x33, 0xB3, 0x3E,
			0x00, 0x00, 0x80, 0x3E,
			0x00, 0x00, 0x80, 0x3E,
			0x00, 0x00, 0x00, 0x00,
			// ② Center(0.75,0.5) W0.5 H0.15 A90
			0x02, 0x00,
			0x00, 0x00, 0x40, 0x3F,
			0x00, 0x00, 0x00, 0x3F,
			0x00, 0x00, 0x00, 0x3F,
			0x9A, 0x99, 0x19, 0x3E,
			0x00, 0x00, 0xB4, 0x42,
			// ③ Center(0.5,0.65) W0.25 H0.25 A0
			0x02, 0x00,
			0x00, 0x00, 0x00, 0x3F,
			0x66, 0x66, 0x26, 0x3F,
			0x00, 0x00, 0x80, 0x3E,
			0x00, 0x00, 0x80, 0x3E,
			0x00, 0x00, 0x00, 0x00,
			// ④ Center(0.25,0.5) W0.5 H0.15 A90
			0x02, 0x00,
			0x00, 0x00, 0x80, 0x3E,
			0x00, 0x00, 0x00, 0x3F,
			0x00, 0x00, 0x00, 0x3F,
			0x9A, 0x99, 0x19, 0x3E,
			0x00, 0x00, 0xB4, 0x42
		});
	}

	/// <summary>执行：输入图像 + 4 个检测区 → 4 条边 → 四边形 → 发布结果。</summary>
	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		QuadrangleFindBox[] boxes = ReadBoxes(image.Width, image.Height);
		QuadrangleFindOptions options = ReadOptions();

		long started = Stopwatch.GetTimestamp();
		QuadrangleFindOutcome outcome = QuadrangleFindAlgorithm.Run(image, boxes, options);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
		PublishBlindAreas(ReadInheritedBlindAreas());
		PublishFixture();
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（framework/SunEyeVision.Core/Sev.Core/SevIO.cs:1322-1324）。
	/// </summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"四边形查找工具缺少输入端口 InputImage（检查 IMVSQuadrangleFindModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"四边形查找工具缺少输入端口 InputImage/InImage（检查 IMVSQuadrangleFindModu.xml 声明）");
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
					$"四边形查找工具未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"四边形查找工具未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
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
	/// 4 个检测区：优先继承端口（InputROI0..InputROI3，随 InheritWay=By Parameter），否则读参数页绘制的
	/// RoiType 二进制（条目流，条目为 RoiBox 归一化值）。端口顺序即 ROI1..ROI4。
	/// </summary>
	private QuadrangleFindBox[] ReadBoxes(int imageWidth, int imageHeight)
	{
		if (Enumerable.Range(0, 4).All(at => IsConnected("Roi" + at + "CenterX")))
		{
			QuadrangleFindBox[] inherited = new QuadrangleFindBox[4];
			for (int at = 0; at < 4; at++)
			{
				string centerXKey = "Roi" + at + "CenterX";
				inherited[at] = new QuadrangleFindBox(
					ReadInputDouble(centerXKey, 0),
					ReadInputDouble("Roi" + at + "CenterY", 0),
					ReadInputDouble("Roi" + at + "Width", 0),
					ReadInputDouble("Roi" + at + "Height", 0),
					ReadInputDouble("Roi" + at + "Angle", 0));
				if (!(inherited[at].Width > 0) || !(inherited[at].Height > 0))
				{
					throw new InvalidOperationException(
						$"四边形查找继承检测区 {at + 1}（InputROI{at}，{centerXKey} 已连接）数据不全：" +
						$"中心=({inherited[at].CenterX},{inherited[at].CenterY})，宽={inherited[at].Width}，高={inherited[at].Height}");
				}
			}
			return inherited;
		}

		List<QuadrangleFindBox> boxes = ReadRoiTypeBoxes(imageWidth, imageHeight);
		if (boxes.Count != 4)
		{
			throw new InvalidOperationException(
				$"四边形查找需要 4 个矩形检测区（原厂 ROISelection=QuadraBox），当前参数页 RoiType 只取到 {boxes.Count} 个。" +
				"请在参数页绘制/添加 4 个矩形检测区，或把 InputROI0..InputROI3 四个端口全部接上。" +
				"（原厂 QuadraBox 出厂四框几何未取证，本实现不代填默认值）");
		}
		return boxes.ToArray();
	}

	private List<QuadrangleFindBox> ReadRoiTypeBoxes(int imageWidth, int imageHeight)
	{
		List<QuadrangleFindBox> boxes = new List<QuadrangleFindBox>();
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length == 0)
		{
			return boxes;
		}
		List<byte[]> entries;
		try
		{
			entries = SevRoiCodec.ParseEntries(data);
		}
		catch (SevCoreException exception)
		{
			throw new InvalidOperationException(
				$"四边形查找参数 RoiType 的 ROI 二进制无法解析（{exception.Message}）；请在参数页重画 4 个矩形检测区", exception);
		}
		foreach (byte[] entry in entries)
		{
			switch (entry[0])
			{
				case (byte)RoiType.ROI_TYPE_BOX:
				{
					RoiBox box = SevRoiCodec.ToStructure<RoiBox>(entry);
					boxes.Add(new QuadrangleFindBox(
						box.fCenterX * imageWidth,
						box.fCenterY * imageHeight,
						box.fWidth * imageWidth,
						box.fHeight * imageHeight,
						box.fAngle));
					break;
				}
				case (byte)RoiType.ROI_TYPE_IMAGE:
					throw new InvalidOperationException(
						"四边形查找的检测区是「整幅图」，无法定位四边形的四条边；请在参数页绘制 4 个矩形检测区");
				default:
					throw new NotSupportedException(
						$"四边形查找不支持 ROI 类型 {entry[0]}（原厂 ROISelection=QuadraBox，仅 4 个矩形检测区）");
			}
		}
		return boxes;
	}

	private QuadrangleFindOptions ReadOptions()
	{
		QuadrangleFindOptions options = new QuadrangleFindOptions();
		for (int at = 0; at < 4; at++)
		{
			options.Lines[at] = ReadLineOptions(at);
			options.AngleLimitEnable[at] = ParseBool(AngleLimitEnableKey(at));
			options.AngleLimitLow[at] = ParseDouble(AngleLimitLowKey(at));
			options.AngleLimitHigh[at] = ParseDouble(AngleLimitHighKey(at));
		}
		options.CentralPointXLimitEnable = ParseBool("CentralPointXLimitEnable");
		options.CentralPointXLimitLow = ParseDouble("CentralPointXLimitLow");
		options.CentralPointXLimitHigh = ParseDouble("CentralPointXLimitHigh");
		options.CentralPointYLimitEnable = ParseBool("CentralPointYLimitEnable");
		options.CentralPointYLimitLow = ParseDouble("CentralPointYLimitLow");
		options.CentralPointYLimitHigh = ParseDouble("CentralPointYLimitHigh");
		return options;
	}

	private QuadrangleFindLineOptions ReadLineOptions(int index)
	{
		return new QuadrangleFindLineOptions
		{
			FindMode = ParseInt("FindMode" + index),
			EdgePolarity = ParseInt("EdgePolarity" + index),
			EdgeThreshold = ParseInt("EdgeThreshold" + index),
			KernelSize = ParseInt("KernelSize" + index),
			CaliperNum = ParseInt("CaliperNum" + index),
			RejectNum = ParseInt("RejectNum" + index),
			RejectDist = ParseInt("RejectDist" + index),
			RegionWidth = ParseInt("RegionWidth" + index),
			InitType = ParseInt("InitType" + index),
			FitFun = ParseInt("FitFun" + index)
		};
	}

	private static string AngleLimitEnableKey(int index)
	{
		return index switch
		{
			0 => "AngleLimitFirstEnable",
			1 => "AngleLimitSecondEnable",
			2 => "AngleLimitThirdEnable",
			_ => "AngleLimitFourthEnable"
		};
	}

	private static string AngleLimitLowKey(int index)
	{
		return index switch
		{
			0 => "AngleLimitFirstLow",
			1 => "AngleLimitSecondLow",
			2 => "AngleLimitThirdLow",
			_ => "AngleLimitFourthLow"
		};
	}

	private static string AngleLimitHighKey(int index)
	{
		return index switch
		{
			0 => "AngleLimitFirstHigh",
			1 => "AngleLimitSecondHigh",
			2 => "AngleLimitThirdHigh",
			_ => "AngleLimitFourthHigh"
		};
	}

	/// <summary>回填输出（端口名照 IMVSQuadrangleFindModu.xml Output 分类逐字对应，62 个顶层输出）。</summary>
	private void PublishResult(QuadrangleFindOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		PublishOutputValue(RequireOutput("ModuStatus"), new object[] { outcome.Status });
		// 原厂状态 1 表示成功、0 表示失败；ModuStatus 既写端口也自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		string[] statusPorts = { "LineStatusFirst", "LineStatusSecond", "LineStatusThird", "LineStatusFourth" };
		for (int at = 0; at < 4; at++)
		{
			QuadrangleFindLineResult line = outcome.Lines[at];
			int index = at + 1;
			PublishOutputValue(RequireOutput(statusPorts[at]), new object[] { line.Status });
			PublishLine(RequireOutput("EdgeLine" + index), "Line" + index, line.Line);
			PublishOutputValue(RequireOutput("Line" + index + "Angle"), new object[] { (float)line.Angle });
			PublishOutputValue(RequireOutput("Line" + index + "FitError"), new object[] { (float)line.FitError });
			SevIO contour = RequireOutput("Line" + index + "ContourPoint");
			PublishOutputValue(contour.Children["Edge" + index + "PointX"],
				line.Points.Select(point => (object)(float)point.X).ToArray());
			PublishOutputValue(contour.Children["Edge" + index + "PointY"],
				line.Points.Select(point => (object)(float)point.Y).ToArray());
			PublishOutputValue(RequireOutput("Edge" + index + "PointNum"), new object[] { line.Points.Count });
			PublishOutputValue(RequireOutput("Edge" + index + "PointStatus"),
				line.PointStatus.Select(status => (object)status).ToArray());

			SevIO roi = RequireOutput("ROI" + index);
			QuadrangleFindBox box = outcome.Boxes[at];
			PublishOutputValue(roi.Children["Detect" + index + "RectCenterPoint"].Children["Detect" + index + "CenterX"],
				new object[] { (float)box.CenterX });
			PublishOutputValue(roi.Children["Detect" + index + "RectCenterPoint"].Children["Detect" + index + "CenterY"],
				new object[] { (float)box.CenterY });
			PublishOutputValue(roi.Children["Detect" + index + "Width"], new object[] { (float)box.Width });
			PublishOutputValue(roi.Children["Detect" + index + "Height"], new object[] { (float)box.Height });
			PublishOutputValue(roi.Children["Detect" + index + "Angle"], new object[] { (float)box.AngleDegrees });
		}

		PublishLine(RequireOutput("DiagonalLine1"), "DiagonalLine1", outcome.DiagonalLine1);
		PublishOutputValue(RequireOutput("DiagonalLine1Angle"), AngleValue(outcome.DiagonalLine1));
		PublishLine(RequireOutput("DiagonalLine2"), "DiagonalLine2", outcome.DiagonalLine2);
		PublishOutputValue(RequireOutput("DiagonalLine2Angle"), AngleValue(outcome.DiagonalLine2));
		PublishLine(RequireOutput("MedianLine1"), "MedianLine1", outcome.MedianLine1);
		PublishOutputValue(RequireOutput("MedianLine1Angle"), AngleValue(outcome.MedianLine1));
		PublishLine(RequireOutput("MedianLine2"), "MedianLine2", outcome.MedianLine2);
		PublishOutputValue(RequireOutput("MedianLine2Angle"), AngleValue(outcome.MedianLine2));

		for (int at = 0; at < 4; at++)
		{
			PublishOutputValue(RequireOutput("LineIntersectionAngle" + (at + 1)),
				new object[] { (float)outcome.LineIntersectionAngles[at] });
			PublishPoint(RequireOutput("Vertex" + (at + 1)), "Vertex" + (at + 1) + "Point", outcome.Vertices?[at]);
		}
		PublishPoint(RequireOutput("DiagonalLineIntersection"), "DiagonalLineIntersection", outcome.DiagonalLineIntersection);
		PublishPoint(RequireOutput("MedianLineIntersection"), "MedianLineIntersection", outcome.MedianLineIntersection);
		PublishPoint(RequireOutput("CentralPoint"), "CentralPoint", outcome.CentralPoint);

		// 未取证输出（见类注释）：发布空数组，不造假值。
		PublishPoint(RequireOutput("AngleBisectorIntersection"), "AngleBisectorIntersection", null);
		PublishLine(RequireOutput("AngleBisector1"), "AngleBisector1", null);
		PublishRefusedScalar(RequireOutput("AngleBisector1Angle"));
		PublishLine(RequireOutput("AngleBisector2"), "AngleBisector2", null);
		PublishRefusedScalar(RequireOutput("AngleBisector2Angle"));
	}

	/// <summary>
	/// 直线组合端口：<c>{prefix}StartPoint</c> → <c>{prefix}StartPointX/Y</c>、<c>{prefix}EndPoint</c> → <c>{prefix}EndPointX/Y</c>。
	/// 直线缺失（未检出/未取证）时发布空数组。
	/// </summary>
	private void PublishLine(SevIO port, string prefix, QuadrangleFindLine line)
	{
		SevIO start = port.Children[prefix + "StartPoint"];
		SevIO end = port.Children[prefix + "EndPoint"];
		if (line == null)
		{
			PublishOutputValue(start.Children[prefix + "StartPointX"], Array.Empty<object>());
			PublishOutputValue(start.Children[prefix + "StartPointY"], Array.Empty<object>());
			PublishOutputValue(end.Children[prefix + "EndPointX"], Array.Empty<object>());
			PublishOutputValue(end.Children[prefix + "EndPointY"], Array.Empty<object>());
			return;
		}
		PublishOutputValue(start.Children[prefix + "StartPointX"], new object[] { (float)line.StartX });
		PublishOutputValue(start.Children[prefix + "StartPointY"], new object[] { (float)line.StartY });
		PublishOutputValue(end.Children[prefix + "EndPointX"], new object[] { (float)line.EndX });
		PublishOutputValue(end.Children[prefix + "EndPointY"], new object[] { (float)line.EndY });
	}

	/// <summary>点组合端口：<c>{prefix}X</c> / <c>{prefix}Y</c>；点缺失时发布空数组。</summary>
	private void PublishPoint(SevIO port, string prefix, QuadrangleFindPoint point)
	{
		if (point == null)
		{
			PublishOutputValue(port.Children[prefix + "X"], Array.Empty<object>());
			PublishOutputValue(port.Children[prefix + "Y"], Array.Empty<object>());
			return;
		}
		PublishOutputValue(port.Children[prefix + "X"], new object[] { (float)point.X });
		PublishOutputValue(port.Children[prefix + "Y"], new object[] { (float)point.Y });
	}

	private object[] AngleValue(QuadrangleFindLine line)
	{
		return line == null ? Array.Empty<object>() : new object[] { (float)line.AngleDegrees };
	}

	private void PublishRefusedScalar(SevIO port)
	{
		PublishOutputValue(port, Array.Empty<object>());
	}

	/// <summary>
	/// 屏蔽区透传：参数页屏蔽区由 GroupLinkItem ExternROITypeGroup 引入的 ROISelecter_Extern 绘制，
	/// 该控件读取的二进制参数 ExternRoiType 已在 OnModuleCreated 写空头 [0][0]（避免读取失败黄框）；
	/// 本模块计算不消费自绘屏蔽区，屏蔽区只来自输入端口 InputBlindPolygonString，输出原样回填
	/// （BlindPolygon / BlindPolygonString 两个端口，同 BlobFind 的继承屏蔽区口径）。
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
		for (int at = 0; at < count; at++)
		{
			if (port.GetValue(ExecuteCount, at) is string text && !string.IsNullOrWhiteSpace(text))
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
		for (int at = 0; at < points; at++)
		{
			xs[at] = ParseInheritedCoordinate(tokens[at * 2], text);
			ys[at] = ParseInheritedCoordinate(tokens[at * 2 + 1], text);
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
		for (int at = 0; at < areas.Count; at++)
		{
			(float[] xs, float[] ys) = areas[at];
			pointNums[at] = xs.Length;
			xsByPolygon[at] = xs;
			ysByPolygon[at] = ys;
			strings[at] = FormatPolygonString(xs, ys);
		}
		PublishOutputValue(polygonPort.Children["BlindPolygonPointNum"], pointNums);
		PublishOutputValue(polygonPort.Children["BlindPolygonPoints"].Children["BlindPolygonPointsX"], xsByPolygon);
		PublishOutputValue(polygonPort.Children["BlindPolygonPoints"].Children["BlindPolygonPointsY"], ysByPolygon);
		PublishOutputValue(stringPort, strings);
	}

	private static string FormatPolygonString(float[] xs, float[] ys)
	{
		string[] pairs = new string[xs.Length];
		for (int at = 0; at < xs.Length; at++)
		{
			pairs[at] = xs[at].ToString("0.###", CultureInfo.InvariantCulture) + "," + ys[at].ToString("0.###", CultureInfo.InvariantCulture);
		}
		return string.Join(",", pairs);
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*，不做坐标换算
	/// （同 LineFindModule.PublishFixture：CVmAlgModuleBase::ProcessOutput 仅在状态为 1 时写 10 个叶子）。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("四边形查找工具缺少输出端口 Output Position Correction Info（位置修正夹具）");
		}
		string[] sources =
		{
			"FixtureInitPointX", "FixtureInitPointY", "FixtureInitAngle", "FixtureInitScaleX", "FixtureInitScaleY",
			"FixtureRunPointX", "FixtureRunPointY", "FixtureRunAngle", "FixtureRunScaleX", "FixtureRunScaleY"
		};
		(string Parent, string Leaf)[] targets =
		{
			("Output Fixtured Point", "OutputFixtureInitPointX"),
			("Output Fixtured Point", "OutputFixtureInitPointY"),
			(null, "OutputFixtureInitAngle"),
			(null, "OutputFixtureInitScaleX"),
			(null, "OutputFixtureInitScaleY"),
			("Output Unfixtured Point", "OutputFixtureRunPointX"),
			("Output Unfixtured Point", "OutputFixtureRunPointY"),
			(null, "OutputFixtureRunAngle"),
			(null, "OutputFixtureRunScaleX"),
			(null, "OutputFixtureRunScaleY")
		};
		double[] values = new double[sources.Length];
		for (int at = 0; at < sources.Length; at++)
		{
			if (!IsConnected(sources[at]))
			{
				return;
			}
			object raw = Inputs[sources[at]].GetValue(ExecuteCount, 0);
			if (raw == null)
			{
				return;
			}
			values[at] = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
		}
		values[2] = FixtureNormalizeAngle(values[2]);
		values[7] = FixtureNormalizeAngle(values[7]);
		for (int at = 0; at < values.Length; at++)
		{
			if ((at == 3 || at == 4 || at == 8 || at == 9) && values[at] == 0.0)
			{
				values[at] = 1.0;
			}
		}
		for (int at = 0; at < targets.Length; at++)
		{
			SevIO leaf = targets[at].Parent == null
				? port.Children[targets[at].Leaf]
				: port.Children[targets[at].Parent].Children[targets[at].Leaf];
			PublishOutputValue(leaf, new object[] { (float)values[at] });
		}
	}

	/// <summary>角度归一到 (-180,180]（原厂 IMVSImageFixtureModu 口径，同 LineFindModule）。</summary>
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
			$"四边形查找工具缺少输出端口 {portName}（检查 IMVSQuadrangleFindModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"四边形查找工具缺少参数 {key}（检查 IMVSQuadrangleFindModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"四边形查找工具参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"四边形查找工具缺少参数 {key}（检查 IMVSQuadrangleFindModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"四边形查找工具缺少参数 {key}（检查 IMVSQuadrangleFindModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}
}
