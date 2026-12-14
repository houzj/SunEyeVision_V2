using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.Caliper;

/// <summary>
/// 卡尺工具模块（原厂 Location/IMVSCaliperModu）。
/// 职责：读输入端口 → 卡尺测边（单边缘 / 边缘对）→ 发布输出端口；参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class CaliperModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public CaliperModule(object param)
		: base(param, "IMVSCaliperModu")
	{
	}

	/// <summary>
	/// 创建后钩子：新节点写全屏默认 ROI（roiType 含 "Full"，参数页 FullScreenEnable=True 显示全屏选中）；
	/// 重开方案保持用户已保存的值。
	/// 原厂由托管参数类构造时建立 ROI 管理器（CaliperParam.cs:1940，roiName="RoiType"、roiType="Full Box Sector"），
	/// 默认 ROI 由框架创建钩子补写（framework/.../RoiManager.cs:99-113）。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CaliperParam toolParam = new CaliperParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
	}

	/// <summary>执行：输入图像 + 检测区域 → 卡尺测边 → 发布结果。</summary>
	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		CaliperOptions options = ReadOptions();
		CaliperRegion region = ReadRegion(image.Width, image.Height);

		long started = Stopwatch.GetTimestamp();
		CaliperOutcome outcome = CaliperAlgorithm.Run(image, region, options);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
		PublishFixture();
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（framework/SunEyeVision.Core/Sev.Core/SevIO.cs:1322-1324）。
	/// </summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"卡尺工具缺少输入端口 InputImage（检查 IMVSCaliperModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"卡尺工具缺少输入端口 InputImage/InImage（检查 IMVSCaliperModu.xml 声明）");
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
					$"卡尺工具未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"卡尺工具未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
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
	/// 生效检测区域：继承端口优先（扇环 InputROIAnnulus 先于矩形 InputROI），其次参数页绘制值。
	/// 原厂 roiType "Full Box Sector"（CaliperParam.cs:1940）：整幅图 / 矩形 / 扇环。
	/// 继承端口为像素值（同 CircleFindModule.DirectAnnulus 口径）。
	/// </summary>
	private CaliperRegion ReadRegion(int imageWidth, int imageHeight)
	{
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			double centerX = ReadInputDouble("roiAnnulusCenterX", 0);
			double centerY = ReadInputDouble("roiAnnulusCenterY", 0);
			double inner = ReadInputDouble("roiAnnulusInnerRadius", 0);
			double outer = ReadInputDouble("roiAnnulusOuterRadius", 0);
			double start = ReadInputDouble("roiAnnulusStartAngle", 0);
			double extend = ReadInputDouble("roiAnnulusAngleExtend", 0);
			if (outer > inner && Math.Abs(extend) > 1e-6)
			{
				return CaliperRegion.FromAnnulus(new CaliperAnnulus(centerX, centerY, inner, outer, start, extend));
			}
		}

		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			double centerX = ReadInputDouble("roicenterx", 0);
			double centerY = ReadInputDouble("roicentery", 0);
			double width = ReadInputDouble("roiwidth", 0);
			double height = ReadInputDouble("roiheight", 0);
			double angle = ReadInputDouble("roiangle", 0);
			if (width > 0 && height > 0)
			{
				return CaliperRegion.FromBox(new CaliperBox(centerX, centerY, width, height, angle));
			}
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			return CaliperRegion.FromBox(FullImageBox(imageWidth, imageHeight));
		}
		foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
		{
			switch (entry[0])
			{
				case (byte)RoiType.ROI_TYPE_IMAGE:
					return CaliperRegion.FromBox(FullImageBox(imageWidth, imageHeight));
				case (byte)RoiType.ROI_TYPE_BOX:
				{
					RoiBox box = SevRoiCodec.ToStructure<RoiBox>(entry);
					return CaliperRegion.FromBox(new CaliperBox(
						box.fCenterX * imageWidth,
						box.fCenterY * imageHeight,
						box.fWidth * imageWidth,
						box.fHeight * imageHeight,
						box.fAngle));
				}
				case (byte)RoiType.ROI_TYPE_ANNULUS:
				{
					// 归一化口径同 CircleEdgePairInspModule.ReadParamAnnulus：中心 ÷ 宽高、半径 ÷ 图像宽。
					RoiAnnulus annulus = SevRoiCodec.ToStructure<RoiAnnulus>(entry);
					return CaliperRegion.FromAnnulus(new CaliperAnnulus(
						annulus.stCenterPoint.fX * imageWidth,
						annulus.stCenterPoint.fY * imageHeight,
						annulus.fInnerRadius * imageWidth,
						annulus.fOuterRadius * imageWidth,
						annulus.fStartAngle,
						annulus.fEndAngle - annulus.fStartAngle));
				}
				default:
					throw new NotSupportedException(
						$"卡尺工具不支持 ROI 类型 {entry[0]}：原厂 roiType 为 \"Full Box Sector\"（整幅图 / 矩形 / 扇环）");
			}
		}
		throw new NotSupportedException("卡尺工具检测区域参数 RoiType 不含任何 ROI 条目");
	}

	/// <summary>全屏检测区域：中心在图心、宽高为整幅图、角度 0。</summary>
	private static CaliperBox FullImageBox(int imageWidth, int imageHeight)
	{
		return new CaliperBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d);
	}

	private CaliperOptions ReadOptions()
	{
		EnsureSupportedScoring();
		return new CaliperOptions
		{
			EdgeMode = ParseInt("EdgeMode"),
			EdgePolarity = ParseInt("EdgePolarity"),
			Edge1Polarity = ParseInt("Edge1Polarity"),
			EdgePairWidth = ParseInt("EdgePairWidth"),
			Maximum = ParseInt("Maximum"),
			SortType = ParseInt("SortType"),
			ProjectionType = ParseInt("ProjectionType"),
			ContrastTH = ParseInt("ContrastTH"),
			HalfKernelSize = ParseInt("HalfKernelSize"),
			NumLimitEnable = ParseBool("NumLimitEnable"),
			NumLimitLow = ParseInt("NumLimitLow"),
			NumLimitHigh = ParseInt("NumLimitHigh"),
			EdgeWidthLimitEnable = ParseBool("EdgeWidthLimitEnable"),
			EdgeWidthLimitLow = ParseDouble("EdgeWidthLimitLow"),
			EdgeWidthLimitHigh = ParseDouble("EdgeWidthLimitHigh"),
			Edge0PointXLimitEnable = ParseBool("Edge0PointXLimitEnable"),
			Edge0PointXLimitLow = ParseDouble("Edge0PointXLimitLow"),
			Edge0PointXLimitHigh = ParseDouble("Edge0PointXLimitHigh"),
			Edge0PointYLimitEnable = ParseBool("Edge0PointYLimitEnable"),
			Edge0PointYLimitLow = ParseDouble("Edge0PointYLimitLow"),
			Edge0PointYLimitHigh = ParseDouble("Edge0PointYLimitHigh"),
			Edge1PointXLimitEnable = ParseBool("Edge1PointXLimitEnable"),
			Edge1PointXLimitLow = ParseDouble("Edge1PointXLimitLow"),
			Edge1PointXLimitHigh = ParseDouble("Edge1PointXLimitHigh"),
			Edge1PointYLimitEnable = ParseBool("Edge1PointYLimitEnable"),
			Edge1PointYLimitLow = ParseDouble("Edge1PointYLimitLow"),
			Edge1PointYLimitHigh = ParseDouble("Edge1PointYLimitHigh"),
			ContrastEnable = ParseBool("ContrastEnable"),
			ContrastCurve = new CaliperScoreCurve
			{
				X0 = ParseDouble("ContrastX0"),
				X1 = ParseDouble("ContrastX1"),
				XC = ParseDouble("ContrastXC"),
				Y0 = ParseDouble("ContrastY0"),
				Y1 = ParseDouble("ContrastY1"),
				Drop = ParseInt("ContrastDrop") == 1
			},
			GrayscaleEnable = ParseBool("GrayscaleEnable"),
			GrayscaleCurve = new CaliperScoreCurve
			{
				X0 = ParseDouble("GrayscaleX0"),
				X1 = ParseDouble("GrayscaleX1"),
				XC = ParseDouble("GrayscaleXC"),
				Y0 = ParseDouble("GrayscaleY0"),
				Y1 = ParseDouble("GrayscaleY1"),
				Drop = ParseInt("GrayscaleDrop") == 1
			},
			ContrastPairEnable = ParseBool("ContrastPairEnable")
		};
	}

	/// <summary>
	/// 未迁移评分组的显式拒绝（不静默忽略配置）：
	///   · FuzzyedgeFlag=True（模糊边参与，AlgorithmTab.xml:1716-1723）无算法证据；
	///   · Position / PositionNeg / PositionNorm / PositionNormNeg / SizeNorm / SizeDiffNormAsym 组
	///     （AlgorithmTab.xml:584-628 / 723-767 / 862-906 / 1001-1045 / 1143-1187 / 1421-1700）默认关闭，打开即拒绝；
	///   · SizeDiffNorm 组（AlgorithmTab.xml:1282-1326）默认开启，但出厂曲线是恒通过占位
	///     （SizeDiffNormEnable=True :80-81、Drop=1 :216-217、X0=0 :112-113、X1=1 :220-221、
	///     XC=1 :120-121、Y0=0 :124-125、Y1=100 :56-57，均指 IMVSCaliperModuAlgorithm.xml），曲线一旦改动即拒绝。
	/// 评分结果只体现在 CaliperEdgeScore（这些组没有任何分数阈值参数，见 AlgorithmTab 的 Tab_Check Result 只有
	/// 数量 / 宽度 / 点位范围判据），因此默认曲线下不参与计算与不判据等价。
	/// </summary>
	private void EnsureSupportedScoring()
	{
		if (ParseBool("FuzzyedgeFlag"))
		{
			throw new NotSupportedException(
				"卡尺工具参数 FuzzyedgeFlag=True（模糊边参与）未取证，暂不支持；请关闭「Fuzzyedge Considered」");
		}
		EnsureGroupDisabled("PositionEnable", "Position");
		EnsureGroupDisabled("PositionNegEnable", "PositionNeg");
		EnsureGroupDisabled("PositionNormEnable", "PositionNorm");
		EnsureGroupDisabled("PositionNormNegEnable", "PositionNormNeg");
		EnsureGroupDisabled("SizeNormEnable", "SizeNorm");
		EnsureGroupDisabled("SizeDiffNormAsymEnable", "SizeDiffNormAsym");
		if (ParseBool("SizeDiffNormEnable"))
		{
			EnsureGroupAtFactoryDefaults("SizeDiffNorm", new (string Key, string Value)[]
			{
				("SizeDiffNormDrop", "1"),
				("SizeDiffNormX0", "0"),
				("SizeDiffNormX1", "1"),
				("SizeDiffNormXC", "1"),
				("SizeDiffNormY0", "0"),
				("SizeDiffNormY1", "100")
			});
		}
	}

	private void EnsureGroupDisabled(string enableKey, string group)
	{
		if (ParseBool(enableKey))
		{
			throw new NotSupportedException(
				$"卡尺工具评分组 {group}（{enableKey}=True）未取证，暂不支持；请关闭该评分项或沿用出厂默认（关闭）");
		}
	}

	private void EnsureGroupAtFactoryDefaults(string group, (string Key, string Value)[] defaults)
	{
		foreach ((string key, string expected) in defaults)
		{
			string actual = Params[key]?.Trim();
			if (!string.Equals(NormalizeNumber(actual), NormalizeNumber(expected), StringComparison.OrdinalIgnoreCase))
			{
				throw new NotSupportedException(
					$"卡尺工具评分组 {group} 已偏离出厂默认（{key}={actual}，默认 {expected}）未取证，暂不支持；" +
					"请恢复该组出厂曲线或关闭该评分项");
			}
		}
	}

	private static string NormalizeNumber(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		string trimmed = text.Trim();
		if (double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			return value.ToString("R", CultureInfo.InvariantCulture);
		}
		return trimmed;
	}

	/// <summary>回填输出（端口名照 IMVSCaliperModu.xml Output 分类逐字对应，27 个顶层输出）。</summary>
	private void PublishResult(CaliperOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1 表示通过、0 表示失败；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		List<CaliperEdge> edges = outcome.Edges;
		PublishOutputValue(RequireOutput("EdgeStatus"), edges.Select(e => (object)e.Status).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdgeNum"), new object[] { edges.Count });
		PublishOutputValue(RequireOutput("CaliperEdgeScore"), edges.Select(e => (object)(float)e.Score).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdge0Polarity"), edges.Select(e => (object)e.Polarity0).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdge0Bias"), edges.Select(e => (object)(float)e.Bias0).ToArray());

		SevIO point0 = RequireOutput("EdgePoint0");
		PublishOutputValue(point0.Children["CaliperEdge0PointX"], edges.Select(e => (object)(float)e.Point0.X).ToArray());
		PublishOutputValue(point0.Children["CaliperEdge0PointY"], edges.Select(e => (object)(float)e.Point0.Y).ToArray());

		// 单边缘模式没有第二条边：Edge1 / 宽度 / 直线1 一律发布空数组，不复制 Edge0 冒充配对结果。
		List<CaliperEdge> pairs = edges.Where(e => e.Point1 != null).ToList();
		PublishOutputValue(RequireOutput("CaliperEdge1Polarity"), pairs.Select(e => (object)e.Polarity1).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdge1Bias"), pairs.Select(e => (object)(float)e.Bias1).ToArray());
		SevIO point1 = RequireOutput("EdgePoint1");
		PublishOutputValue(point1.Children["CaliperEdge1PointX"], pairs.Select(e => (object)(float)e.Point1.X).ToArray());
		PublishOutputValue(point1.Children["CaliperEdge1PointY"], pairs.Select(e => (object)(float)e.Point1.Y).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdgePairWidth"), pairs.Select(e => (object)(float)e.PairWidth).ToArray());

		SevIO line0Start = RequireOutput("Line0StartPoint");
		PublishOutputValue(line0Start.Children["Line0StartPointX"], edges.Select(e => (object)(float)e.Segment0.StartX).ToArray());
		PublishOutputValue(line0Start.Children["Line0StartPointY"], edges.Select(e => (object)(float)e.Segment0.StartY).ToArray());
		SevIO line0End = RequireOutput("Line0EndPoint");
		PublishOutputValue(line0End.Children["Line0EndPointX"], edges.Select(e => (object)(float)e.Segment0.EndX).ToArray());
		PublishOutputValue(line0End.Children["Line0EndPointY"], edges.Select(e => (object)(float)e.Segment0.EndY).ToArray());
		PublishOutputValue(RequireOutput("Line0Angle"), edges.Select(e => (object)(float)e.Segment0.AngleDegrees).ToArray());

		SevIO line1Start = RequireOutput("Line1StartPoint");
		PublishOutputValue(line1Start.Children["Line1StartPointX"], pairs.Select(e => (object)(float)e.Segment1.StartX).ToArray());
		PublishOutputValue(line1Start.Children["Line1StartPointY"], pairs.Select(e => (object)(float)e.Segment1.StartY).ToArray());
		SevIO line1End = RequireOutput("Line1EndPoint");
		PublishOutputValue(line1End.Children["Line1EndPointX"], pairs.Select(e => (object)(float)e.Segment1.EndX).ToArray());
		PublishOutputValue(line1End.Children["Line1EndPointY"], pairs.Select(e => (object)(float)e.Segment1.EndY).ToArray());
		PublishOutputValue(RequireOutput("Line1Angle"), pairs.Select(e => (object)(float)e.Segment1.AngleDegrees).ToArray());

		// 扇环检测区域：Annulus0/1 描述每条边的弧段；矩形检测区域发布空数组（原厂同样只对扇环有意义）。
		PublishArc(RequireOutput("Annulus0"), "Annulus0", edges.Select(e => e.Arc0).ToList());
		PublishArc(RequireOutput("Annulus1"), "Annulus1", pairs.Select(e => e.Arc1).ToList());

		// 隐藏输出：CaliperEdge0/1PointX1|Y1 是线段终点（Display.xml:101-113 "Edge Line Result" 用它们连边）。
		PublishOutputValue(RequireOutput("CaliperEdge0PointX1"), edges.Select(e => (object)(float)e.Segment0.EndX).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdge0PointY1"), edges.Select(e => (object)(float)e.Segment0.EndY).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdge1PointX1"), pairs.Select(e => (object)(float)e.Segment1.EndX).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdge1PointY1"), pairs.Select(e => (object)(float)e.Segment1.EndY).ToArray());

		SevIO pairArc = RequireOutput("Edge Annular Result");
		List<CaliperArc> pairArcs = pairs.Where(e => e.Arc0 != null && e.Arc1 != null)
			.Select(e => new CaliperArc(e.Arc0.CenterX, e.Arc0.CenterY,
				Math.Min(e.Arc0.InnerRadius, e.Arc1.InnerRadius),
				Math.Max(e.Arc0.InnerRadius, e.Arc1.InnerRadius),
				e.Arc0.StartAngleDegrees, e.Arc0.AngleExtentDegrees))
			.ToList();
		PublishOutputValue(pairArc.Children["AnnulusPairLineCenterPoint"].Children["AnnulusPairLineCenterX"],
			pairArcs.Select(a => (object)(float)a.CenterX).ToArray());
		PublishOutputValue(pairArc.Children["AnnulusPairLineCenterPoint"].Children["AnnulusPairLineCenterY"],
			pairArcs.Select(a => (object)(float)a.CenterY).ToArray());
		PublishOutputValue(pairArc.Children["AnnulusPairLineInnerRadius"],
			pairArcs.Select(a => (object)(float)a.InnerRadius).ToArray());
		PublishOutputValue(pairArc.Children["AnnulusPairLineOuterRadius"],
			pairArcs.Select(a => (object)(float)a.OuterRadius).ToArray());
		PublishOutputValue(pairArc.Children["AnnulusPairLineStartAngle"],
			pairArcs.Select(a => (object)(float)a.StartAngleDegrees).ToArray());
		PublishOutputValue(pairArc.Children["AnnulusPairLineAngleExtend"],
			pairArcs.Select(a => (object)(float)a.AngleExtentDegrees).ToArray());

		CaliperBox box = outcome.DetectBox;
		SevIO roiPort = RequireOutput("ROI");
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { (float)box.CenterX });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { (float)box.CenterY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { (float)box.Width });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { (float)box.Height });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { (float)box.AngleDegrees });
	}

	/// <summary>扇环输出（端口 Annulus0/Annulus1 的子端口名分别带 0/1 前缀，见 IMVSCaliperModu.xml:140-167）。</summary>
	private void PublishArc(SevIO port, string prefix, IReadOnlyList<CaliperArc> arcs)
	{
		List<CaliperArc> present = arcs.Where(a => a != null).ToList();
		PublishOutputValue(port.Children[prefix + "CenterPoint"].Children[prefix + "CenterX"],
			present.Select(a => (object)(float)a.CenterX).ToArray());
		PublishOutputValue(port.Children[prefix + "CenterPoint"].Children[prefix + "CenterY"],
			present.Select(a => (object)(float)a.CenterY).ToArray());
		PublishOutputValue(port.Children[prefix + "InnerRadius"],
			present.Select(a => (object)(float)a.InnerRadius).ToArray());
		PublishOutputValue(port.Children[prefix + "OuterRadius"],
			present.Select(a => (object)(float)a.OuterRadius).ToArray());
		PublishOutputValue(port.Children[prefix + "StartAngle"],
			present.Select(a => (object)(float)a.StartAngleDegrees).ToArray());
		PublishOutputValue(port.Children[prefix + "AngleExtend"],
			present.Select(a => (object)(float)a.AngleExtentDegrees).ToArray());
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
			throw new InvalidOperationException("卡尺工具缺少输出端口 Output Position Correction Info（位置修正夹具）");
		}
		string[] sources =
		{
			"FixtureInitPointX", "FixtureInitPointY", "FixtureInitAngle", "FixtureInitScaleX", "FixtureInitScaleY",
			"FixtureRunPointX", "FixtureRunPointY", "FixtureRunAngle", "FixtureRunScaleX", "FixtureRunScaleY"
		};
		// 点坐标两条叶子挂在子组合里（IMVSCaliperModu.xml:181-202），其余六个是端口直挂叶子。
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
			SevIO leaf = targets[i].Parent == null
				? port.Children[targets[i].Leaf]
				: port.Children[targets[i].Parent].Children[targets[i].Leaf];
			PublishOutputValue(leaf, new object[] { (float)values[i] });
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
			$"卡尺工具缺少输出端口 {portName}（检查 IMVSCaliperModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"卡尺工具缺少参数 {key}（检查 IMVSCaliperModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"卡尺工具参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"卡尺工具缺少参数 {key}（检查 IMVSCaliperModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"卡尺工具缺少参数 {key}（检查 IMVSCaliperModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}
}
