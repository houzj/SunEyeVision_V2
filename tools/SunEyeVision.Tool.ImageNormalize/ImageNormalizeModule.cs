using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Media;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageNormalize;

/// <summary>
/// 图像归一化模块（原厂 ImageProcessing/IMVSImageNormlizeModu）。
///
/// 端口与参数声明沿用原厂包（IMVSImageNormlizeModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入图像 → 直方图均衡化 / 直方图归一化 / 均值标准差归一化 → 输出图像 + 输出掩膜 + 检测区域。
/// 参数键与原生模块一致：NormlizeType / MeanVal / StdVal / LeftClipPercent / RightClipPercent /
/// DstLeftPos / DstRightPos（IMVSImageNormlizeModuAlgorithm.xml）。
/// 屏蔽区（ExternRoiType）按「检测区域 − 屏蔽区」从输出掩膜扣除，并发布 BlindPolygon* 结果端口。
/// 未迁移输入（输入掩膜、位置修正）连接即报错，不静默忽略。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class ImageNormalizeModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	private const byte RoiTypeFull = 1;

	private const byte RoiTypeBox = 2;

	private const byte RoiTypeAnnulus = 3;

	private const byte RoiTypePolygon = 4;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ImageNormalizeModule(object param)
		: base(param, "IMVSImageNormlizeModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c>、屏蔽区读 <c>ExternRoiType</c> 的二进制，
	/// 参数不存在时 ROISelecter 读失败并置 GetParamErro，界面上就是黄框
	/// （ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True（IMVSImageNormlizeModuAlgorithmTab.xml），默认写全屏头 [1][0]，
	/// 与已验证工具（CircleFind/ImageBinarization/PixelCountVA/ContourMatch）同口径。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI 与屏蔽区。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full Box SectorRing Polygon Sector");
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
			throw new InvalidOperationException("图像归一化未取到输入图像（InputImage.InImage）");
		}

		NormalizeOptions options = new NormalizeOptions
		{
			NormlizeType = ReadInt("NormlizeType"),
			MeanVal = ReadDouble("MeanVal"),
			StdVal = ReadDouble("StdVal"),
			LeftClipPercent = ReadDouble("LeftClipPercent"),
			RightClipPercent = ReadDouble("RightClipPercent"),
			DstLeftPos = ReadDouble("DstLeftPos"),
			DstRightPos = ReadDouble("DstRightPos")
		};

		RoiInfo roi = ReadRoi(image);
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);

		ImageData output = ImageNormalizeAlgorithm.Run(image, options);
		ImageData mask = RoiMask.Build(image.Width, image.Height, roi);
		ExcludeBlindAreas(mask, blindAreas);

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
			throw new NotSupportedException("图像归一化输入掩膜（InputMask）尚未迁移");
		}
	}

	private RoiInfo ReadRoi(ImageData image)
	{
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			return RoiInfo.FromBox(new RoiBox
			{
				bRoiType = RoiTypeBox,
				fCenterX = (float)(ReadInputDouble("roicenterx") / image.Width),
				fCenterY = (float)(ReadInputDouble("roicentery") / image.Height),
				fWidth = (float)(ReadInputDouble("roiwidth") / image.Width),
				fHeight = (float)(ReadInputDouble("roiheight") / image.Height),
				fAngle = (float)ReadInputDouble("roiangle")
			});
		}
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			return RoiInfo.FromAnnulusPort(
				ReadInputDouble("roiAnnulusCenterX"),
				ReadInputDouble("roiAnnulusCenterY"),
				ReadInputDouble("roiAnnulusInnerRadius"),
				ReadInputDouble("roiAnnulusOuterRadius"),
				ReadInputDouble("roiAnnulusStartAngle"),
				ReadInputDouble("roiAnnulusAngleExtend"),
				image.Width,
				image.Height);
		}
		if (TryGetBinaryParam("RoiType", out byte[] data) && data != null && data.Length > 0)
		{
			// 参数页写回的是 ROI 条目流（可含多条）：逐条按类型取，不能只解码首条。
			bool sawUnsupported = false;
			foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
			{
				if (entry[0] == RoiTypeFull)
				{
					return RoiInfo.FullFrame();
				}
				if (entry[0] == RoiTypeBox)
				{
					return RoiInfo.FromBox(SevRoiCodec.ToStructure<RoiBox>(entry));
				}
				if (entry[0] == RoiTypeAnnulus)
				{
					return RoiInfo.FromAnnulus(SevRoiCodec.ToStructure<RoiAnnulus>(entry));
				}
				if (entry[0] == RoiTypePolygon)
				{
					return RoiInfo.FromPolygon(entry);
				}
				sawUnsupported = true;
			}
			if (sawUnsupported)
			{
				throw new NotSupportedException("图像归一化 ROI 类型不受执行侧支持（全图/矩形/扇环/多边形）");
			}
		}
		return RoiInfo.FullFrame();
	}

	private void PublishImage(string portName, string childName, ImageData image)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"图像归一化缺少输出端口 {portName}");
		}
		PublishOutputValue(port.Children[childName], new object[] { image });
		PublishOutputValue(port.Children[childName + "Width"], new object[] { image.Width });
		PublishOutputValue(port.Children[childName + "Height"], new object[] { image.Height });
		PublishOutputValue(port.Children[childName + "PixelFormat"], new object[] { Mono8PixelFormat });
	}

	private void PublishDetectRoi(RoiInfo roi)
	{
		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("图像归一化缺少输出端口 ROI");
		}
		PublishOutputValue(port.Children["DetectCenterX"], new object[] { (float)roi.BoxCenterX });
		PublishOutputValue(port.Children["DetectCenterY"], new object[] { (float)roi.BoxCenterY });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { (float)roi.BoxWidth });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { (float)roi.BoxHeight });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { (float)roi.BoxAngle });

		SevIO annulus = Outputs["ROIAnnulus"];
		if (annulus == null || !roi.HasAnnulus)
		{
			return;
		}
		PublishOutputValue(annulus.Children["DetectAnnulusCenterX"], new object[] { (float)roi.AnnulusCenterX });
		PublishOutputValue(annulus.Children["DetectAnnulusCenterY"], new object[] { (float)roi.AnnulusCenterY });
		PublishOutputValue(annulus.Children["DetectAnnulusInnerRadius"], new object[] { (float)roi.AnnulusInnerRadius });
		PublishOutputValue(annulus.Children["DetectAnnulusOuterRadius"], new object[] { (float)roi.AnnulusOuterRadius });
		PublishOutputValue(annulus.Children["DetectAnnulusStartAngle"], new object[] { (float)roi.AnnulusStartAngle });
		PublishOutputValue(annulus.Children["DetectAnnulusAngleExtend"], new object[] { (float)roi.AnnulusAngleExtend });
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

	/// <summary>
	/// 输出掩膜扣除屏蔽区：原厂帮助（图像归一化·模块结果）说明输出掩膜“根据检测区域和屏蔽区域计算”，
	/// 屏蔽区为“需屏蔽的 ROI 区域（不进行检测）”。
	/// </summary>
	private static void ExcludeBlindAreas(ImageData mask, List<(float[] Xs, float[] Ys)> areas)
	{
		if (areas.Count == 0)
		{
			return;
		}
		byte[] buffer = mask.ImageBuffer;
		for (int y = 0; y < mask.Height; y++)
		{
			int row = y * mask.Width;
			for (int x = 0; x < mask.Width; x++)
			{
				if (buffer[row + x] != 0 && IsInAnyPolygon(x + 0.5, y + 0.5, areas))
				{
					buffer[row + x] = 0;
				}
			}
		}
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
			throw new InvalidOperationException("图像归一化缺少屏蔽区输出端口（BlindPolygon / BlindPolygonString）");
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

	private double ReadInputDouble(string portName)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"图像归一化 ROI 输入 {portName} 已连接但本次执行无值");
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
			throw new InvalidOperationException($"图像归一化缺少参数 {key}（检查 IMVSImageNormlizeModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}

/// <summary>
/// 归一化 ROI 快照（归一化坐标为原厂二进制口径：中心按图宽/高、半径按图宽）。
/// 检测区域端口按像素口径输出：矩形取 ROI 外接矩形，扇环另发 DetectAnnulus。
/// </summary>
internal sealed class RoiInfo
{
	public byte Type;

	public double CenterXNorm;

	public double CenterYNorm;

	public double WidthNorm;

	public double HeightNorm;

	public double AngleDeg;

	public double InnerRadiusNorm;

	public double OuterRadiusNorm;

	public double StartAngleDeg;

	public double AngleExtendDeg;

	public double[] PolygonXNorm;

	public double[] PolygonYNorm;

	// 像素口径顶点（Resolve 填充，归一化数据保持不变，避免重复换算）。
	public double[] PolygonX;

	public double[] PolygonY;

	public bool HasAnnulus => Type == 3;

	// 由像素尺寸在发布阶段填充。
	public double BoxCenterX;

	public double BoxCenterY;

	public double BoxWidth;

	public double BoxHeight;

	public double BoxAngle;

	public double AnnulusCenterX;

	public double AnnulusCenterY;

	public double AnnulusInnerRadius;

	public double AnnulusOuterRadius;

	public double AnnulusStartAngle;

	public double AnnulusAngleExtend;

	public static RoiInfo FullFrame()
	{
		return new RoiInfo
		{
			Type = 1,
			CenterXNorm = 0.5,
			CenterYNorm = 0.5,
			WidthNorm = 1,
			HeightNorm = 1
		};
	}

	public static RoiInfo FromBox(RoiBox box)
	{
		return new RoiInfo
		{
			Type = 2,
			CenterXNorm = box.fCenterX,
			CenterYNorm = box.fCenterY,
			WidthNorm = box.fWidth,
			HeightNorm = box.fHeight,
			AngleDeg = box.fAngle
		};
	}

	public static RoiInfo FromAnnulus(RoiAnnulus annulus)
	{
		// 原厂扇环两种版本（ROISectorRing.GetIROI）：bVersion==1 为 OverSector，fEndAngle 存“角度范围”；
		// 其余为 SectorRing，fEndAngle 存终点角度。起点与终点相等时表示整圆（GetIROI 的 StartAngle == EndAngle 分支）。
		double start = annulus.fStartAngle;
		double extend = annulus.bVersion == 1
			? Math.Abs(annulus.fEndAngle)
			: annulus.fEndAngle - annulus.fStartAngle;
		if (Math.Abs(extend) < 1e-4)
		{
			extend = 360.0;
		}
		return new RoiInfo
		{
			Type = 3,
			CenterXNorm = annulus.stCenterPoint.fX,
			CenterYNorm = annulus.stCenterPoint.fY,
			InnerRadiusNorm = annulus.fInnerRadius,
			OuterRadiusNorm = annulus.fOuterRadius,
			StartAngleDeg = start,
			AngleExtendDeg = extend
		};
	}

	/// <summary>扇环 ROI 由端口连接输入时（端口直接给起点角度与角度范围，给的是像素半径）。</summary>
	public static RoiInfo FromAnnulusPort(double centerX, double centerY, double innerRadius, double outerRadius, double startAngle, double angleExtend, int imageWidth, int imageHeight)
	{
		return new RoiInfo
		{
			Type = 3,
			CenterXNorm = centerX / imageWidth,
			CenterYNorm = centerY / imageHeight,
			InnerRadiusNorm = innerRadius / imageWidth,
			OuterRadiusNorm = outerRadius / imageWidth,
			StartAngleDeg = startAngle,
			AngleExtendDeg = angleExtend
		};
	}

	/// <summary>RoiPolygon 二进制：bRoiType / bVersion / uint nVertexNum / n × (float x, float y)。</summary>
	public static RoiInfo FromPolygon(byte[] data)
	{
		if (data.Length < 6)
		{
			throw new InvalidOperationException($"图像归一化多边形 ROI 数据长度 {data.Length} 不足以容纳顶点数");
		}
		uint count = BitConverter.ToUInt32(data, 2);
		if (count == 0 || data.Length < 6 + count * 8)
		{
			throw new InvalidOperationException($"图像归一化多边形 ROI 顶点数 {count} 与数据长度 {data.Length} 不符");
		}
		double[] xs = new double[count];
		double[] ys = new double[count];
		for (int i = 0; i < count; i++)
		{
			xs[i] = BitConverter.ToSingle(data, 6 + i * 8);
			ys[i] = BitConverter.ToSingle(data, 6 + i * 8 + 4);
		}
		return new RoiInfo
		{
			Type = 4,
			PolygonXNorm = xs,
			PolygonYNorm = ys
		};
	}

	/// <summary>把归一化 ROI 换算为像素数据与检测区域端口值（掩膜计算与端口发布共用同一几何）。</summary>
	public void Resolve(int imageWidth, int imageHeight)
	{
		switch (Type)
		{
			case 2:
				BoxCenterX = CenterXNorm * imageWidth;
				BoxCenterY = CenterYNorm * imageHeight;
				BoxWidth = WidthNorm * imageWidth;
				BoxHeight = HeightNorm * imageHeight;
				BoxAngle = AngleDeg;
				break;
			case 3:
				AnnulusCenterX = CenterXNorm * imageWidth;
				AnnulusCenterY = CenterYNorm * imageHeight;
				AnnulusInnerRadius = InnerRadiusNorm * imageWidth;
				AnnulusOuterRadius = OuterRadiusNorm * imageWidth;
				AnnulusStartAngle = StartAngleDeg;
				AnnulusAngleExtend = AngleExtendDeg;
				BoxCenterX = AnnulusCenterX;
				BoxCenterY = AnnulusCenterY;
				BoxWidth = 2 * AnnulusOuterRadius;
				BoxHeight = 2 * AnnulusOuterRadius;
				BoxAngle = 0;
				break;
			case 4:
				ResolvePolygon(imageWidth, imageHeight);
				break;
			default:
				BoxCenterX = imageWidth / 2.0;
				BoxCenterY = imageHeight / 2.0;
				BoxWidth = imageWidth;
				BoxHeight = imageHeight;
				break;
		}
	}

	private void ResolvePolygon(int imageWidth, int imageHeight)
	{
		double minX = double.MaxValue;
		double minY = double.MaxValue;
		double maxX = double.MinValue;
		double maxY = double.MinValue;
		PolygonX = new double[PolygonXNorm.Length];
		PolygonY = new double[PolygonYNorm.Length];
		for (int i = 0; i < PolygonXNorm.Length; i++)
		{
			double x = PolygonXNorm[i] * imageWidth;
			double y = PolygonYNorm[i] * imageHeight;
			PolygonX[i] = x;
			PolygonY[i] = y;
			minX = Math.Min(minX, x);
			maxX = Math.Max(maxX, x);
			minY = Math.Min(minY, y);
			maxY = Math.Max(maxY, y);
		}
		BoxCenterX = (minX + maxX) / 2.0;
		BoxCenterY = (minY + maxY) / 2.0;
		BoxWidth = maxX - minX;
		BoxHeight = maxY - minY;
		BoxAngle = 0;
	}
}

/// <summary>ROI 掩膜：区域内 255、区域外 0（原厂“根据检测区域计算出的二值掩膜”）。</summary>
internal static class RoiMask
{
	public static ImageData Build(int width, int height, RoiInfo roi)
	{
		roi.Resolve(width, height);
		byte[] buffer = new byte[width * height];
		Fill(buffer, width, height, roi);
		return new ImageData
		{
			Width = width,
			Height = height,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = PixelFormats.Gray8,
			DetailedPixelFormat = 17301505u
		};
	}

	public static void Fill(byte[] buffer, int width, int height, RoiInfo roi)
	{
		switch (roi.Type)
		{
			case 2:
				FillBox(buffer, width, height, roi.BoxCenterX, roi.BoxCenterY, roi.BoxWidth, roi.BoxHeight, roi.BoxAngle);
				break;
			case 3:
				FillAnnulus(buffer, width, height, roi);
				break;
			case 4:
				FillPolygon(buffer, width, height, roi);
				break;
			default:
				for (int i = 0; i < buffer.Length; i++)
				{
					buffer[i] = 255;
				}
				break;
		}
	}

	private static void FillBox(byte[] buffer, int width, int height, double centerX, double centerY, double boxWidth, double boxHeight, double angleDeg)
	{
		double radians = angleDeg * Math.PI / 180.0;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);
		double halfW = boxWidth / 2.0;
		double halfH = boxHeight / 2.0;
		for (int y = 0; y < height; y++)
		{
			double dy = y + 0.5 - centerY;
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				double dx = x + 0.5 - centerX;
				double u = cos * dx + sin * dy;
				double v = -sin * dx + cos * dy;
				if (Math.Abs(u) <= halfW && Math.Abs(v) <= halfH)
				{
					buffer[row + x] = 255;
				}
			}
		}
	}

	private static void FillAnnulus(byte[] buffer, int width, int height, RoiInfo roi)
	{
		double inner = roi.AnnulusInnerRadius;
		double outer = roi.AnnulusOuterRadius;
		double start = roi.AnnulusStartAngle;
		double extend = roi.AnnulusAngleExtend;
		bool fullRing = Math.Abs(extend) >= 359.999;
		for (int y = 0; y < height; y++)
		{
			double dy = y + 0.5 - roi.AnnulusCenterY;
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				double dx = x + 0.5 - roi.AnnulusCenterX;
				double radius = Math.Sqrt(dx * dx + dy * dy);
				if (radius < inner || radius > outer)
				{
					continue;
				}
				if (!fullRing)
				{
					// 图像坐标 y 向下：数学角 theta 对应视觉逆时针；这里按数学角判定扇环范围。
					double theta = Math.Atan2(-dy, dx) * 180.0 / Math.PI;
					double delta = NormalizeDegrees(theta - start);
					if (extend >= 0)
					{
						if (delta > extend)
						{
							continue;
						}
					}
					else if (delta < 360.0 + extend)
					{
						continue;
					}
				}
				buffer[row + x] = 255;
			}
		}
	}

	private static void FillPolygon(byte[] buffer, int width, int height, RoiInfo roi)
	{
		double[] xs = roi.PolygonX;
		double[] ys = roi.PolygonY;
		int count = xs.Length;
		for (int y = 0; y < height; y++)
		{
			double py = y + 0.5;
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				if (ContainsPoint(xs, ys, count, x + 0.5, py))
				{
					buffer[row + x] = 255;
				}
			}
		}
	}

	private static bool ContainsPoint(double[] xs, double[] ys, int count, double px, double py)
	{
		bool inside = false;
		for (int i = 0, j = count - 1; i < count; j = i++)
		{
			bool intersects = ys[i] > py != ys[j] > py;
			if (intersects)
			{
				double xCross = (xs[j] - xs[i]) * (py - ys[i]) / (ys[j] - ys[i]) + xs[i];
				if (px < xCross)
				{
					inside = !inside;
				}
			}
		}
		return inside;
	}

	private static double NormalizeDegrees(double degrees)
	{
		double value = degrees % 360.0;
		return value < 0 ? value + 360.0 : value;
	}
}
