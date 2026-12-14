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

namespace SunEyeVision.Tool.PeakFind;

/// <summary>
/// 峰值查找模块（原厂 Location/IMVSPeakFindModu）。
/// 职责：输入图像 + 可选掩膜/检测区 → 亚像素边缘 → 最优点与全部边缘点 → 发布输出端口；
/// 参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class PeakFindModule : SevModule
{
	public PeakFindModule(object param)
		: base(param, "IMVSPeakFindModu")
	{
	}

	/// <summary>
	/// 创建后写默认值：ROI 全屏头与空屏蔽区。
	/// 原厂 <c>PeakFindParam</c> 构造建立 <c>new PeakFindRoiManager(this, "RoiType", "Full Box")</c>
	/// （ToolPackages/Location-PeakFind/IMVSPeakFindModuCs.decompiled.cs:403），
	/// 参数页 FullScreenEnable=True（IMVSPeakFindModuAlgorithmTab.xml:20-28）。
	/// 仅当参数不存在时写，重开方案不覆盖用户设置。
	/// </summary>
	protected override void OnModuleCreated()
	{
		PeakFindParam toolParam = new PeakFindParam(ID);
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
		ImageData mask = ReadInputMask();
		PeakFindBox box = ReadRoiBox(image.Width, image.Height);
		PeakFindOptions options = ReadOptions();
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);

		long started = Stopwatch.GetTimestamp();
		PeakFindOutcome outcome = PeakFindAlgorithm.Run(image, mask, box, options, blindAreas);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, box, runTime);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"峰值查找缺少输入端口 InputImage（检查 IMVSPeakFindModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"峰值查找缺少输入端口 InputImage/InImage（检查 IMVSPeakFindModu.xml 声明）");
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
					$"峰值查找未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"峰值查找未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	/// <summary>读可选掩膜（端口组合 InputMask，叶子 InMask/InMaskWidth/InMaskHeight/InMaskPixelFormat）。</summary>
	private ImageData ReadInputMask()
	{
		SevIO leaf = Inputs["InputMask"]?.Children["InMask"];
		if (leaf == null || leaf.RelateIO == null)
		{
			return null;
		}
		object raw = leaf.GetValue(ExecuteCount, 0);
		if (raw is ImageData direct && direct.ImageBuffer != null)
		{
			return direct;
		}
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			byte[] buffer = chunk.GetData();
			int width = ReadLeafInt("InputMask", "InMaskWidth");
			int height = ReadLeafInt("InputMask", "InMaskHeight");
			int pixelFormat = ReadLeafInt("InputMask", "InMaskPixelFormat");
			if (buffer == null || buffer.Length == 0 || width <= 0 || height <= 0)
			{
				throw new InvalidOperationException(
					$"峰值查找掩膜输入（InputMask.InMask）已连接但数据不全：缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
					$"尺寸={width}x{height}");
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
			$"峰值查找掩膜输入（InputMask.InMask）已连接但本次执行无图像：值={(raw == null ? "null" : raw.GetType().Name)}");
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
	/// 继承端口 roicenterx/roicentery/roiwidth/roiheight 为像素值。
	/// </summary>
	private PeakFindBox ReadRoiBox(int imageWidth, int imageHeight)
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
				return new PeakFindBox(centerX, centerY, width, height, angle);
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
				$"峰值查找不支持 ROI 类型 {data[0]}：原厂 MVD 仅支持矩形 ROI（MVDPeakFindCpp.dll \"Only rectangle ROI supported\"），" +
				"roiType 为 \"Full Box\"（整幅图或矩形）");
		}
		PlatformRoiBox box = SevRoiCodec.ToStructure<PlatformRoiBox>(data);
		return new PeakFindBox(
			box.fCenterX * imageWidth,
			box.fCenterY * imageHeight,
			box.fWidth * imageWidth,
			box.fHeight * imageHeight,
			box.fAngle);
	}

	private static PeakFindBox FullImageBox(int imageWidth, int imageHeight)
	{
		return new PeakFindBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d);
	}

	private PeakFindOptions ReadOptions()
	{
		return new PeakFindOptions
		{
			HalfKernelSize = ParseInt("HalfKernelSize"),
			ContrastTH = ParseInt("ContrastTH"),
			EdgePolarity = ParseInt("EdgePolarity"),
			ScanWidth = ParseInt("ScanWidth"),
			NumLimitEnable = ParseBool("NumLimitEnable"),
			NumLimitLow = ParseInt("NumLimitLow"),
			NumLimitHigh = ParseInt("NumLimitHigh"),
			EdgePointXLimitEnable = ParseBool("EdgePointXLimitEnable"),
			EdgePointXLimitLow = ParseDouble("EdgePointXLimitLow"),
			EdgePointXLimitHigh = ParseDouble("EdgePointXLimitHigh"),
			EdgePointYLimitEnable = ParseBool("EdgePointYLimitEnable"),
			EdgePointYLimitLow = ParseDouble("EdgePointYLimitLow"),
			EdgePointYLimitHigh = ParseDouble("EdgePointYLimitHigh")
		};
	}

	/// <summary>回填输出（端口名照 IMVSPeakFindModu.xml Output 分类逐字对应）。</summary>
	private void PublishResult(PeakFindOutcome outcome, PeakFindBox box, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		ReportedResultOk = outcome.Status == 1;

		PeakFindEdge peak = outcome.PeakIndex >= 0 && outcome.PeakIndex < outcome.Edges.Count
			? outcome.Edges[outcome.PeakIndex]
			: null;
		PublishOutputValue(RequireOutput("PeakScore"), new object[] { (float)(peak?.Score ?? 0d) });
		PublishOutputValue(RequireOutput("PeakPolarity"), new object[] { peak?.Polarity ?? 0 });
		PublishOutputValue(RequireOutput("PeakBias"), new object[] { (float)(peak?.Bias ?? 0d) });
		SevIO top = RequireOutput("TopPoint");
		PublishOutputValue(top.Children["PeakPointX"], new object[] { (float)(peak?.X ?? 0d) });
		PublishOutputValue(top.Children["PeakPointY"], new object[] { (float)(peak?.Y ?? 0d) });

		PublishOutputValue(RequireOutput("EdgeStatus"), outcome.Edges.Select(edge => (object)edge.Status).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdgeNum"), new object[] { outcome.Edges.Count });
		PublishOutputValue(RequireOutput("CaliperEdgeScore"), outcome.Edges.Select(edge => (object)(float)edge.Score).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdgePolarity"), outcome.Edges.Select(edge => (object)edge.Polarity).ToArray());
		PublishOutputValue(RequireOutput("CaliperEdgeBias"), outcome.Edges.Select(edge => (object)(float)edge.Bias).ToArray());
		SevIO edgePoint = RequireOutput("EdgePoint");
		PublishOutputValue(edgePoint.Children["CaliperEdgePointX"], outcome.Edges.Select(edge => (object)(float)edge.X).ToArray());
		PublishOutputValue(edgePoint.Children["CaliperEdgePointY"], outcome.Edges.Select(edge => (object)(float)edge.Y).ToArray());

		PublishOutputValue(RequireOutput("ROI").Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { (float)box.CenterX });
		PublishOutputValue(RequireOutput("ROI").Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { (float)box.CenterY });
		PublishOutputValue(RequireOutput("ROI").Children["DetectWidth"], new object[] { (float)box.Width });
		PublishOutputValue(RequireOutput("ROI").Children["DetectHeight"], new object[] { (float)box.Height });
		PublishOutputValue(RequireOutput("ROI").Children["DetectAngle"], new object[] { (float)box.AngleDegrees });

		PublishOutputMask(outcome.OutputMask);
	}

	private void PublishOutputMask(ImageData mask)
	{
		if (mask == null)
		{
			return;
		}
		SevIO port = RequireOutput("OutputMask");
		PublishOutputValue(port.Children["OutMask"], new object[] { mask });
		PublishOutputValue(port.Children["OutMaskWidth"], new object[] { mask.Width });
		PublishOutputValue(port.Children["OutMaskHeight"], new object[] { mask.Height });
		PublishOutputValue(port.Children["OutMaskPixelFormat"], new object[] { (int)PeakFindAlgorithm.Mono8DetailedPixelFormat });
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
			throw new InvalidOperationException("峰值查找缺少输出端口 Output Position Correction Info（位置修正夹具）");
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
			$"峰值查找缺少输出端口 {portName}（检查 IMVSPeakFindModu.xml 声明）");
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"峰值查找缺少参数 {key}（检查 IMVSPeakFindModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"峰值查找参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"峰值查找缺少参数 {key}（检查 IMVSPeakFindModuAlgorithm.xml 声明）");
		}
		return double.Parse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"峰值查找缺少参数 {key}（检查 IMVSPeakFindModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text.Trim());
	}
}
