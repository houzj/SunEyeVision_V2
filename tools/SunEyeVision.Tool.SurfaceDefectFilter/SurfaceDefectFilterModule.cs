using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Media;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.SurfaceDefectFilter;

/// <summary>
/// 表面缺陷滤波模块（原厂 DefectDetection/IMVSSurfaceDefectFilterModu）。
///
/// 端口与参数声明沿用原厂包（IMVSSurfaceDefectFilterModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：灰度图 → 按核数量生成 0~180° 方向核 → 各方向滤波 → 按模式/权重融合 → 滤波响应图 + 检测区域。
/// 参数键与原生模块一致：FilterMode / kerWidth / kerHeight / kerNum / sigma / offset / Weight0..Weight5。
/// 参数页屏蔽区（ExternRoiType）按「检测区域 − 屏蔽区」把滤波响应清零，并发布 BlindPolygon* 结果端口。
/// 未迁移输入（输入掩膜、屏蔽区继承字符串、位置修正）连接即报错，不静默忽略。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class SurfaceDefectFilterModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public SurfaceDefectFilterModule(object param)
		: base(param, "IMVSSurfaceDefectFilterModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c>、屏蔽区读 <c>ExternRoiType</c> 的二进制，
	/// 参数不存在时 ROISelecter 读失败并置 GetParamErro，界面上就是黄框
	/// （ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True（IMVSSurfaceDefectFilterModuAlgorithmTab.xml），默认写全屏头 [1][0]，
	/// 与已验证工具（CircleFind/ImageBinarization/PixelCountVA/ContourMatch）同口径。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI 与屏蔽区。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full Box Polygon");
		if (roi.TryReadRoiBinary() == null)
		{
			roi.SetDefaultRoi();
		}
		RoiManager blind = new RoiManager(param, "ExternRoiType", "Polygon");
		if (blind.TryReadRoiBinary() == null)
		{
			// [0][0]：ROIType.Avoid + 条目数 0，表示「未绘制屏蔽区」。
			WriteBinaryParam(param, "ExternRoiType", new byte[2]);
		}
	}

	/// <summary>经 SDK seam 写二进制参数（双进程下转发服务端引擎参数表），写入失败直接抛，不静默吞掉。</summary>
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

	public override void ExecuteModule()
	{
		EnsureUnsupportedInputsAbsent();

		ImageData image = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("表面缺陷滤波未取到输入图像（InputImage.InImage）");
		}
		if (image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"表面缺陷滤波只支持灰度图（输入像素格式 {image.DetailedPixelFormat}）");
		}

		SurfaceDefectOptions options = new SurfaceDefectOptions
		{
			FilterMode = ReadInt("FilterMode"),
			KernelWidth = ReadInt("kerWidth"),
			KernelHeight = ReadInt("kerHeight"),
			KernelNumber = ReadInt("kerNum"),
			Sigma = ReadInt("sigma"),
			Offset = ReadInt("offset"),
			DirectionWeights = new[]
			{
				ReadDouble("Weight0"),
				ReadDouble("Weight1"),
				ReadDouble("Weight2"),
				ReadDouble("Weight3"),
				ReadDouble("Weight4"),
				ReadDouble("Weight5")
			}
		};

		byte[] output = SurfaceDefectFilterAlgorithm.Run(image.ImageBuffer, image.Width, image.Height, options, out _);
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		// 屏蔽区“不进行检测”：滤波响应在屏蔽多边形内清零，下游 Blob 分析不会在其中检出缺陷。
		SurfaceDefectFilterAlgorithm.ZeroBlindAreas(output, image.Width, image.Height, blindAreas);

		SevIO port = Outputs["OutputImage"];
		if (port == null)
		{
			throw new InvalidOperationException("表面缺陷滤波缺少输出端口 OutputImage");
		}
		ImageData outputImage = new ImageData
		{
			Width = image.Width,
			Height = image.Height,
			ImageBuffer = output,
			Size = output.Length,
			PixelFormat = PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
		PublishOutputValue(port.Children["OutImage"], new object[] { outputImage });
		PublishOutputValue(port.Children["OutImageWidth"], new object[] { image.Width });
		PublishOutputValue(port.Children["OutImageHeight"], new object[] { image.Height });
		PublishOutputValue(port.Children["OutImagePixelFormat"], new object[] { Mono8PixelFormat });
		PublishDetectRoi(image.Width, image.Height);
		PublishBlindAreas(blindAreas);
	}

	private void EnsureUnsupportedInputsAbsent()
	{
		if (IsConnected("InMask"))
		{
			throw new NotSupportedException("表面缺陷滤波输入掩膜（InputMask）尚未迁移");
		}
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("表面缺陷滤波位置修正（夹具）尚未迁移（Fixture* 输入）");
		}
	}

	private void PublishDetectRoi(int width, int height)
	{
		double centerX = width / 2.0;
		double centerY = height / 2.0;
		double roiWidth = width;
		double roiHeight = height;
		double angle = 0;
		if (IsConnected("roiwidth"))
		{
			centerX = ReadInputDouble("roicenterx");
			centerY = ReadInputDouble("roicentery");
			roiWidth = ReadInputDouble("roiwidth");
			roiHeight = ReadInputDouble("roiheight");
			if (Inputs["roiangle"]?.GetValue(ExecuteCount, 0) != null)
			{
				angle = ReadInputDouble("roiangle");
			}
		}

		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("表面缺陷滤波缺少输出端口 ROI");
		}
		PublishOutputValue(port.Children["DetectCenterX"], new object[] { (float)centerX });
		PublishOutputValue(port.Children["DetectCenterY"], new object[] { (float)centerY });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { (float)roiWidth });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { (float)roiHeight });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { (float)angle });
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

	/// <summary>发布屏蔽区结果端口（多边形点数 / 顶点 X-Y / 字符串）。</summary>
	private void PublishBlindAreas(List<(float[] Xs, float[] Ys)> areas)
	{
		SevIO polygonPort = Outputs["BlindPolygon"];
		SevIO stringPort = Outputs["BlindPolygonString"];
		if (polygonPort == null || stringPort == null)
		{
			throw new InvalidOperationException("表面缺陷滤波缺少屏蔽区输出端口（BlindPolygon / BlindPolygonString）");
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
		PublishOutputValue(polygonPort.Children["BlindPolygonPointsX"], xsByPolygon);
		PublishOutputValue(polygonPort.Children["BlindPolygonPointsY"], ysByPolygon);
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

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	private double ReadInputDouble(string portName)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"表面缺陷滤波 ROI 输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"表面缺陷滤波缺少参数 {key}（检查 IMVSSurfaceDefectFilterModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}
