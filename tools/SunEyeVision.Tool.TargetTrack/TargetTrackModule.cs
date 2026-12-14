using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.TargetTrack;

/// <summary>
/// 目标跟踪模块（原厂 Location/IMVSTargetTrackModu）。
/// 职责：连续帧图像 + Box 输入 + 检测区 → 跨帧轨迹状态机（预测 / 重叠关联 / 越线计数 / 缺帧）→ 发布端口；
/// 参数页与结果显示由声明包驱动，本类不建 UI。
///
/// 端口映射（modules/Location/IMVSTargetTrackModu/IMVSTargetTrackModu.xml:31-64/69-150）：
///   · 输入：InputImage（:33-42）、InputBOX（:43-58，逐目标 BoxCenterx/BoxCentery/BoxWidth/BoxHeight/BoxAngle）、
///     InputROI（:59-70，框架 ROI 继承通道 roicenterx/roicentery/roiwidth/roiheight/roiangle）；
///   · 输出：ModuRunTime/ModuStatus/ObjNumOut/CountTotalNum/SingleNum/Polyon Contour Point/Obj Id Position/
///     EdgePointNum/ObjId/TrackRect/TrackSpeedX/TrackSpeedY/Track Line/LineAngle。
///   · 原厂拼写 <c>Polyon Contour Point</c> 按声明包逐字保留。
///
/// 未取证/未代填：DetTrack 的 Box 输入没有订阅时按 0 个目标执行（原生 ProcessAlg 允许 obj_num_in=0，
/// FUN_18147e620 的输入校验为「≤200」而非「>0」）；除此之外所有输出均由状态机/参数直接产生，不造假值。
/// </summary>
public class TargetTrackModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	private readonly TargetTrackStateMachine _machine = new TargetTrackStateMachine();

	private string _lastSignature;

	public TargetTrackModule(object param)
		: base(param, "IMVSTargetTrackModu")
	{
	}

	/// <summary>
	/// 创建后写默认检测区：原厂 CTrackInitInput.TrackRect 为 null 时按整幅图初始化
	/// （ToolPackages/Location-TargetTrack/MVDTrack.Net/VisionDesigner.Track/CTrackTool.cs:210-215），
	/// 参数页 ROISelecter 的 FullScreenEnable=True（IMVSTargetTrackModuAlgorithmTab.xml:45-56）。
	/// 仅当参数不存在时写，重开方案不覆盖用户设置。
	/// </summary>
	protected override void OnModuleCreated()
	{
		TargetTrackParam toolParam = new TargetTrackParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
	}

	/// <summary>
	/// 原厂参数页底部「清空计数」把 <c>ClearTrackCountNum</c> 写空字符串
	/// （legacy/docs/07-工具逆向/decompiled/ModuleControls/IMVSTargetTrackModuControl/Apps.XmlParser.ParamTab/CountBottomCommand.cs:29）。
	/// 原生等价行为是下一次执行重新走 INIT（MVDTrackCpp/0x180003aa0.c:68-118），本实现直接重置状态机。
	/// </summary>
	protected override void OnParamChanged(string key, string value)
	{
		if (key == "ClearTrackCountNum")
		{
			_machine.Reset();
		}
		base.OnParamChanged(key, value);
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		EnsureMono8(image);
		TargetTrackBox roi = ReadRoiBox(image.Width, image.Height);
		List<TargetTrackDetection> detections = ReadDetections();
		TargetTrackOptions options = ReadOptions(roi);
		ResetIfTrackingParametersChanged(options);

		long started = Stopwatch.GetTimestamp();
		TargetTrackStepResult result = _machine.Step(detections, options);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		ApplyLimits(result, options);		PublishResult(result, roi, image, options, runTime);
	}

	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"目标跟踪缺少输入端口 InputImage（检查 IMVSTargetTrackModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"目标跟踪缺少输入端口 InputImage/InImage（检查 IMVSTargetTrackModu.xml 声明）");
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
					$"目标跟踪未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"目标跟踪未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	/// <summary>目标跟踪只消费图像尺寸与计数线位置，原厂算法输入为灰度图；非 Mono8 显式拒绝。</summary>
	private static void EnsureMono8(ImageData image)
	{
		if (image.PixelFormat.BitsPerPixel != 8 || image.ImageBuffer.Length != image.Width * image.Height)
		{
			throw new NotSupportedException(
				$"目标跟踪当前只支持 MONO8 输入，实际像素格式={image.PixelFormat}（协议值 {image.DetailedPixelFormat}）");
		}
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	/// <summary>InputROI 继承通道：框架把组合叶子平铺为输入名（同 RectFindModule.ReadRoiBox 口径）。</summary>
	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	private bool TryReadInputDouble(string portName, out double value)
	{
		SevIO io = Inputs[portName];
		if (io == null)
		{
			SevIO root = Inputs["InputROI"];
			io = root?.Children["ROI CenterPoint"]?.Children[portName] ?? root?.Children[portName];
		}
		object raw = io?.GetValue(ExecuteCount, 0);
		if (raw == null)
		{
			value = 0d;
			return false;
		}
		value = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
		return true;
	}

	private TargetTrackBox ReadRoiBox(int imageWidth, int imageHeight)
	{
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			// 原生 FUN_18001c710 对 5 个键逐个 VM_M_GetFloat；全部命中才用继承 ROI，缺失时回退参数页 ROI
			// （0x18001c710.c:205-210：五键均返回 3 = 名称无效 → *param_4=1，走参数 ROI）。
			if (TryReadInputDouble("roicenterx", out double centerX)
				&& TryReadInputDouble("roicentery", out double centerY)
				&& TryReadInputDouble("roiwidth", out double width)
				&& TryReadInputDouble("roiheight", out double height))
			{
				double angle = TryReadInputDouble("roiangle", out double inheritedAngle) ? inheritedAngle : 0d;
				EnsureZeroAngle(angle);
				if (width > 0 && height > 0)
				{
					return new TargetTrackBox(centerX, centerY, width, height, angle);
				}
			}
		}

		if (TryGetBinaryParam("RoiType", out byte[] data) && data != null && data.Length >= 2)
		{
			if (data[0] == (byte)RoiType.ROI_TYPE_IMAGE)
			{
				return FullImageBox(imageWidth, imageHeight);
			}
			if (data[0] == (byte)RoiType.ROI_TYPE_BOX && data.Length >= Marshal.SizeOf(typeof(RoiBox)))
			{
				RoiBox box = SevRoiCodec.ToStructure<RoiBox>(data);
				TargetTrackBox roi = new TargetTrackBox(
					box.fCenterX * imageWidth,
					box.fCenterY * imageHeight,
					box.fWidth * imageWidth,
					box.fHeight * imageHeight,
					box.fAngle);
				EnsureZeroAngle(roi.AngleDeg);
				return roi;
			}
			throw new InvalidOperationException(
				$"目标跟踪检测区只支持整幅图或 0 度矩形，实际 ROI 类型 {data[0]}（检查 RoiType）");
		}

		return FullImageBox(imageWidth, imageHeight);
	}

	private static void EnsureZeroAngle(double angle)
	{
		if (Math.Abs(angle) > 1e-6)
		{
			// CTrackInitInput.TrackRect setter：Angle != 0 直接抛 MVD_E_SUPPORT（CTrackTool.cs:41-44）。
			throw new NotSupportedException($"目标跟踪检测区只支持 0 度矩形，实际角度={angle}");
		}
	}

	private static TargetTrackBox FullImageBox(int imageWidth, int imageHeight)
	{
		return new TargetTrackBox(imageWidth / 2d, imageHeight / 2d, imageWidth, imageHeight, 0d);
	}

	/// <summary>InputBOX 是 IsArray 的 ROIBOX：中心点 2 叶 + 宽/高/角 3 叶，逐目标按下标对齐。</summary>
	private List<TargetTrackDetection> ReadDetections()
	{
		SevIO port = Inputs["InputBOX"];
		if (port == null)
		{
			return new List<TargetTrackDetection>();
		}
		SevIO centerX = port.Children["ROI CenterPoint"]?.Children["BoxCenterx"];
		SevIO centerY = port.Children["ROI CenterPoint"]?.Children["BoxCentery"];
		SevIO width = port.Children["BoxWidth"];
		SevIO height = port.Children["BoxHeight"];
		SevIO angle = port.Children["BoxAngle"];
		if (centerX == null || centerY == null || width == null || height == null || angle == null)
		{
			throw new InvalidOperationException(
				"目标跟踪输入 InputBOX 缺少叶子（BoxCenterx/BoxCentery/BoxWidth/BoxHeight/BoxAngle），检查声明包");
		}

		int count = centerX.GetCurValueCount();
		if (count <= 0)
		{
			if (port.RelateIO == null)
			{
				return new List<TargetTrackDetection>();
			}
			object single = centerX.GetValue(ExecuteCount, 0);
			count = single == null ? 0 : 1;
		}

		List<TargetTrackDetection> detections = new List<TargetTrackDetection>(count);
		for (int i = 0; i < count; i++)
		{
			detections.Add(new TargetTrackDetection(
				ReadLeafDouble(centerX, i, "BoxCenterx"),
				ReadLeafDouble(centerY, i, "BoxCentery"),
				ReadLeafDouble(width, i, "BoxWidth"),
				ReadLeafDouble(height, i, "BoxHeight"),
				ReadLeafDouble(angle, i, "BoxAngle")));
		}
		return detections;
	}

	private double ReadLeafDouble(SevIO leaf, int index, string name)
	{
		object value = leaf.GetValue(ExecuteCount, index);
		if (value == null)
		{
			throw new InvalidOperationException($"目标跟踪输入 {name} 第 {index} 个数据在本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private TargetTrackOptions ReadOptions(TargetTrackBox roi)
	{
		return new TargetTrackOptions
		{
			SpeedX = Clamp(ParseDouble("TrackSpeedX", 1d), 0.01, 2d),
			SpeedY = Clamp(ParseDouble("TrackSpeedY", 1d), 0.01, 2d),
			FrameNum = ParseInt("FrameNum", 0),
			TrackOverlap = ParseInt("TrackOverlap", 30),
			RoiCenterX = roi.CenterX,
			RoiCenterY = roi.CenterY,
			RoiWidth = roi.Width,
			RoiHeight = roi.Height,
			RoiAngleDeg = roi.AngleDeg,
			CountNumLimitEnable = ParseBool("CountNumLimitEnable", false),
			CountNumLimitLow = ParseInt("CountNumLimitLow", 0),
			CountNumLimitHigh = ParseInt("CountNumLimitHigh", 99999),
			ObjNumLimitEnable = ParseBool("ObjNumLimitEnable", false),
			ObjNumLimitLow = ParseInt("ObjNumLimitLow", 0),
			ObjNumLimitHigh = ParseInt("ObjNumLimitHigh", 99999),
			SingleCountLimitEnable = ParseBool("SingleCountLimitEnable", false),
			SingleCountLimitLow = ParseInt("SingleCountLimitLow", 0),
			SingleCountLimitHigh = ParseInt("SingleCountLimitHigh", 99999)
		};
	}

	/// <summary>原生 CTrackTool.Run 在 InitInput.IsChanged 时重走 INIT（CTrackTool.cs:207-243）；参数变化按同一语义重置轨迹。</summary>
	private void ResetIfTrackingParametersChanged(TargetTrackOptions options)
	{
		string signature = string.Join("|",
			options.RoiCenterX.ToString("R", CultureInfo.InvariantCulture),
			options.RoiCenterY.ToString("R", CultureInfo.InvariantCulture),
			options.RoiWidth.ToString("R", CultureInfo.InvariantCulture),
			options.RoiHeight.ToString("R", CultureInfo.InvariantCulture),
			options.RoiAngleDeg.ToString("R", CultureInfo.InvariantCulture),
			options.SpeedX.ToString("R", CultureInfo.InvariantCulture),
			options.SpeedY.ToString("R", CultureInfo.InvariantCulture),
			options.FrameNum.ToString(CultureInfo.InvariantCulture),
			options.TrackOverlap.ToString(CultureInfo.InvariantCulture));
		if (_lastSignature != null && _lastSignature != signature)
		{
			_machine.Reset();
		}
		_lastSignature = signature;
	}

	/// <summary>
	/// 三组限值判定：原生 LimitJudge 对「计数总数 / 目标数 / 单帧计数」各查一次区间，
	/// 启用且值越界（&lt;Low 或 &gt;High）则 ModuStatus=0（IMVSTargetTrackModu/0x18001f090.c:18-34，
	/// 区间函数 0x180019ee0.c:1-9），全部通过时 1。
	/// </summary>
	private static void ApplyLimits(TargetTrackStepResult result, TargetTrackOptions options)
	{
		TargetTrackLimits.Apply(result, options);
	}

	private void PublishResult(TargetTrackStepResult result, TargetTrackBox roi, ImageData image, TargetTrackOptions options, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		PublishOutputValue(RequireOutput("ModuStatus"), new object[] { result.Status });
		ReportedResultOk = result.Status == 1;

		PublishOutputValue(RequireOutput("ObjNumOut"), new object[] { result.ObjNumOut });
		PublishOutputValue(RequireOutput("CountTotalNum"), new object[] { result.CountTotalNum });
		PublishOutputValue(RequireOutput("SingleNum"), new object[] { result.SingleNum });

		List<object> pointX = new List<object>();
		List<object> pointY = new List<object>();
		foreach (TargetTrackObject item in result.Objects)
		{
			foreach (TargetTrackPoint corner in item.Corners)
			{
				pointX.Add((int)corner.X);
				pointY.Add((int)corner.Y);
			}
		}
		SevIO contour = RequireOutput("Polyon Contour Point");
		PublishOutputValue(contour.Children["EdgePointX"], pointX.ToArray());
		PublishOutputValue(contour.Children["EdgePointY"], pointY.ToArray());
		PublishOutputValue(RequireOutput("EdgePointNum"), result.Objects.ConvertAll(item => (object)item.Corners.Length).ToArray());

		SevIO idPosition = RequireOutput("Obj Id Position");
		PublishOutputValue(idPosition.Children["ObjIdPointX"], result.Objects.ConvertAll(item => (object)(int)item.CenterX).ToArray());
		PublishOutputValue(idPosition.Children["ObjIdPointY"], result.Objects.ConvertAll(item => (object)(int)item.CenterY).ToArray());
		PublishOutputValue(RequireOutput("ObjId"), result.Objects.ConvertAll(item => (object)item.Id).ToArray());

		SevIO trackRect = RequireOutput("TrackRect");
		PublishOutputValue(trackRect.Children["TrackRectPoint"].Children["TrackRectCenterX"], new object[] { (float)roi.CenterX });
		PublishOutputValue(trackRect.Children["TrackRectPoint"].Children["TrackRectCenterY"], new object[] { (float)roi.CenterY });
		PublishOutputValue(trackRect.Children["TrackRectWidth"], new object[] { (float)roi.Width });
		PublishOutputValue(trackRect.Children["TrackRectHeight"], new object[] { (float)roi.Height });
		PublishOutputValue(trackRect.Children["TrackRectAngle"], new object[] { (float)roi.AngleDeg });

		PublishOutputValue(RequireOutput("TrackSpeedX"), new object[] { (float)options.SpeedX });
		PublishOutputValue(RequireOutput("TrackSpeedY"), new object[] { (float)options.SpeedY });

		// 检测线：原厂 ProcessOutput 固定输出「ROI 中心 Y 的水平线」，起点 X=0.5、终点 X=图宽-0.5，
		// 与计数轴无关（IMVSTargetTrackModu/0x18001f690.c:140-153）。
		SevIO line = RequireOutput("Track Line");
		PublishOutputValue(line.Children["TrackLineStartPoint"].Children["TrackLineStartPointX"], new object[] { 0.5f });
		PublishOutputValue(line.Children["TrackLineStartPoint"].Children["TrackLineStartPointY"], new object[] { (float)roi.CenterY });
		PublishOutputValue(line.Children["TrackLineEndPoint"].Children["TrackLineEndPointX"], new object[] { (float)(image.Width - 0.5d) });
		PublishOutputValue(line.Children["TrackLineEndPoint"].Children["TrackLineEndPointY"], new object[] { (float)roi.CenterY });
		PublishOutputValue(RequireOutput("LineAngle"), new object[] { 0f });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"目标跟踪缺少输出端口 {portName}（检查 IMVSTargetTrackModu.xml 声明）");
	}

	private int ParseInt(string key, int fallback)
	{
		return TryGetParam(key, out string text) && int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
			? value
			: fallback;
	}

	private double ParseDouble(string key, double fallback)
	{
		return TryGetParam(key, out string text) && double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
			? value
			: fallback;
	}

	private bool ParseBool(string key, bool fallback)
	{
		if (!TryGetParam(key, out string text))
		{
			return fallback;
		}
		return bool.TryParse(text.Trim(), out bool value) ? value : fallback;
	}

	private static double Clamp(double value, double min, double max)
	{
		return value < min ? min : value > max ? max : value;
	}
}

internal readonly struct TargetTrackBox
{
	public TargetTrackBox(double centerX, double centerY, double width, double height, double angleDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDeg = angleDeg;
	}

	public double CenterX { get; }
	public double CenterY { get; }
	public double Width { get; }
	public double Height { get; }
	public double AngleDeg { get; }
}
