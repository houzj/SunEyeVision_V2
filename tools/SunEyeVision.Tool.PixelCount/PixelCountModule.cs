using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using HalconDotNet;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.PixelCount;

/// <summary>
/// 像素统计模块（原厂 Measurement/IMVSPixelCountModu，非 VA；toolTip = IMVSPixelCountModu_Tip，
/// 与本仓 PixelCountVA 的 IMVSPixelCountModuVA_Tip 不同）。
/// 职责：读输入端口 → 统计低/高阈值内像素数与比率 → 发布输出端口；参数页与显示由声明包驱动。
/// 执行：读输入图像 + 检测区域 + 屏蔽区，单阈值统计 → 发布 Count/Ratio/ROI/掩膜/二值图。
/// </summary>
public class PixelCountModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public PixelCountModule(object param)
		: base(param, "IMVSPixelCountModu")
	{
	}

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
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		if (image.PixelFormat.BitsPerPixel != 8 || image.ImageBuffer.Length != image.Width * image.Height)
		{
			throw new NotSupportedException(
				$"像素统计当前仅支持 MONO8 图像，输入像素格式={image.PixelFormat}（协议值 {image.DetailedPixelFormat}）。");
		}

		int low = ParseInt("LowThresh");
		int high = ParseInt("HighThresh");
		bool binaryEnable = ParseBool("BinaryEnable");

		CountRegion region = ResolveRegion(image.Width, image.Height);
		List<(float[] Xs, float[] Ys)> blindAreas = ReadBlindAreas(image.Width, image.Height);

		long started = Stopwatch.GetTimestamp();
		using HObject himage = PixelCountAlgorithm.ToHImage(image);
		using HObject roiRegionRaw = PixelCountAlgorithm.BuildRegion(region);
		using HObject roiRegion = PixelCountAlgorithm.SubtractBlindAreas(roiRegionRaw, blindAreas, image.Width, image.Height);
		double area = PixelCountAlgorithm.RegionArea(roiRegion);
		PixelCountOutcome outcome = PixelCountAlgorithm.Run(himage, roiRegion, low, high, region, area, binaryEnable);
		outcome.Passed = PixelCountAlgorithm.Judge(
			ParseBool("CountLimitEnable"), ParseInt("CountLimitLow"), ParseInt("CountLimitHigh"),
			ParseBool("RatioLimitEnable"), ParseDouble("RatioLimitLow"), ParseDouble("RatioLimitHigh"),
			outcome.PixelCount, outcome.Ratio);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, image, binaryEnable, runTime);
		PublishFixture();
	}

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
					$"像素统计未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，尺寸={width}x{height}，像素格式={pixelFormat}");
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
		return DirectAnnulus(centerX, centerY, radius / 2d, radius, startAngle, delta);
	}

	private void PublishResult(PixelCountOutcome outcome, ImageData inputImage, bool binaryEnable, double runTime)
	{
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { runTime });
		PublishOutputValue(Outputs["ModuStatus"], new object[] { outcome.Passed ? 1 : 0 });
		PublishOutputValue(Outputs["Count"], new object[] { outcome.PixelCount });
		PublishOutputValue(Outputs["Ratio"], new object[] { (float)outcome.Ratio });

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

		// OutputImage：BinaryEnable=True 时输出二值图，否则原样透传输入图像。
		ImageData outImage = binaryEnable && outcome.OutputImage != null ? outcome.OutputImage : inputImage;
		SevIO imagePort = Outputs["OutputImage"];
		PublishOutputValue(imagePort.Children["OutImage"], new object[] { outImage });
		PublishOutputValue(imagePort.Children["OutImageWidth"], new object[] { outImage.Width });
		PublishOutputValue(imagePort.Children["OutImageHeight"], new object[] { outImage.Height });
		PublishOutputValue(imagePort.Children["OutImagePixelFormat"], new object[] { (int)outImage.DetailedPixelFormat });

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
			throw new InvalidOperationException($"像素统计缺少参数 {key}（检查 IMVSPixelCountModuAlgorithm.xml 声明）");
		}
		return int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"像素统计缺少参数 {key}（检查 IMVSPixelCountModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private double ParseDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"像素统计缺少参数 {key}（检查 IMVSPixelCountModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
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
}
