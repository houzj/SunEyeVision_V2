using System.Runtime.InteropServices;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageBinarization;

/// <summary>
/// 图像二值化模块（原厂 ImageProcessing/IMVSBinaryModu）。
///
/// 端口与参数声明沿用原厂（包内 ImageBinarization.xml / ImageBinarizationAlgorithm.xml / ImageBinarizationAlgorithmTab.xml / ImageBinarizationDisplay.xml）。
/// 执行链：输入图像 + ROI → 五种二值化之一 → 输出图像/掩膜 + 检测区结果。
/// 未迁移的输入（扇环 ROI、夹具修正、屏蔽多边形）在连接时会明确报错，不静默忽略。
/// </summary>
public class ImageBinarizationModule : SevModule
{
	private const int Mono8PixelFormat = 17301505;

	private ImageBinarizationParam _param;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	// 模块名由基类写入（CreatModuleByInfo 另外再赋 StrModuleName），不要用可选参数，否则反射找不到构造。
	public ImageBinarizationModule(object param)
		: base(param, "IMVSBinaryModu")
	{
	}

	/// <summary>
	/// 创建后建立参数对象：新节点写 ROI 默认（全图）与空屏蔽区；
	/// 重开方案时保持用户已保存的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		ImageBinarizationParam binaryParam = EnsureParam();
		if (!HasBinaryParam(binaryParam.RoiManager.RoiName))
		{
			binaryParam.RoiManager.SetDrawRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			binaryParam.EnsureEmptyExternRoi();
		}
	}

	private ImageBinarizationParam EnsureParam()
	{
		if (_param == null)
		{
			_param = new ImageBinarizationParam(ID);
		}
		return _param;
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		ImageData image = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("二值化未取到输入图像（InputImage.InImage）");
		}

		EnsureUnsupportedInputsAbsent();

		BinaryOptions options = ReadOptions();
		RoiSelection roi = ReadRoi(image);
		// InMask 为可选输入（IsForce=false），未连接时保持 null，与算法原口径一致。
		ImageData mask = IsConnected("InMask")
			? ReadInputImageValue(null, "InMask", "InMaskWidth", "InMaskHeight", "InMaskPixelFormat")
			: null;

		BinaryOutput output = ImageBinarizationAlgorithm.Run(image, options, roi, mask);
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		ExcludeBlindAreas(output.Mask, blindAreas);

		PublishImage("OutputImage", "OutImage", output.Image);
		PublishImage("OutputMask", "OutMask", output.Mask);
		PublishDetectRoi(roi.IsFullImage
			? new RoiSelection { CenterX = image.Width / 2.0, CenterY = image.Height / 2.0, Width = image.Width, Height = image.Height, AngleDeg = 0 }
			: roi);
		PublishBlindAreas(blindAreas);
		PublishFixture();

		watch.Stop();
		// 原厂 CIMVSImageBinaryModu::ProcessOutput @0x18001f100 以 this+0x15d90 == 1 才算成功并发布结果；
		// 本工具不再自写 ModuStatus（此前误写 0），由执行引擎按执行状态统一发布 1/0。
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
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

	private BinaryOptions ReadOptions()
	{
		return new BinaryOptions
		{
			BinaryType = ReadInt("BinaryType"),
			CompareType = ReadInt("CompareType"),
			NonRoiType = ReadInt("NonROIPrcType"),
			LowThreshold = ReadDouble("LowThreshold"),
			HighThreshold = ReadDouble("HighThreshold"),
			ThresholdOffset = ReadDouble("ThresholdOffset"),
			KernelWidth = ReadInt("KernelWidth"),
			KernelHeight = ReadInt("KernelHeight"),
			GaussKernelSize = ReadInt("GaussKernelSize"),
			GaussSigma = ReadDouble("GaussSigma"),
			SauvolaAdjustCoef = ReadDouble("SauvolaAdjustCoef"),
			SauvolaRange = ReadDouble("SauvolaRange"),
			SauvolaSegType = ReadInt("SauvolaSegType"),
			SauvolaWinWidth = ReadInt("SauvolaWinWidth"),
			SauvolaWinHeight = ReadInt("SauvolaWinHeight")
		};
	}

	/// <summary>
	/// ROI 优先级：输入端口（继承）→ 参数页绘制 → 整幅图。
	/// 绘制的扇环/多边形尚未迁移，命中即报错，不退化成整幅图。
	/// </summary>
	private RoiSelection ReadRoi(ImageData image)
	{
		// 扇环优先：原厂 IMVSBinaryModu.dll FUN_18001bed0 —— 圆心/外半径必填，
		// 内半径缺省 0、起始角缺省 0（归一到 ±180）、张角缺省 360。
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			RoiSelection annulus = new RoiSelection
			{
				IsAnnulus = true,
				CenterX = ReadInputDouble("roiAnnulusCenterX", 0),
				CenterY = ReadInputDouble("roiAnnulusCenterY", 0),
				InnerRadius = ReadInputDouble("roiAnnulusInnerRadius", 0),
				OuterRadius = ReadInputDouble("roiAnnulusOuterRadius", 0),
				StartAngleDeg = NormalizeAngle(ReadInputDouble("roiAnnulusStartAngle", 0)),
				AngleExtentDeg = ReadInputDouble("roiAnnulusAngleExtend", 360)
			};
			if (!(annulus.OuterRadius > 0) || annulus.OuterRadius <= annulus.InnerRadius)
			{
				throw new InvalidOperationException(
					$"二值化扇环 ROI 无效：内半径 {annulus.InnerRadius}、外半径 {annulus.OuterRadius}（roiAnnulus* 输入）");
			}
			return annulus;
		}

		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			RoiSelection portRoi = new RoiSelection
			{
				CenterX = ReadInputDouble("roicenterx", 0),
				CenterY = ReadInputDouble("roicentery", 0),
				Width = ReadInputDouble("roiwidth", 0),
				Height = ReadInputDouble("roiheight", 0),
				AngleDeg = ReadInputDouble("roiangle", 0)
			};
			if (!portRoi.IsFullImage)
			{
				return portRoi;
			}
		}

		if (TryReadDrawBox((uint)image.Width, (uint)image.Height, out RectBox box))
		{
			return new RoiSelection
			{
				CenterX = box.CenterPoint.X,
				CenterY = box.CenterPoint.Y,
				Width = box.BoxWidth,
				Height = box.BoxHeight,
				AngleDeg = box.Angle
			};
		}
		byte? roiKind = ReadRoiKind();
		if (roiKind == (byte)RoiType.ROI_TYPE_ANNULUS || roiKind == (byte)RoiType.ROI_TYPE_POLYGON)
		{
			throw new NotSupportedException($"二值化 ROI 类型 {roiKind} 尚未迁移（参数页绘制）");
		}
		return new RoiSelection();
	}

	/// <summary>
	/// 读取参数 <c>RoiType</c> 的首字节（原厂 ROI 二进制第一个字节就是 ROI 形状类型，
	/// 见 RoiBox.bRoiType / RoiType.cs 的 ROIType 取值）。
	/// </summary>
	private byte? ReadRoiKind()
	{
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length == 0)
		{
			return null;
		}
		return data[0];
	}

	/// <summary>
	/// 读取参数页绘制的矩形 ROI。原厂 ROI 二进制布局即 RoiBox 结构本身：
	/// <c>[bRoiType][bVersion][fCenterX][fCenterY][fWidth][fHeight][fAngle]</c>（归一化），
	/// 这里按图像尺寸还原成像素；未绘制或不是矩形时返回 false。
	/// </summary>
	private bool TryReadDrawBox(uint imageWidth, uint imageHeight, out RectBox box)
	{
		box = null;
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null
			|| data.Length < Marshal.SizeOf(typeof(RoiBox))
			|| data[0] != (byte)RoiType.ROI_TYPE_BOX)
		{
			return false;
		}
		RoiBox raw = SevRoiCodec.ToStructure<RoiBox>(data);
		if (raw.fWidth <= 0 || raw.fHeight <= 0)
		{
			return false;
		}
		box = new RectBox
		{
			CenterPoint = new PointF { X = raw.fCenterX * imageWidth, Y = raw.fCenterY * imageHeight },
			BoxWidth = raw.fWidth * imageWidth,
			BoxHeight = raw.fHeight * imageHeight,
			Angle = raw.fAngle
		};
		return true;
	}

	/// <summary>
	/// 读屏蔽区多边形（<c>ExternRoiType</c>）：ROISelecter 写回归一化坐标
	/// （ROISelecter.cs:2585-2610 → <c>GetNormalizeParseBytes</c>），按图像尺寸换算为像素。
	/// 未绘制屏蔽区时参数为 2 字节空头（[0][0]），解析结果为零条多边形。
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

	internal static (float[] Xs, float[] Ys) ParseInheritedBlindArea(string text)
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

	/// <summary>
	/// 输出掩膜扣除屏蔽区：原厂帮助（图像二值化·模块结果）说明输出掩膜“根据检测区域和屏蔽区域计算”，
	/// 屏蔽区为“需屏蔽的 ROI 区域（不进行检测）”。
	/// </summary>
	private static void ExcludeBlindAreas(ImageData mask, List<(float[] Xs, float[] Ys)> areas)
	{
		if (mask?.ImageBuffer == null || areas.Count == 0)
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
			throw new InvalidOperationException("二值化缺少屏蔽区输出端口（BlindPolygon / BlindPolygonString）");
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
			throw new InvalidOperationException($"二值化缺少输出端口 {portName}");
		}
		PublishOutputValue(port.Children[childName], new object[] { image });
		PublishOutputValue(port.Children[childName + "Width"], new object[] { image.Width });
		PublishOutputValue(port.Children[childName + "Height"], new object[] { image.Height });
		PublishOutputValue(port.Children[childName + "PixelFormat"], new object[] { Mono8PixelFormat });
	}

	private void PublishDetectRoi(RoiSelection roi)
	{
		if (roi.IsAnnulus)
		{
			PublishOutputValue(Outputs["DetectAnnulusCenterX"], new object[] { (float)roi.CenterX });
			PublishOutputValue(Outputs["DetectAnnulusCenterY"], new object[] { (float)roi.CenterY });
			PublishOutputValue(Outputs["DetectAnnulusInnerRadius"], new object[] { (float)roi.InnerRadius });
			PublishOutputValue(Outputs["DetectAnnulusOuterRadius"], new object[] { (float)roi.OuterRadius });
			PublishOutputValue(Outputs["DetectAnnulusStartAngle"], new object[] { (float)roi.StartAngleDeg });
			PublishOutputValue(Outputs["DetectAnnulusAngleExtend"], new object[] { (float)roi.AngleExtentDeg });
			PublishOutputValue(Outputs["MultiDetectAnnulusCenterX"], new object[] { (float)roi.CenterX });
			PublishOutputValue(Outputs["MultiDetectAnnulusCenterY"], new object[] { (float)roi.CenterY });
			PublishOutputValue(Outputs["MultiDetectAnnulusInnerRadius"], new object[] { (float)roi.InnerRadius });
			PublishOutputValue(Outputs["MultiDetectAnnulusOuterRadius"], new object[] { (float)roi.OuterRadius });
			PublishOutputValue(Outputs["MultiDetectAnnulusStartAngle"], new object[] { (float)roi.StartAngleDeg });
			PublishOutputValue(Outputs["MultiDetectAnnulusAngleExtend"], new object[] { (float)roi.AngleExtentDeg });
			return;
		}

		PublishOutputValue(Outputs["DetectCenterX"], new object[] { roi.CenterX });
		PublishOutputValue(Outputs["DetectCenterY"], new object[] { roi.CenterY });
		PublishOutputValue(Outputs["DetectWidth"], new object[] { roi.Width });
		PublishOutputValue(Outputs["DetectHeight"], new object[] { roi.Height });
		PublishOutputValue(Outputs["DetectAngle"], new object[] { roi.AngleDeg });
		PublishOutputValue(Outputs["ROIsCenterX"], new object[] { roi.CenterX });
		PublishOutputValue(Outputs["ROIsCenterY"], new object[] { roi.CenterY });
		PublishOutputValue(Outputs["ROIsWidth"], new object[] { roi.Width });
		PublishOutputValue(Outputs["ROIsHeight"], new object[] { roi.Height });
		PublishOutputValue(Outputs["ROIsAngle"], new object[] { roi.AngleDeg });
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"二值化缺少参数 {key}（检查 ImageBinarizationAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}

	/// <summary>角度归一到 (-180,180]（原厂 IMVSBinaryModu.dll FUN_18001bed0 对起始角的处理）。</summary>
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
}
