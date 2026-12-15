using System;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;
using PlatformRoiBox = SunEyeVision.PlatformSDKCS.RoiBox;

namespace SunEyeVision.Tool.EdgePairPosTrendAnaly;

/// <summary>
/// 边缘对位置趋势分析模块（原厂 DefectDetection/IMVSEdgePairPosTrendAnalyModu）。
///
/// 端口与参数声明沿用原厂包（IMVSEdgePairPosTrendAnalyModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：灰度图 + 矩形 ROI（可旋转）→ 按方向分布卡尺取边缘对 → 按边缘类型选对 → 边缘对距离统计
/// （全点集与距离阈值目标点集各自最小/最大/平均）→ 输出最小/最大距离点对、边缘中点与逐卡尺状态。
/// 参数键与原生模块一致：FindMode / Edge0Polarity / Edge1Polarity / HalfKernelSize / EdgeStrength /
/// IdeaWid / CaliperCount / DetechOrient / ProjectionLength / DistLow / DistHighIsAutoEnable /
/// DistHigh / MidPointEnable。
/// 距离高阈值「自适应」公式未取证，开启时显式抛 NotSupportedException，不猜公式。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class EdgePairPosTrendAnalyModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public EdgePairPosTrendAnalyModule(object param)
		: base(param, "IMVSEdgePairPosTrendAnalyModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c> 的二进制，参数不存在时 ROISelecter 读失败并置
	/// GetParamErro，界面上就是黄框（ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=False（AlgorithmTab），且包内未声明 RoiType 默认值；
	/// 按同选择器（Box）工具 LineEdgeInsp 的已取证默认口径写全幅 Box（中心 0.5/0.5、宽高 1/1、角度 0）。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "Box");
		if (roi.TryReadRoiBinary() == null)
		{
			WriteBinaryParam(param, "RoiType", SevRoiCodec.BuildEntry(new PlatformRoiBox
			{
				bRoiType = (byte)RoiType.ROI_TYPE_BOX,
				bVersion = 0,
				fCenterX = 0.5f,
				fCenterY = 0.5f,
				fWidth = 1f,
				fHeight = 1f,
				fAngle = 0f,
			}));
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
			throw new InvalidOperationException("边缘对位置趋势分析未取到输入图像（InputImage.InImage）");
		}
		if (image.PixelFormat.BitsPerPixel != 8 || image.ImageBuffer.Length != image.Width * image.Height)
		{
			throw new NotSupportedException(
				$"边缘对位置趋势分析当前仅支持 MONO8 图像，输入像素格式={image.PixelFormat}（协议值 {image.DetailedPixelFormat}）。");
		}

		RoiRectPixels roi = ReadRoi(image.Width, image.Height);
		EdgePairPosTrendOptions options = new EdgePairPosTrendOptions
		{
			FindMode = ReadInt("FindMode"),
			Edge0Polarity = ReadInt("Edge0Polarity"),
			Edge1Polarity = ReadInt("Edge1Polarity"),
			HalfKernelSize = ReadInt("HalfKernelSize"),
			EdgeStrength = ReadInt("EdgeStrength"),
			IdeaWid = ReadInt("IdeaWid"),
			CaliperCount = ReadInt("CaliperCount"),
			DetechOrient = ReadInt("DetechOrient"),
			ProjectionLength = ReadInt("ProjectionLength"),
			DistLow = ReadInt("DistLow"),
			DistHighIsAutoEnable = ReadBool("DistHighIsAutoEnable"),
			DistHigh = ReadInt("DistHigh"),
			MidPointEnable = ReadBool("MidPointEnable")
		};
		if (options.DistHighIsAutoEnable)
		{
			throw new NotSupportedException(
				"边缘对位置趋势分析的距离高阈值「自适应」尚未迁移（DistHighIsAutoEnable=True 的原厂计算方式未取证）：请关闭高阈值使能并填写距离高阈值。");
		}

		EdgePairPosTrendOutcome outcome = EdgePairPosTrendAnalyAlgorithm.Run(image, roi, options);
		Publish(outcome, roi);
	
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



	private void EnsureUnsupportedInputsAbsent()
	{
	}

	/// <summary>检测区域：ROI 输入端口（像素坐标）优先，其次参数页绘制（归一化 → 像素）。</summary>
	private RoiRectPixels ReadRoi(int imageWidth, int imageHeight)
	{
		if (IsConnected("roicenterx") || IsConnected("roiwidth") || IsConnected("roiheight"))
		{
			double centerX = ReadInputDouble("roicenterx");
			double centerY = ReadInputDouble("roicentery");
			double width = ReadInputDouble("roiwidth");
			double height = ReadInputDouble("roiheight");
			double angle = IsConnected("roiangle") ? ReadInputDouble("roiangle") : 0d;
			if (width > 0 && height > 0)
			{
				return new RoiRectPixels(centerX, centerY, width, height, angle);
			}
		}

		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length == 0)
		{
			throw new InvalidOperationException(
				"边缘对位置趋势分析未取到检测区域：未连接 ROI 输入，也没有参数页 ROI（RoiType）二进制");
		}
		foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
		{
			if (entry[0] == (byte)RoiType.ROI_TYPE_BOX)
			{
				PlatformRoiBox box = SevRoiCodec.ToStructure<PlatformRoiBox>(entry);
				return new RoiRectPixels(box.fCenterX * imageWidth, box.fCenterY * imageHeight,
					box.fWidth * imageWidth, box.fHeight * imageHeight, box.fAngle);
			}
		}
		throw new InvalidOperationException(
			$"边缘对位置趋势分析参数页 ROI 类型不受支持：仅支持矩形 ROI（RoiType={data[0]}）");
	}

	private void Publish(EdgePairPosTrendOutcome outcome, RoiRectPixels roi)
	{
		SevIO edge0Port = Require("RunParam_EdgePoint0");
		PublishOutputValue(edge0Port.Children["CaliperEdge0PointX"], ToObjects(outcome.EdgePoints0, point => point.X));
		PublishOutputValue(edge0Port.Children["CaliperEdge0PointY"], ToObjects(outcome.EdgePoints0, point => point.Y));
		SevIO edge1Port = Require("RunParam_EdgePoint1");
		PublishOutputValue(edge1Port.Children["CaliperEdge1PointX"], ToObjects(outcome.EdgePoints1, point => point.X));
		PublishOutputValue(edge1Port.Children["CaliperEdge1PointY"], ToObjects(outcome.EdgePoints1, point => point.Y));
		SevIO middlePort = Require("EdgeMiddlePoint");
		PublishOutputValue(middlePort.Children["EdgeMiddlePointX"], ToObjects(outcome.MiddlePoints, point => point.X));
		PublishOutputValue(middlePort.Children["EdgeMiddlePointY"], ToObjects(outcome.MiddlePoints, point => point.Y));
		PublishOutputValue(Require("EdgeMiddlePointStatus"), ToObjects(outcome.MiddleStatus));
		PublishOutputValue(Require("Edge_Score"), ToObjects(outcome.Scores));
		PublishOutputValue(Require("Edge0_Polarity"), ToObjects(outcome.Polarities0));
		PublishOutputValue(Require("Edge1_Polarity"), ToObjects(outcome.Polarities1));
		PublishOutputValue(Require("EdgeDist"), ToObjects(outcome.Distances));
		PublishOutputValue(Require("Edge_Point_Search_Status"), ToObjects(outcome.SearchStatus));

		PublishOutputValue(Require("EdgePairNum"), new object[] { outcome.EdgePairNum });
		PublishOutputValue(Require("EdgePairPosDetectCount"), new object[] { outcome.EdgePairPosDetectCount });
		PublishOutputValue(Require("EdgePairPosMinDistance"), new object[] { outcome.EdgePairPosMinDistance });
		PublishOutputValue(Require("EdgePairPosMaxDistance"), new object[] { outcome.EdgePairPosMaxDistance });
		PublishOutputValue(Require("EdgePairPosAverageDistance"), new object[] { outcome.EdgePairPosAverageDistance });
		SevIO minPort = Require("MinDistMatchedLine");
		PublishOutputValue(minPort.Children["MinDistPoint0X"], new object[] { outcome.MinDistPair.Point0.X });
		PublishOutputValue(minPort.Children["MinDistPoint0Y"], new object[] { outcome.MinDistPair.Point0.Y });
		PublishOutputValue(minPort.Children["MinDistPoint1X"], new object[] { outcome.MinDistPair.Point1.X });
		PublishOutputValue(minPort.Children["MinDistPoint1Y"], new object[] { outcome.MinDistPair.Point1.Y });
		SevIO maxPort = Require("MaxDistMatchedLine");
		PublishOutputValue(maxPort.Children["MaxDistPoint0X"], new object[] { outcome.MaxDistPair.Point0.X });
		PublishOutputValue(maxPort.Children["MaxDistPoint0Y"], new object[] { outcome.MaxDistPair.Point0.Y });
		PublishOutputValue(maxPort.Children["MaxDistPoint1X"], new object[] { outcome.MaxDistPair.Point1.X });
		PublishOutputValue(maxPort.Children["MaxDistPoint1Y"], new object[] { outcome.MaxDistPair.Point1.Y });
		PublishOutputValue(Require("SelEdgePairPosCount"), new object[] { outcome.SelEdgePairPosCount });
		PublishOutputValue(Require("SelEdgePairPosMinDistance"), new object[] { outcome.SelEdgePairPosMinDistance });
		PublishOutputValue(Require("SelEdgePairPosMaxDistance"), new object[] { outcome.SelEdgePairPosMaxDistance });
		PublishOutputValue(Require("SelEdgePairPosAverageDistance"), new object[] { outcome.SelEdgePairPosAverageDistance });
		PublishOutputValue(Require("EdgePairPosCaliperCount"), new object[] { outcome.CaliperCount });

		SevIO roiPort = Require("ROI");
		PublishOutputValue(roiPort.Children["DetectCenterX"], new object[] { (float)roi.CenterX });
		PublishOutputValue(roiPort.Children["DetectCenterY"], new object[] { (float)roi.CenterY });
		PublishOutputValue(roiPort.Children["DetectWidth"], new object[] { (float)roi.Width });
		PublishOutputValue(roiPort.Children["DetectHeight"], new object[] { (float)roi.Height });
		PublishOutputValue(roiPort.Children["DetectAngle"], new object[] { (float)roi.AngleDegrees });
	}

	private static object[] ToObjects<T>(System.Collections.Generic.List<T> values)
	{
		object[] result = new object[values.Count];
		for (int index = 0; index < values.Count; index++)
		{
			result[index] = values[index];
		}
		return result;
	}

	private static object[] ToObjects(System.Collections.Generic.List<EdgePoint> points, Func<EdgePoint, float> selector)
	{
		object[] result = new object[points.Count];
		for (int index = 0; index < points.Count; index++)
		{
			result[index] = selector(points[index]);
		}
		return result;
	}

	private SevIO Require(string portName)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"边缘对位置趋势分析缺少输出端口 {portName}（检查 IMVSEdgePairPosTrendAnalyModu.xml 声明）");
		}
		return port;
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
			throw new InvalidOperationException($"边缘对位置趋势分析 ROI 输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private bool ReadBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"边缘对位置趋势分析缺少参数 {key}（检查 IMVSEdgePairPosTrendAnalyModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"边缘对位置趋势分析缺少参数 {key}（检查 IMVSEdgePairPosTrendAnalyModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}
