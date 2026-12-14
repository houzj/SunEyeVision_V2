using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.EdgeWidthFind;

/// <summary>
/// 间距检测模块（原厂 Measurement/IMVSEdgeWidthFindModu）。
/// 职责：读输入端口 → 卡尺边缘对测量 → 发布输出端口；参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class EdgeWidthFindModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public EdgeWidthFindModule(object param)
		: base(param, "IMVSEdgeWidthFindModu")
	{
	}

	/// <summary>
	/// 创建后钩子：补屏蔽区空头 + 写 RoiType 原厂默认。
	/// 原厂参数页 FullScreenEnable=False（IMVSEdgeWidthFindModuAlgorithmTab.xml:19），ROI 形状只有
	/// Box/SectorRing/Sector（:21），RoiManager.SetDefaultRoi 无全屏可写
	/// （framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/RoiManager.cs:99-113）。
	///
	/// RoiType 取证：本工具原厂 DLL 有自有 ResetDefaultRoi 覆写
	/// （CIMVSEdgeWidthModu::ResetDefaultRoi，IMVSEdgeWidthFindModu.dll 0x1800219e0，REA/Ghidra 反编译），
	/// 与全体模块共用的基类 CVmAlgModuleBase::ResetDefaultRoi 不同：覆写把 iRoiTypeIndex 写为
	/// IMVS_ROI_TYPE_BOX(2)（基类写 IMAGE(1)），并压入一条归一化全屏 Box
	/// {CenterX=0.5, CenterY=0.5, Width=1.0, Height=1.0, Angle=0, Version=0}。
	/// 按原厂 GenerateMultipleROIMsg（VmAlgModuBase.cpp:3118-3131）序列化为：
	/// [2][0] + IMVS_ROI_BOX 5×float（VmAlgModuTypes.h:181-187），共 22 字节。
	/// 反编译原始记录：.tmp/roi-strict/EdgeWidthFind_ResetDefaultRoi.txt。
	/// 仅键不存在时写，重开方案不覆盖用户已保存值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		EdgeWidthFindParam toolParam = new EdgeWidthFindParam(ID);
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
		// 原厂本工具自有 ResetDefaultRoi 的全屏 Box 字节（类型 2，非基类全屏标记 1）。
		SetBinaryParamDefault("RoiType", new byte[]
		{
			0x02, 0x00,
			0x00, 0x00, 0x00, 0x3F,
			0x00, 0x00, 0x00, 0x3F,
			0x00, 0x00, 0x80, 0x3F,
			0x00, 0x00, 0x80, 0x3F,
			0x00, 0x00, 0x00, 0x00
		});
	}

	/// <summary>执行：输入图像 + 检测区域 + 屏蔽区 → 卡尺边缘对 → 发布结果。</summary>
	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		EdgeWidthBox box = ReadRoiBox(image);
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		EdgeWidthOptions options = ReadOptions();

		long started = Stopwatch.GetTimestamp();
		EdgeWidthOutcome outcome = EdgeWidthFindAlgorithm.Run(image, box, blindAreas, options);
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
			"间距检测缺少输入端口 InputImage（检查 IMVSEdgeWidthFindModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"间距检测缺少输入端口 InputImage/InImage（检查 IMVSEdgeWidthFindModu.xml 声明）");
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
					$"间距检测未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"间距检测未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 生效检测区域：继承端口（roicenterx/roiwidth/roiheight）优先，其次参数页 <c>RoiType</c> 绘制值。
	/// 绘制值按归一化坐标存储（RoiBox，framework/.../RoiBox.cs:14-24），按图像宽高还原。
	/// 环形/扇区 ROI 的径向卡尺与 Annulus 结果语义未取证，显式拒绝（不退回矩形也不当全屏）。
	/// </summary>
	private EdgeWidthBox ReadRoiBox(ImageData image)
	{
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			double width = ReadInputDouble("roiwidth");
			double height = ReadInputDouble("roiheight");
			if (!(width > 0) || !(height > 0))
			{
				throw new InvalidOperationException($"间距检测继承的矩形检测区域无效：宽 {width}、高 {height}");
			}
			return new EdgeWidthBox(ReadInputDouble("roicenterx"), ReadInputDouble("roicentery"),
				width, height, ReadInputDouble("roiangle"));
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			throw new InvalidOperationException(
				"间距检测未绘制检测区域：请在参数页「Shape」中绘制矩形检测区域（原厂 New 节点不提供全屏默认，FullScreenEnable=False）");
		}

		foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
		{
			switch (entry[0])
			{
				case (byte)RoiType.ROI_TYPE_IMAGE:
					return FullImageBox(image.Width, image.Height);
				case (byte)RoiType.ROI_TYPE_BOX:
				{
					RoiBox box = SevRoiCodec.ToStructure<RoiBox>(entry);
					return new EdgeWidthBox(box.fCenterX * image.Width, box.fCenterY * image.Height,
						box.fWidth * image.Width, box.fHeight * image.Height, box.fAngle);
				}
				case (byte)RoiType.ROI_TYPE_ANNULUS:
				case (byte)RoiType.ROI_TYPE_SECTORCALIPER:
					throw new NotSupportedException(
						$"间距检测暂不支持环形/扇区检测区域（ROI 类型 {entry[0]}）：径向卡尺与 Annulus0/1/Edge Annular 结果语义未取证，已登记缺口");
				default:
					throw new NotSupportedException(
						$"间距检测不支持 ROI 类型 {entry[0]}：原厂 ROI 形状为 Box/SectorRing/Sector");
			}
		}
		throw new NotSupportedException("间距检测检测区域参数 RoiType 不含任何 ROI 条目");
	}

	/// <summary>全屏检测区域：中心在图心、宽高为整幅图、角度 0。</summary>
	private static EdgeWidthBox FullImageBox(int imageWidth, int imageHeight)
	{
		return new EdgeWidthBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d);
	}

	/// <summary>
	/// 屏蔽区多边形（<c>ExternRoiType</c>）：ROISelecter_Extern 写回归一化坐标，
	/// 未绘制时参数为 2 字节空头 [0][0]，解析结果为零条多边形（不报错）。
	/// </summary>
	private List<(float[] Xs, float[] Ys)> ReadBlindAreas(int width, int height)
	{
		List<(float[] Xs, float[] Ys)> areas = new List<(float[] Xs, float[] Ys)>();
		if (!TryGetBinaryParam("ExternRoiType", out byte[] data) || data == null || data.Length == 0)
		{
			return areas;
		}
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
		return areas;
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
			throw new InvalidOperationException($"间距检测继承端口 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private EdgeWidthOptions ReadOptions()
	{
		return new EdgeWidthOptions
		{
			FindMode = ParseInt("FindMode"),
			FindOrient = ParseInt("FindOrient"),
			MinScore = ParseDouble("MinScore"),
			Maximum = ParseInt("Maximum"),
			EdgeWidthLimitEnable = ParseBool("EdgeWidthLimitEnable"),
			EdgeWidthLimitLow = ParseDouble("EdgeWidthLimitLow"),
			EdgeWidthLimitHigh = ParseDouble("EdgeWidthLimitHigh"),
			Edge0Polarity = ParseInt("Edge0Polarity"),
			Edge1Polarity = ParseInt("Edge1Polarity"),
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
			NumLimitEnable = ParseBool("NumLimitEnable"),
			NumLimitLow = ParseInt("NumLimitLow"),
			NumLimitHigh = ParseInt("NumLimitHigh"),
			ContrastTH = ParseInt("ContrastTH"),
			HalfKernelSize = ParseInt("HalfKernelSize"),
			IdeaWidth = ParseInt("IdeaWidth"),
			SortType = ParseInt("SortType")
		};
	}

	/// <summary>
	/// 回填输出（端口名与顺序照 IMVSEdgeWidthFindModu.xml:76-213 的 Output 分类）。
	/// 环形结果（Annulus0/1、Edge Annular Result）在矩形 ROI 下没有值，发布空数组避免残留上一轮数据。
	/// </summary>
	private void PublishResult(EdgeWidthOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1=通过、0=NG；ModuStatus 端口由引擎按 ReportedResultOk 统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		List<EdgeWidthPair> pairs = outcome.Pairs;
		PublishOutputValue(RequireOutput("EdgeStatus"), ToObjects(pairs, pair => pair.Status));
		PublishOutputValue(RequireOutput("CaliperEdgeNum"), new object[] { pairs.Count });
		PublishOutputValue(RequireOutput("CaliperEdgePairWidth"), ToObjects(pairs, pair => (float)pair.Width));
		PublishOutputValue(RequireOutput("CaliperEdgeScore"), ToObjects(pairs, pair => (float)pair.Score));

		PublishOutputValue(RequireOutput("CaliperEdge0Polarity"), ToObjects(pairs, pair => pair.Polarity0));
		PublishOutputValue(RequireOutput("CaliperEdge0Bias"), ToObjects(pairs, pair => (float)pair.Bias0));
		SevIO edge0 = RequireOutput("EdgePoint0");
		PublishOutputValue(edge0.Children["CaliperEdge0PointX"], ToObjects(pairs, pair => (float)pair.Point0.X));
		PublishOutputValue(edge0.Children["CaliperEdge0PointY"], ToObjects(pairs, pair => (float)pair.Point0.Y));

		PublishOutputValue(RequireOutput("CaliperEdge1Polarity"), ToObjects(pairs, pair => pair.Polarity1));
		PublishOutputValue(RequireOutput("CaliperEdge1Bias"), ToObjects(pairs, pair => (float)pair.Bias1));
		SevIO edge1 = RequireOutput("EdgePoint1");
		PublishOutputValue(edge1.Children["CaliperEdge1PointX"], ToObjects(pairs, pair => (float)pair.Point1.X));
		PublishOutputValue(edge1.Children["CaliperEdge1PointY"], ToObjects(pairs, pair => (float)pair.Point1.Y));

		SevIO line0Start = RequireOutput("Line0StartPoint");
		PublishOutputValue(line0Start.Children["Line0StartPointX"], ToObjects(pairs, pair => (float)pair.Line0.StartX));
		PublishOutputValue(line0Start.Children["Line0StartPointY"], ToObjects(pairs, pair => (float)pair.Line0.StartY));
		SevIO line0End = RequireOutput("Line0EndPoint");
		PublishOutputValue(line0End.Children["Line0EndPointX"], ToObjects(pairs, pair => (float)pair.Line0.EndX));
		PublishOutputValue(line0End.Children["Line0EndPointY"], ToObjects(pairs, pair => (float)pair.Line0.EndY));
		PublishOutputValue(RequireOutput("Line0Angle"), ToObjects(pairs, pair => (float)pair.Line0.AngleDegrees));

		SevIO line1Start = RequireOutput("Line1StartPoint");
		PublishOutputValue(line1Start.Children["Line1StartPointX"], ToObjects(pairs, pair => (float)pair.Line1.StartX));
		PublishOutputValue(line1Start.Children["Line1StartPointY"], ToObjects(pairs, pair => (float)pair.Line1.StartY));
		SevIO line1End = RequireOutput("Line1EndPoint");
		PublishOutputValue(line1End.Children["Line1EndPointX"], ToObjects(pairs, pair => (float)pair.Line1.EndX));
		PublishOutputValue(line1End.Children["Line1EndPointY"], ToObjects(pairs, pair => (float)pair.Line1.EndY));
		PublishOutputValue(RequireOutput("Line1Angle"), ToObjects(pairs, pair => (float)pair.Line1.AngleDegrees));

		// 边缘对连线（Display.xml:97-107 的 Edge Line Result 用 CaliperEdge0/1PointX1/Y1）：
		// 矩形 ROI 下即两条边缘点本身；环形 ROI 的连线语义未取证（该分支已显式拒绝）。
		PublishOutputValue(RequireOutput("CaliperEdge0PointX1"), ToObjects(pairs, pair => (float)pair.Point0.X));
		PublishOutputValue(RequireOutput("CaliperEdge0PointY1"), ToObjects(pairs, pair => (float)pair.Point0.Y));
		PublishOutputValue(RequireOutput("CaliperEdge1PointX1"), ToObjects(pairs, pair => (float)pair.Point1.X));
		PublishOutputValue(RequireOutput("CaliperEdge1PointY1"), ToObjects(pairs, pair => (float)pair.Point1.Y));

		PublishEmptyAnnulus();
		PublishDetectBox(outcome.DetectBox);
	}

	private static object[] ToObjects(List<EdgeWidthPair> pairs, Func<EdgeWidthPair, object> selector)
	{
		object[] values = new object[pairs.Count];
		for (int i = 0; i < pairs.Count; i++)
		{
			values[i] = selector(pairs[i]);
		}
		return values;
	}

	/// <summary>环形结果组（Annulus0 / Annulus1 / Edge Annular Result）在矩形 ROI 下发布空数组。</summary>
	private void PublishEmptyAnnulus()
	{
		SevIO annulus0 = RequireOutput("Annulus0");
		PublishOutputValue(annulus0.Children["Annulus0CenterPoint"].Children["Annulus0CenterX"], Array.Empty<object>());
		PublishOutputValue(annulus0.Children["Annulus0CenterPoint"].Children["Annulus0CenterY"], Array.Empty<object>());
		PublishOutputValue(annulus0.Children["Annulus0InnerRadius"], Array.Empty<object>());
		PublishOutputValue(annulus0.Children["Annulus0OuterRadius"], Array.Empty<object>());
		PublishOutputValue(annulus0.Children["Annulus0StartAngle"], Array.Empty<object>());
		PublishOutputValue(annulus0.Children["Annulus0AngleExtend"], Array.Empty<object>());

		SevIO annulus1 = RequireOutput("Annulus1");
		PublishOutputValue(annulus1.Children["Annulus1CenterPoint"].Children["Annulus1CenterX"], Array.Empty<object>());
		PublishOutputValue(annulus1.Children["Annulus1CenterPoint"].Children["Annulus1CenterY"], Array.Empty<object>());
		PublishOutputValue(annulus1.Children["Annulus1InnerRadius"], Array.Empty<object>());
		PublishOutputValue(annulus1.Children["Annulus1OuterRadius"], Array.Empty<object>());
		PublishOutputValue(annulus1.Children["Annulus1StartAngle"], Array.Empty<object>());
		PublishOutputValue(annulus1.Children["Annulus1AngleExtend"], Array.Empty<object>());

		SevIO pairLine = RequireOutput("Edge Annular Result");
		PublishOutputValue(pairLine.Children["AnnulusPairLineCenterPoint"].Children["AnnulusPairLineCenterX"], Array.Empty<object>());
		PublishOutputValue(pairLine.Children["AnnulusPairLineCenterPoint"].Children["AnnulusPairLineCenterY"], Array.Empty<object>());
		PublishOutputValue(pairLine.Children["AnnulusPairLineInnerRadius"], Array.Empty<object>());
		PublishOutputValue(pairLine.Children["AnnulusPairLineOuterRadius"], Array.Empty<object>());
		PublishOutputValue(pairLine.Children["AnnulusPairLineStartAngle"], Array.Empty<object>());
		PublishOutputValue(pairLine.Children["AnnulusPairLineAngleExtend"], Array.Empty<object>());
	}

	/// <summary>检测区域回写（输出端口 ROI/Detect*，IMVSEdgeWidthFindModu.xml:178-190）。</summary>
	private void PublishDetectBox(EdgeWidthBox box)
	{
		SevIO port = RequireOutput("ROI");
		SevIO center = port.Children["DetectRectCenterPoint"];
		PublishOutputValue(center.Children["DetectCenterX"], new object[] { (float)box.CenterX });
		PublishOutputValue(center.Children["DetectCenterY"], new object[] { (float)box.CenterY });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { (float)box.Width });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { (float)box.Height });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { (float)box.AngleDegrees });
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*，不做坐标换算
	/// （CVmAlgModuleBase::ProcessOutput 仅在状态为 1 时写 10 个 OutputFixture* 叶子，同族工具同口径）。
	/// 逐项取值：任一未连接或无值即不发布；角度归一到 (-180,180]；缩放 0 按 1。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("间距检测缺少输出端口 Output Position Correction Info（位置修正夹具）");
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

	/// <summary>角度归一到 (-180,180]（原厂 IMVSImageFixtureModu 口径，同族工具一致）。</summary>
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
			$"间距检测缺少输出端口 {portName}（检查 IMVSEdgeWidthFindModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"间距检测缺少参数 {key}（检查 IMVSEdgeWidthFindModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"间距检测参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"间距检测缺少参数 {key}（检查 IMVSEdgeWidthFindModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"间距检测缺少参数 {key}（检查 IMVSEdgeWidthFindModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}
}
