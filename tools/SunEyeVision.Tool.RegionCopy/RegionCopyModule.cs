using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Media;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.RegionCopy;

/// <summary>
/// 拷贝填充模块（原厂 ImageProcessing/IMVSRegionCopyModu）。
///
/// 端口与参数声明沿用原厂包（IMVSRegionCopyModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入图像 + ROI（矩形/扇环/多边形）→ 拷贝或填充 → 输出图像（ROI 最小外接矩形）+ 输出掩膜 + 检测区域。
/// 参数键与原生模块一致：RegionType / ExtFillVal / FillVal（IMVSRegionCopyModuAlgorithm.xml）。
/// 未迁移输入（位置修正、RGB24 输出）连接/命中即报错，不静默忽略。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class RegionCopyModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	private const byte RoiTypeFull = 1;

	private const byte RoiTypeBox = 2;

	private const byte RoiTypeAnnulus = 3;

	private const byte RoiTypePolygon = 4;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public RegionCopyModule(object param)
		: base(param, "IMVSRegionCopyModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c> 二进制，参数不存在时 ROISelecter 读失败
	/// 并置 GetParamErro，界面上就是黄框（ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=True（IMVSRegionCopyModuAlgorithmTab.xml），默认写全屏头 [1][0]，
	/// 与已验证工具（CircleFind/ImageBinarization/PixelCountVA/ContourMatch）同口径。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Full Box SectorRing Polygon Sector");
		if (roi.TryReadRoiBinary() == null)
		{
			roi.SetDefaultRoi();
		}
	}

	public override void ExecuteModule()
	{

		ImageData image = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("拷贝填充未取到输入图像（InputImage.InImage）");
		}

		RegionCopyOptions options = new RegionCopyOptions
		{
			RegionType = ReadInt("RegionType"),
			ExtFillVal = ReadInt("ExtFillVal"),
			FillVal = ReadInt("FillVal")
		};

		CopyRoiInfo roi = ReadRoi(image);
		roi.Resolve(image.Width, image.Height);
		byte[] mask = new byte[image.Width * image.Height];
		roi.FillMask(mask, image.Width, image.Height);

		RegionCopyAlgorithm.GetMaskBounds(mask, image.Width, image.Height, out int row1, out int col1, out int row2, out int col2);
		ImageData output = RegionCopyAlgorithm.Run(image, options, mask, row1, col1, row2, col2);
		ImageData outputMask = CropMask(mask, image.Width, row1, col1, row2, col2);

		PublishImage(output, outputMask);
		PublishDetectRoi(roi, row1, col1, row2, col2);
	
		PublishFixture();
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



	private CopyRoiInfo ReadRoi(ImageData image)
	{
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			return CopyRoiInfo.FromBox(new RoiBox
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
			return CopyRoiInfo.FromAnnulusPort(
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
					return CopyRoiInfo.FullFrame();
				}
				if (entry[0] == RoiTypeBox)
				{
					return CopyRoiInfo.FromBox(SevRoiCodec.ToStructure<RoiBox>(entry));
				}
				if (entry[0] == RoiTypeAnnulus)
				{
					return CopyRoiInfo.FromAnnulus(SevRoiCodec.ToStructure<RoiAnnulus>(entry));
				}
				if (entry[0] == RoiTypePolygon)
				{
					return CopyRoiInfo.FromPolygon(entry);
				}
				sawUnsupported = true;
			}
			if (sawUnsupported)
			{
				throw new NotSupportedException("拷贝填充 ROI 类型不受执行侧支持（全图/矩形/扇环/多边形）");
			}
		}
		return CopyRoiInfo.FullFrame();
	}

	private static ImageData CropMask(byte[] mask, int width, int row1, int col1, int row2, int col2)
	{
		int w = col2 - col1 + 1;
		int h = row2 - row1 + 1;
		byte[] buffer = new byte[w * h];
		for (int y = 0; y < h; y++)
		{
			Array.Copy(mask, (row1 + y) * width + col1, buffer, y * w, w);
		}
		return new ImageData
		{
			Width = w,
			Height = h,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}

	private void PublishImage(ImageData output, ImageData outputMask)
	{
		SevIO imagePort = Outputs["OutputImage"];
		if (imagePort == null)
		{
			throw new InvalidOperationException("拷贝填充缺少输出端口 OutputImage");
		}
		PublishOutputValue(imagePort.Children["OutImage"], new object[] { output });
		PublishOutputValue(imagePort.Children["OutImageWidth"], new object[] { output.Width });
		PublishOutputValue(imagePort.Children["OutImageHeight"], new object[] { output.Height });
		PublishOutputValue(imagePort.Children["OutImagePixelFormat"], new object[] { Mono8PixelFormat });

		SevIO maskPort = Outputs["OutputMask"];
		if (maskPort == null)
		{
			throw new InvalidOperationException("拷贝填充缺少输出端口 OutputMask");
		}
		PublishOutputValue(maskPort.Children["OutMask"], new object[] { outputMask });
		PublishOutputValue(maskPort.Children["OutMaskWidth"], new object[] { outputMask.Width });
		PublishOutputValue(maskPort.Children["OutMaskHeight"], new object[] { outputMask.Height });
		PublishOutputValue(maskPort.Children["OutMaskPixelFormat"], new object[] { Mono8PixelFormat });
	}

	private void PublishDetectRoi(CopyRoiInfo roi, int row1, int col1, int row2, int col2)
	{
		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("拷贝填充缺少输出端口 ROI");
		}
		PublishOutputValue(port.Children["DetectCenterX"], new object[] { (float)((col1 + col2) / 2.0) });
		PublishOutputValue(port.Children["DetectCenterY"], new object[] { (float)((row1 + row2) / 2.0) });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { (float)(col2 - col1 + 1) });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { (float)(row2 - row1 + 1) });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { 0f });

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

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	private double ReadInputDouble(string portName)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"拷贝填充 ROI 输入 {portName} 已连接但本次执行无值");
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
			throw new InvalidOperationException($"拷贝填充缺少参数 {key}（检查 IMVSRegionCopyModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}

/// <summary>拷贝填充 ROI 快照（二进制口径：中心按图宽/高、半径按图宽归一化、角度为度）。</summary>
internal sealed class CopyRoiInfo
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

	public double[] PolygonX;

	public double[] PolygonY;

	public bool HasAnnulus => Type == 3;

	public double AnnulusCenterX;

	public double AnnulusCenterY;

	public double AnnulusInnerRadius;

	public double AnnulusOuterRadius;

	public double AnnulusStartAngle;

	public double AnnulusAngleExtend;

	public static CopyRoiInfo FullFrame()
	{
		return new CopyRoiInfo
		{
			Type = 1,
			CenterXNorm = 0.5,
			CenterYNorm = 0.5,
			WidthNorm = 1,
			HeightNorm = 1
		};
	}

	public static CopyRoiInfo FromBox(RoiBox box)
	{
		return new CopyRoiInfo
		{
			Type = 2,
			CenterXNorm = box.fCenterX,
			CenterYNorm = box.fCenterY,
			WidthNorm = box.fWidth,
			HeightNorm = box.fHeight,
			AngleDeg = box.fAngle
		};
	}

	public static CopyRoiInfo FromAnnulus(RoiAnnulus annulus)
	{
		// 原厂扇环两种版本（ROISectorRing.GetIROI）：bVersion==1 为 OverSector，fEndAngle 存角度范围；
		// 其余为 SectorRing，fEndAngle 存终点角度；起点与终点相等表示整圆。
		double start = annulus.fStartAngle;
		double extend = annulus.bVersion == 1
			? Math.Abs(annulus.fEndAngle)
			: annulus.fEndAngle - annulus.fStartAngle;
		if (Math.Abs(extend) < 1e-4)
		{
			extend = 360.0;
		}
		return new CopyRoiInfo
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

	/// <summary>扇环 ROI 由端口连接输入时（端口给像素半径、起点角度与角度范围）。</summary>
	public static CopyRoiInfo FromAnnulusPort(double centerX, double centerY, double innerRadius, double outerRadius, double startAngle, double angleExtend, int imageWidth, int imageHeight)
	{
		return new CopyRoiInfo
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
	public static CopyRoiInfo FromPolygon(byte[] data)
	{
		if (data.Length < 6)
		{
			throw new InvalidOperationException($"拷贝填充多边形 ROI 数据长度 {data.Length} 不足以容纳顶点数");
		}
		uint count = BitConverter.ToUInt32(data, 2);
		if (count == 0 || data.Length < 6 + count * 8)
		{
			throw new InvalidOperationException($"拷贝填充多边形 ROI 顶点数 {count} 与数据长度 {data.Length} 不符");
		}
		double[] xs = new double[count];
		double[] ys = new double[count];
		for (int i = 0; i < count; i++)
		{
			xs[i] = BitConverter.ToSingle(data, 6 + i * 8);
			ys[i] = BitConverter.ToSingle(data, 6 + i * 8 + 4);
		}
		return new CopyRoiInfo
		{
			Type = 4,
			PolygonXNorm = xs,
			PolygonYNorm = ys
		};
	}

	public void Resolve(int imageWidth, int imageHeight)
	{
		if (Type == 3)
		{
			AnnulusCenterX = CenterXNorm * imageWidth;
			AnnulusCenterY = CenterYNorm * imageHeight;
			AnnulusInnerRadius = InnerRadiusNorm * imageWidth;
			AnnulusOuterRadius = OuterRadiusNorm * imageWidth;
			AnnulusStartAngle = StartAngleDeg;
			AnnulusAngleExtend = AngleExtendDeg;
		}
		if (Type == 4)
		{
			PolygonX = new double[PolygonXNorm.Length];
			PolygonY = new double[PolygonYNorm.Length];
			for (int i = 0; i < PolygonXNorm.Length; i++)
			{
				PolygonX[i] = PolygonXNorm[i] * imageWidth;
				PolygonY[i] = PolygonYNorm[i] * imageHeight;
			}
		}
	}

	public void FillMask(byte[] buffer, int width, int height)
	{
		switch (Type)
		{
			case 2:
				FillBox(buffer, width, height);
				break;
			case 3:
				FillAnnulus(buffer, width, height);
				break;
			case 4:
				FillPolygon(buffer, width, height);
				break;
			default:
				for (int i = 0; i < buffer.Length; i++)
				{
					buffer[i] = 255;
				}
				break;
		}
	}

	private void FillBox(byte[] buffer, int width, int height)
	{
		double centerX = CenterXNorm * width;
		double centerY = CenterYNorm * height;
		double boxWidth = WidthNorm * width;
		double boxHeight = HeightNorm * height;
		double radians = AngleDeg * Math.PI / 180.0;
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

	private void FillAnnulus(byte[] buffer, int width, int height)
	{
		double inner = AnnulusInnerRadius;
		double outer = AnnulusOuterRadius;
		double start = AnnulusStartAngle;
		double extend = AnnulusAngleExtend;
		bool fullRing = Math.Abs(extend) >= 359.999;
		for (int y = 0; y < height; y++)
		{
			double dy = y + 0.5 - AnnulusCenterY;
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				double dx = x + 0.5 - AnnulusCenterX;
				double radius = Math.Sqrt(dx * dx + dy * dy);
				if (radius < inner || radius > outer)
				{
					continue;
				}
				if (!fullRing)
				{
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

	private void FillPolygon(byte[] buffer, int width, int height)
	{
		int count = PolygonX.Length;
		for (int y = 0; y < height; y++)
		{
			double py = y + 0.5;
			int row = y * width;
			for (int x = 0; x < width; x++)
			{
				if (ContainsPoint(count, x + 0.5, py))
				{
					buffer[row + x] = 255;
				}
			}
		}
	}

	private bool ContainsPoint(int count, double px, double py)
	{
		bool inside = false;
		for (int i = 0, j = count - 1; i < count; j = i++)
		{
			bool intersects = (PolygonY[i] > py) != (PolygonY[j] > py);
			if (intersects)
			{
				double xCross = (PolygonX[j] - PolygonX[i]) * (py - PolygonY[i]) / (PolygonY[j] - PolygonY[i]) + PolygonX[i];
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
