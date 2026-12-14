using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.PixelCountVA;

/// <summary>
/// 像素统计模块（原厂 Measurement/IMVSPixelCountModuVA，工具箱可见变体；
/// 同名无 VA 的 IMVSPixelCountModu 在原厂 ToolItemInfo 里 isVisible=false，不迁）。
/// 职责：读输入端口 → 算法 → 发布输出端口；参数页与结果显示由声明包驱动，本类不建 UI。
/// </summary>
public class PixelCountModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	// 模块名由基类写入，不要用可选参数，否则反射找不到构造。
	public PixelCountModule(object param)
		: base(param, "IMVSPixelCountModuVA")
	{
	}

	/// <summary>
	/// 创建后钩子：新节点写全屏默认 ROI（roiType 含 "Full"，参数页显示全屏选中）与空屏蔽区；
	/// 重开方案保持用户已保存的值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		PixelCountParam toolParam = new PixelCountParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
		// 原厂由原生模块建立阈值范围参数；本产品没有原生模块，首次创建/重开老方案时补默认值，
		// 否则参数页 PixelModuRangeConfigList.GetParamUnit 读 Threshold_nums 抛 E0000001。
		if (!TryGetParam("Threshold_nums", out _))
		{
			toolParam.EnsureDefaultThresholdRanges();
		}
	}

	/// <summary>执行：输入图像 + 检测区域 + 阈值范围 → 逐条统计 → 发布结果。</summary>
	public override void ExecuteModule()
	{
		EnsureUnsupportedInputsAbsent();

		ImageData image = ReadInputImage();
		if (image.PixelFormat.BitsPerPixel != 8 || image.ImageBuffer.Length != image.Width * image.Height)
		{
			// 原厂多通道阈值口径（DynamicParams 按图像通道生成）未取证，非 8bit 灰度图像登记未迁。
			throw new NotSupportedException(
				$"像素统计当前仅支持 MONO8 图像，输入像素格式={image.PixelFormat}（协议值 {image.DetailedPixelFormat}）。");
		}

		List<ThresholdRange> ranges = ReadThresholdRanges();
		CountRegion region = ResolveRegion(image.Width, image.Height);
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);
		long started = Stopwatch.GetTimestamp();
		using HObject himage = PixelCountAlgorithm.ToHImage(image);
		using HObject roiRegionRaw = PixelCountAlgorithm.BuildRegion(region, image.Width, image.Height);
		using HObject roiRegion = PixelCountAlgorithm.SubtractBlindAreas(roiRegionRaw, blindAreas, image.Width, image.Height);
		double area = PixelCountAlgorithm.RegionArea(roiRegion);
		PixelCountOutcome outcome = PixelCountAlgorithm.Run(himage, roiRegion, ranges, region, area,
			(counts, ratios) => PixelCountAlgorithm.Judge(
				ParseBool("CountLimitEnable"), ParseInt("CountLimitLow"), ParseInt("CountLimitHigh"),
				ParseBool("RatioLimitEnable"), ParseDouble("RatioLimitLow"), ParseDouble("RatioLimitHigh"),
				counts, ratios));
		outcome.OutputMask = PixelCountAlgorithm.RenderMask(FindMaskUnion(outcome, himage, roiRegion, ranges),
			image.Width, image.Height);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
		PublishFixture();
	}

	/// <summary>掩膜在 Run 里已并入结果但未保留对象；这里按同一口径重算命中并集。</summary>
	private HObject FindMaskUnion(PixelCountOutcome outcome, HObject himage, HObject roiRegion, List<ThresholdRange> ranges)
	{
		HObject union = null;
		try
		{
			foreach (ThresholdRange range in ranges)
			{
				HOperatorSet.Threshold(himage, out HObject hit, range.Min, range.Max);
				try
				{
					HOperatorSet.Intersection(hit, roiRegion, out HObject clipped);
					try
					{
						if (union == null)
						{
							HOperatorSet.Union2(clipped, clipped, out HObject clone);
							union = clone;
						}
						else
						{
							HOperatorSet.Union2(union, clipped, out HObject unioned);
							union.Dispose();
							union = unioned;
						}
					}
					finally
					{
						clipped.Dispose();
					}
				}
				finally
				{
					hit.Dispose();
				}
			}
			// 转移所有权给调用方（RenderMask 内部释放）。
			HObject result = union;
			union = null;
			return result;
		}
		finally
		{
			union?.Dispose();
		}
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台按原厂口径把
	/// image 端口承载为 chunk（同 LineFindModule.ReadInputImage 的还原口径）。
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
					$"像素统计未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"像素统计未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	/// <summary>原厂支持但本轮未迁移的输入：连接即报错，避免产出看似正常的结果。</summary>
	private void EnsureUnsupportedInputsAbsent()
	{
		if (IsConnected("InMask") && TryGetLeafValue("InputMask", "InMask") != null)
		{
			throw new NotSupportedException("像素统计输入掩膜（InputMask）尚未迁移");
		}
	}

	/// <summary>
	/// 读屏蔽区多边形（<c>ExternRoiType</c>）：ROISelecter 写回归一化坐标
	/// （ROISelecter.cs:2585-2610 → <c>GetNormalizeParseBytes</c>），按图像尺寸换算为像素。
	/// 未绘制屏蔽区时参数为 2 字节空头（[0][0]），解析结果为零条多边形。
	/// </summary>
	private List<(float[] Xs, float[] Ys)> ReadBlindAreas(int width, int height)
	{
		List<(float[] Xs, float[] Ys)> areas = new();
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

	private object TryGetLeafValue(string portName, string leafName)
	{
		return Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
	}

	/// <summary>
	/// 阈值范围条目：参数页 <see cref="SunEyeVision.XmlParser.ParamTab.PixelModuRangeConfigList"/> 经
	/// Threshold_nums / min_Threshold_i / max_Threshold_i 写入。原厂在未添加条目时同样没有这些参数；
	/// 缺失即报错，避免产出空统计被误读为通过。
	/// </summary>
	private List<ThresholdRange> ReadThresholdRanges()
	{
		if (!TryGetParam("Threshold_nums", out string numsText) || !int.TryParse(numsText, out int nums) || nums <= 0)
		{
			throw new InvalidOperationException("像素统计未配置阈值范围：请在运行参数页添加阈值范围条目。");
		}
		var ranges = new List<ThresholdRange>(nums);
		for (int index = 0; index < nums; index++)
		{
			if (!TryGetParam($"min_Threshold_{index}", out string minText)
				|| !TryGetParam($"max_Threshold_{index}", out string maxText)
				|| !int.TryParse(minText, out int min) || !int.TryParse(maxText, out int max))
			{
				throw new InvalidOperationException($"像素统计第 {index} 个阈值范围参数缺失或无效（min_Threshold_{index}/max_Threshold_{index}）。");
			}
			ranges.Add(new ThresholdRange(min, max, index));
		}
		return ranges;
	}

	/// <summary>
	/// 生效检测区域：环形继承端口优先，其次矩形继承端口，再参数页绘制值。
	/// ROI 类型（PixelCountParam.cs：Full Box SectorRing Sector）：
	/// Box → 矩形；SectorRing → 整环；Sector → 环形扇区（RoiAnnulus 带角度）。
	/// </summary>
	private CountRegion ResolveRegion(int imageWidth, int imageHeight)
	{
		if (IsConnected("roiAnnulusCenterX") || IsConnected("roiAnnulusOuterRadius"))
		{
			return DirectAnnulus(
				ReadInputDouble("roiAnnulusCenterX", 0), ReadInputDouble("roiAnnulusCenterY", 0),
				ReadInputDouble("roiAnnulusInnerRadius", 0), ReadInputDouble("roiAnnulusOuterRadius", 0),
				ReadInputDouble("roiAnnulusStartAngle", 0), ReadInputDouble("roiAnnulusAngleExtend", 360));
		}
		if (IsConnected("roicenterx") || IsConnected("roiwidth"))
		{
			return DirectBox(
				ReadInputDouble("roicenterx", 0), ReadInputDouble("roicentery", 0),
				ReadInputDouble("roiwidth", 0), ReadInputDouble("roiheight", 0), ReadInputDouble("roiangle", 0));
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length < 2)
		{
			return DirectBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d);
		}
		switch ((RoiType)data[0])
		{
			case RoiType.ROI_TYPE_IMAGE:
				return DirectBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d);
			case RoiType.ROI_TYPE_BOX:
			{
				RoiBox box = SevRoiCodec.ToStructure<RoiBox>(data);
				return DirectBox(box.fCenterX * imageWidth, box.fCenterY * imageHeight,
					box.fWidth * imageWidth, box.fHeight * imageHeight, box.fAngle);
			}
			case RoiType.ROI_TYPE_ANNULUS:
			{
				RoiAnnulus annulus = SevRoiCodec.ToStructure<RoiAnnulus>(data);
				return DirectAnnulus(annulus.stCenterPoint.fX * imageWidth, annulus.stCenterPoint.fY * imageHeight,
					annulus.fInnerRadius * imageWidth, annulus.fOuterRadius * imageWidth,
					annulus.fStartAngle, annulus.fEndAngle - annulus.fStartAngle);
			}
			case RoiType.ROI_TYPE_SECTORCALIPER:
			{
				// 扇形 ROI：三点弧（起终点+半径）解圆心（与圆查找同一几何），内径取半径一半（未确认口径）。
				RoiSectorCaliper sector = SevRoiCodec.ToStructure<RoiSectorCaliper>(data);
				return SectorToAnnulus(sector, imageWidth, imageHeight);
			}
			default:
				throw new InvalidOperationException($"像素统计不支持 ROI 类型 {data[0]}：请绘制矩形/圆环/扇形。");
		}
	}

	private static CountRegion DirectBox(double centerX, double centerY, double width, double height, double angle)
	{
		return new CountRegion
		{
			IsAnnulus = false,
			CenterX = centerX,
			CenterY = centerY,
			Width = width,
			Height = height,
			AngleDegrees = angle
		};
	}

	private static CountRegion DirectAnnulus(double centerX, double centerY, double inner, double outer,
		double startAngle, double angleExtend)
	{
		if (!(outer > inner))
		{
			throw new InvalidOperationException($"环形检测区域无效：外半径 {outer} 不大于内半径 {inner}。");
		}
		double extend = angleExtend == 0 ? 360d : angleExtend;
		return new CountRegion
		{
			IsAnnulus = true,
			AnnulusCenterX = centerX,
			AnnulusCenterY = centerY,
			InnerRadius = inner,
			OuterRadius = outer,
			StartAngle = startAngle,
			AngleExtend = extend
		};
	}

	private static CountRegion SectorToAnnulus(RoiSectorCaliper sector, int imageWidth, int imageHeight)
	{
		double startX = sector.fStartX * imageWidth;
		double startY = sector.fStartY * imageHeight;
		double endX = sector.fEndX * imageWidth;
		double endY = sector.fEndY * imageHeight;
		double radius = sector.fRadius * imageWidth;
		if (!(radius > 0))
		{
			throw new InvalidOperationException("扇形检测区域的半径无效。");
		}
		double midX = (startX + endX) / 2d;
		double midY = (startY + endY) / 2d;
		double dx = endX - startX;
		double dy = endY - startY;
		double chord = Math.Sqrt(dx * dx + dy * dy);
		if (!(chord > 0))
		{
			throw new InvalidOperationException("扇形检测区域的起点与终点重合，无法确定圆心。");
		}
		if (chord > 2d * radius)
		{
			throw new InvalidOperationException($"扇形检测区域半径 {radius:F1} 小于弦长一半 {chord / 2d:F1}，无法确定圆心。");
		}
		double half = Math.Sqrt(Math.Max(0d, radius * radius - (chord / 2d) * (chord / 2d)));
		double verticalX = -dy / chord;
		double verticalY = dx / chord;
		double centerX = midX + verticalX * half;
		double centerY = midY + verticalY * half;
		if (sector.nClockWise == 0)
		{
			centerX = midX - verticalX * half;
			centerY = midY - verticalY * half;
		}
		double startAngle = Math.Atan2(startY - centerY, startX - centerX) * 180d / Math.PI;
		double endAngle = Math.Atan2(endY - centerY, endX - centerX) * 180d / Math.PI;
		double delta = (endAngle - startAngle) % 360d;
		if (delta < 0)
		{
			delta += 360d;
		}
		if (sector.nLargeArc != 0 && delta < 180d)
		{
			delta += 360d;
		}
		double inner = radius / 2d;
		return DirectAnnulus(centerX, centerY, inner, radius, startAngle, delta);
	}

	private void PublishResult(PixelCountOutcome outcome, double runTime)
	{
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { runTime });
		// ModuStatus 同 LineFind 口径：判据通过 1、不通过 0。
		PublishOutputValue(Outputs["ModuStatus"], new object[] { outcome.Passed ? 1 : 0 });
		PublishOutputValue(Outputs["Count"], outcome.Count.ConvertAll(c => (object)c).ToArray());
		PublishOutputValue(Outputs["Ratio"], outcome.Ratio.ConvertAll(r => (object)(float)r).ToArray());

		SevIO roiPort = Outputs["ROI"];
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterX"], new object[] { outcome.DetectCenterX });
		PublishOutputValue(roiPort.Children["DetectRectCenterPoint"].Children["DetectCenterY"], new object[] { outcome.DetectCenterY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { outcome.DetectWidth });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { outcome.DetectHeight });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { outcome.DetectAngle });

		SevIO annulusPort = Outputs["ROIAnnulus"];
		PublishOutputValue(annulusPort.Children["DetectAnnulusCenterPoint"].Children["DetectAnnulusCenterX"], new object[] { outcome.DetectAnnulusCenterX });
		PublishOutputValue(annulusPort.Children["DetectAnnulusCenterPoint"].Children["DetectAnnulusCenterY"], new object[] { outcome.DetectAnnulusCenterY });
		PublishOutputValue(annulusPort.Children["DetectAnnulusInnerRadius"], new object[] { outcome.DetectAnnulusInnerRadius });
		PublishOutputValue(annulusPort.Children["DetectAnnulusOuterRadius"], new object[] { outcome.DetectAnnulusOuterRadius });
		PublishOutputValue(annulusPort.Children["DetectAnnulusStartAngle"], new object[] { outcome.DetectAnnulusStartAngle });
		PublishOutputValue(annulusPort.Children["DetectAnnulusAngleExtend"], new object[] { outcome.DetectAnnulusAngleExtend });

		SevIO maskPort = Outputs["OutputMask"];
		if (outcome.OutputMask != null)
		{
			PublishOutputValue(maskPort.Children["OutMask"], new object[] { outcome.OutputMask });
			PublishOutputValue(maskPort.Children["OutMaskWidth"], new object[] { outcome.OutputMask.Width });
			PublishOutputValue(maskPort.Children["OutMaskHeight"], new object[] { outcome.OutputMask.Height });
			PublishOutputValue(maskPort.Children["OutMaskPixelFormat"], new object[] { (int)outcome.OutputMask.DetailedPixelFormat });
		}
		else
		{
			PublishOutputValue(maskPort.Children["OutMask"], Array.Empty<object>());
			PublishOutputValue(maskPort.Children["OutMaskWidth"], Array.Empty<object>());
			PublishOutputValue(maskPort.Children["OutMaskHeight"], Array.Empty<object>());
			PublishOutputValue(maskPort.Children["OutMaskPixelFormat"], Array.Empty<object>());
		}
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*。
	/// 证据：IMVSCircleFindModu.dll <c>FUN_18000bba0 @0x18000bba0</c>（CVmAlgModuleBase::ProcessOutput）
	/// 仅当 moduleState+0xc == 1 时写 10 个 OutputFixture* 叶子，不做坐标换算；
	/// 取值与归一化见 IMVSImageFixtureModu.dll <c>FUN_180008100 @0x180008100</c>：
	/// 逐项取值（任一未连接或无值即不发布）、角度归一到 (-180,180]、缩放 0 按 1。
	/// 工具层不做坐标变换（原厂亦不做），下游按该信息自行修正。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("像素统计缺少输出端口 Output Position Correction Info");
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

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"像素统计缺少参数 {key}（检查 PixelCountVAAlgorithm.xml 声明）");
		}
		return int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"像素统计缺少参数 {key}（检查 PixelCountVAAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"像素统计缺少参数 {key}（检查 PixelCountVAAlgorithm.xml 声明）");
		}
		return double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private double ReadInputDouble(string portName, double fallback)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}
}
