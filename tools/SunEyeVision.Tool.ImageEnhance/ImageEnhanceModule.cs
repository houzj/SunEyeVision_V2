using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageEnhance;

/// <summary>
/// 图像增强模块（原厂 ImageProcessing/IMVSImageEnhanceModu）。
///
/// 端口与参数声明沿用原厂包（IMVSImageEnhanceModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入图像 → 锐化/对比度/Gamma/亮度校正 → 输出图像 + 输出掩膜 + 检测区域。
/// 参数键与原生 dll 字符串一致：EnhanceType / SharpenStrength / SharpenKernelSize /
/// ContrastFactor / GammaVal / BrightGain / BrightOffset。
/// 屏蔽区（ExternRoiType）按「检测区域 − 屏蔽区」进输出掩膜，并发布 BlindPolygon* 结果端口。
/// 未迁移输入（输入掩膜、扇环 ROI、位置修正）连接即报错，不静默忽略。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class ImageEnhanceModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ImageEnhanceModule(object param)
		: base(param, "IMVSImageEnhanceModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c>、屏蔽区读 <c>ExternRoiType</c> 的二进制，
	/// 参数不存在时 ROISelecter 读失败并置 GetParamErro，界面上就是黄框
	/// （ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True（IMVSImageEnhanceModuAlgorithmTab.xml），默认写全屏头 [1][0]，
	/// 与已验证工具（CircleFind/ImageBinarization/PixelCountVA/ContourMatch）同口径。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI 与屏蔽区。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full Box SectorRing Polygon");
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
			throw new InvalidOperationException("图像增强未取到输入图像（InputImage.InImage）");
		}

		EnhanceOptions options = new EnhanceOptions
		{
			EnhanceType = ReadInt("EnhanceType"),
			SharpenStrength = ReadInt("SharpenStrength"),
			SharpenKernelSize = ReadInt("SharpenKernelSize"),
			ContrastFactor = ReadInt("ContrastFactor"),
			Gamma = ReadDouble("GammaVal"),
			BrightGain = ReadInt("BrightGain"),
			BrightOffset = ReadInt("BrightOffset")
		};
		RoiRect roi = ReadRoi(image);
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);

		ImageData output = ImageEnhanceAlgorithm.Run(image, options);
		ImageData mask = BuildMask(image.Width, image.Height, roi, blindAreas);

		PublishImage("OutputImage", "OutImage", output);
		PublishImage("OutputMask", "OutMask", mask);
		PublishDetectRoi(roi);
		PublishBlindAreas(blindAreas);
		PublishFixture();
	}

	private void EnsureUnsupportedInputsAbsent()
	{
		if (IsConnected("InMask"))
		{
			throw new NotSupportedException("图像增强输入掩膜（InputMask）尚未迁移");
		}
	}

	private RoiRect ReadRoi(ImageData image)
	{
		// 扇环优先：本模块声明 InputROIAnnulus（ROIANNULUS），字段口径同原厂 IMVSBinaryModu.dll
		// FUN_18001bed0 @0x18001bed0 —— 圆心 X/Y 与外半径必填，内半径缺省 0、
		// 起始角缺省 0（归一到 (-180,180]）、张角缺省 360。
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			RoiRect annulus = RoiRect.CreateAnnulus(
				ReadInputDouble("roiAnnulusCenterX", 0),
				ReadInputDouble("roiAnnulusCenterY", 0),
				ReadInputDouble("roiAnnulusInnerRadius", 0),
				ReadInputDouble("roiAnnulusOuterRadius", 0),
				NormalizeAngle(ReadInputDouble("roiAnnulusStartAngle", 0)),
				ReadInputDouble("roiAnnulusAngleExtend", 360));
			if (!(annulus.OuterRadius > 0) || annulus.OuterRadius <= annulus.InnerRadius)
			{
				throw new InvalidOperationException(
					$"图像增强扇环 ROI 无效：内半径 {annulus.InnerRadius}、外半径 {annulus.OuterRadius}（roiAnnulus* 输入）");
			}
			return annulus;
		}

		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			return new RoiRect(
				ReadInputDouble("roicenterx"),
				ReadInputDouble("roicentery"),
				ReadInputDouble("roiwidth"),
				ReadInputDouble("roiheight"),
				ReadInputDouble("roiangle"));
		}
		if (TryGetBinaryParam("RoiType", out byte[] data) && data != null && data.Length > 0)
		{
			// 参数页写回的是 ROI 条目流（可含多条）：逐条按类型取，不能只解码首条（切换形状后首条可能不是矩形）。
			bool sawUnsupported = false;
			foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
			{
				if (entry[0] == (byte)RoiType.ROI_TYPE_IMAGE)
				{
					return new RoiRect(image.Width / 2.0, image.Height / 2.0, image.Width, image.Height, 0);
				}
				if (entry[0] != (byte)RoiType.ROI_TYPE_BOX)
				{
					sawUnsupported = true;
					continue;
				}
				RoiBox raw = SevRoiCodec.ToStructure<RoiBox>(entry);
				if (raw.fWidth > 0 && raw.fHeight > 0)
				{
					return new RoiRect(
						raw.fCenterX * image.Width,
						raw.fCenterY * image.Height,
						raw.fWidth * image.Width,
						raw.fHeight * image.Height,
						raw.fAngle);
				}
			}
			if (sawUnsupported)
			{
				throw new NotSupportedException("图像增强 ROI 类型不受执行侧支持（仅矩形或全屏）");
			}
		}
		return new RoiRect(image.Width / 2.0, image.Height / 2.0, image.Width, image.Height, 0);
	}

	/// <summary>
	/// 输出掩膜：检测区域内 255、区域外 0，并扣除屏蔽区多边形。
	/// 原厂帮助（图像增强·模块结果）：“输出掩膜图像 … 代表根据检测区域和屏蔽区域计算出的掩膜图像”；
	/// 屏蔽区定义：“代表图像中需屏蔽的 ROI 区域（不进行检测）”。
	/// </summary>
	private static ImageData BuildMask(int width, int height, RoiRect roi, List<(float[] Xs, float[] Ys)> blindAreas)
	{
		byte[] buffer = new byte[width * height];
		double radians = roi.AngleDeg * Math.PI / 180.0;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);
		double halfW = roi.Width / 2.0;
		double halfH = roi.Height / 2.0;
		for (int y = 0; y < height; y++)
		{
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				double px = x + 0.5;
				double py = y + 0.5;
				bool inside;
				if (roi.IsAnnulus)
				{
					inside = IsInAnnulus(px, py, roi);
				}
				else
				{
					double dx = px - roi.CenterX;
					double dy = py - roi.CenterY;
					double u = cos * dx + sin * dy;
					double v = -sin * dx + cos * dy;
					inside = Math.Abs(u) <= halfW && Math.Abs(v) <= halfH;
				}
				if (inside && !IsInAnyPolygon(px, py, blindAreas))
				{
					buffer[row + x] = 255;
				}
			}
		}
		return new ImageData
		{
			Width = width,
			Height = height,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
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
			throw new InvalidOperationException("图像增强缺少屏蔽区输出端口（BlindPolygon / BlindPolygonString）");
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

	private void PublishImage(string portName, string childName, ImageData image)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"图像增强缺少输出端口 {portName}");
		}
		PublishOutputValue(port.Children[childName], new object[] { image });
		PublishOutputValue(port.Children[childName + "Width"], new object[] { image.Width });
		PublishOutputValue(port.Children[childName + "Height"], new object[] { image.Height });
		PublishOutputValue(port.Children[childName + "PixelFormat"], new object[] { Mono8PixelFormat });
	}

	private void PublishDetectRoi(RoiRect roi)
	{
		if (roi.IsAnnulus)
		{
			SevIO annulus = Outputs["ROIAnnulus"];
			if (annulus == null)
			{
				throw new InvalidOperationException("图像增强缺少输出端口 ROIAnnulus");
			}
			PublishOutputValue(annulus.Children["DetectAnnulusCenterX"], new object[] { (float)roi.CenterX });
			PublishOutputValue(annulus.Children["DetectAnnulusCenterY"], new object[] { (float)roi.CenterY });
			PublishOutputValue(annulus.Children["DetectAnnulusInnerRadius"], new object[] { (float)roi.InnerRadius });
			PublishOutputValue(annulus.Children["DetectAnnulusOuterRadius"], new object[] { (float)roi.OuterRadius });
			PublishOutputValue(annulus.Children["DetectAnnulusStartAngle"], new object[] { (float)roi.StartAngleDeg });
			PublishOutputValue(annulus.Children["DetectAnnulusAngleExtend"], new object[] { (float)roi.AngleExtentDeg });
			return;
		}

		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("图像增强缺少输出端口 ROI");
		}
		PublishOutputValue(port.Children["DetectCenterX"], new object[] { (float)roi.CenterX });
		PublishOutputValue(port.Children["DetectCenterY"], new object[] { (float)roi.CenterY });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { (float)roi.Width });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { (float)roi.Height });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { (float)roi.AngleDeg });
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
	/// 扇环像素判定（像素中心）：内半径 ≤ 距离 ≤ 外半径，且落在「起始角 + 张角」范围内。
	/// 角度口径同原厂：单位度、起始角归一到 (-180,180]、张角 |值| ≥ 360 视为整环、
	/// 负张角表示从起始角反向张开（与 HALCON gen_circle_sector 的角度方向一致）。
	/// </summary>
	private static bool IsInAnnulus(double x, double y, RoiRect roi)
	{
		double dx = x - roi.CenterX;
		double dy = y - roi.CenterY;
		double radius = Math.Sqrt(dx * dx + dy * dy);
		if (radius > roi.OuterRadius || radius < roi.InnerRadius)
		{
			return false;
		}
		double extent = roi.AngleExtentDeg;
		if (extent >= 360.0 || extent <= -360.0)
		{
			return true;
		}
		double delta = NormalizeAngle(Math.Atan2(dy, dx) * 180.0 / Math.PI - roi.StartAngleDeg);
		return extent >= 0 ? delta >= 0 && delta <= extent : delta <= 0 && delta >= extent;
	}

	/// <summary>角度归一到 (-180,180]（原厂 IMVSBinaryModu.dll FUN_18001bed0 口径）。</summary>
	private static double NormalizeAngle(double angle)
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

	private double ReadInputDouble(string portName, double missing)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return missing;
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private double ReadInputDouble(string portName)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"图像增强 ROI 输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private static T ToStructure<T>(byte[] data) where T : struct
	{
		GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			return Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
		}
		finally
		{
			handle.Free();
		}
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"图像增强缺少参数 {key}（检查 IMVSImageEnhanceModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}
