using System;
using System.Globalization;
using System.Runtime.InteropServices;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.PolarUnwarp;

/// <summary>
/// 圆环展开模块（原厂 ImageProcessing/IMVSPolarUnwarpModu）。
///
/// 端口与参数声明沿用原厂包（IMVSPolarUnwarpModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入图像 + 扇环 ROI → 极坐标展开为矩形 → 输出图像 + 检测区域 + 检测圆弧。
/// 参数键与原生模块一致：Interpolation / AngleDirType / RadiusDirType（IMVSPolarUnwarpModuAlgorithm.xml）。
/// 未迁移输入（位置修正）连接即报错；未绘制扇环 ROI 或 ROI 类型不符时明确报错，不静默展开。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class PolarUnwarpModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	private const byte RoiTypeAnnulus = 3;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public PolarUnwarpModule(object param)
		: base(param, "IMVSPolarUnwarpModu")
	{
	}

	/// <summary>
	/// 创建默认 ROI 参数：参数页「形状」读 <c>RoiType</c> 二进制，参数不存在时 ROISelecter 读失败
	/// 并置 GetParamErro，界面上就是黄框（ROISelecter.cs:1393-1414 → ItemCheckConverter.cs:17）。
	/// 本模块 FullScreenEnable=False（IMVSPolarUnwarpModuAlgorithmTab.xml），不能写全屏头 [1][0]；
	/// 按包内 IMVSPolarUnwarpModuAlgorithm.xml 的 RoiType 默认值
	/// "0 SectorRing2 1 0.5 0.5 0.1 0.3 0.0 0.0" 写一条扇环条目（ROIType 线值只有 3=SectorRing，
	/// SectorRing2 是界面变体，顺时针标志不在条目字节里）。
	/// 仅当参数不存在时写，重开方案不覆盖用户已画的 ROI。
	/// </summary>
	protected override void OnModuleCreated()
	{
		CModuleParamBase param = new CModuleParamBase(ID);
		RoiManager roi = new RoiManager(param, "RoiType", "SectorRing OverSector");
		if (roi.TryReadRoiBinary() == null)
		{
			WriteBinaryParam(param, "RoiType", SevRoiCodec.BuildEntry(new RoiAnnulus
			{
				bRoiType = (byte)RoiType.ROI_TYPE_ANNULUS,
				bVersion = 0,
				stCenterPoint = new RoiPoint { fX = 0.5f, fY = 0.5f },
				fInnerRadius = 0.1f,
				fOuterRadius = 0.3f,
				fStartAngle = 0f,
				fEndAngle = 0f,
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

		ImageData image = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("圆环展开未取到输入图像（InputImage.InImage）");
		}

		PolarOptions options = new PolarOptions
		{
			Interpolation = ReadInt("Interpolation"),
			AngleDirType = ReadInt("AngleDirType"),
			RadiusDirType = ReadInt("RadiusDirType")
		};
		ReadAnnulusRoi(image, options);

		ImageData output = PolarUnwarpAlgorithm.Run(image, options);

		PublishImage(output);
		PublishDetectRoi(options);
		PublishDetectAnnulus(options);
	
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



	/// <summary>
	/// 读扇环 ROI。二进制口径见 RoiAnnulus / RoiManager.SetDrawRoi：
	/// 中心与内/外半径按图宽（中心 Y 按图高）归一化，角度为度。
	/// SectorRing 的 fEndAngle 是终点角度；OverSector（bVersion==1）的 fEndAngle 是角度范围；
	/// 起点与终点相等表示整圆（ROISectorRing.GetIROI）。
	/// </summary>
	private void ReadAnnulusRoi(ImageData image, PolarOptions options)
	{
		if (!TryGetBinaryParam("RoiType", out byte[] data) || data == null || data.Length == 0)
		{
			throw new InvalidOperationException("圆环展开未取到扇环 ROI（参数 RoiType），请在参数页绘制扇环 ROI");
		}
		// 参数页写回的是 ROI 条目流（可含多条）：按类型取扇环，不能只解码首条。
		RoiAnnulus roi = default;
		bool found = false;
		foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
		{
			if (entry[0] == RoiTypeAnnulus)
			{
				roi = SevRoiCodec.ToStructure<RoiAnnulus>(entry);
				found = true;
				break;
			}
		}
		if (!found)
		{
			throw new NotSupportedException("圆环展开 ROI 类型不受支持（该模块只接受扇环 ROI）");
		}
		options.CenterX = roi.stCenterPoint.fX * image.Width;
		options.CenterY = roi.stCenterPoint.fY * image.Height;
		options.InnerRadius = roi.fInnerRadius * image.Width;
		options.OuterRadius = roi.fOuterRadius * image.Width;
		options.StartAngleDeg = roi.fStartAngle;
		double extend = roi.bVersion == 1
			? Math.Abs(roi.fEndAngle)
			: roi.fEndAngle - roi.fStartAngle;
		options.AngleExtendDeg = Math.Abs(extend) < 1e-4 ? 360.0 : extend;
	}

	private void PublishImage(ImageData image)
	{
		SevIO port = Outputs["OutputImage"];
		if (port == null)
		{
			throw new InvalidOperationException("圆环展开缺少输出端口 OutputImage");
		}
		PublishOutputValue(port.Children["OutImage"], new object[] { image });
		PublishOutputValue(port.Children["OutImageWidth"], new object[] { image.Width });
		PublishOutputValue(port.Children["OutImageHeight"], new object[] { image.Height });
		PublishOutputValue(port.Children["OutImagePixelFormat"], new object[] { Mono8PixelFormat });
	}

	private void PublishDetectRoi(PolarOptions options)
	{
		SevIO port = Outputs["ROI"];
		if (port == null)
		{
			throw new InvalidOperationException("圆环展开缺少输出端口 ROI");
		}
		PublishOutputValue(port.Children["DetectCenterX"], new object[] { (float)options.CenterX });
		PublishOutputValue(port.Children["DetectCenterY"], new object[] { (float)options.CenterY });
		PublishOutputValue(port.Children["DetectWidth"], new object[] { (float)(2 * options.OuterRadius) });
		PublishOutputValue(port.Children["DetectHeight"], new object[] { (float)(2 * options.OuterRadius) });
		PublishOutputValue(port.Children["DetectAngle"], new object[] { 0f });
	}

	private void PublishDetectAnnulus(PolarOptions options)
	{
		SevIO port = Outputs["DetectAnnulus"];
		if (port == null)
		{
			throw new InvalidOperationException("圆环展开缺少输出端口 DetectAnnulus");
		}
		PublishOutputValue(port.Children["DetectAnnulusCenterX"], new object[] { (float)options.CenterX });
		PublishOutputValue(port.Children["DetectAnnulusCenterY"], new object[] { (float)options.CenterY });
		PublishOutputValue(port.Children["DetectAnnulusInnerRadius"], new object[] { (float)options.InnerRadius });
		PublishOutputValue(port.Children["DetectAnnulusOuterRadius"], new object[] { (float)options.OuterRadius });
		PublishOutputValue(port.Children["DetectAnnulusStartAngle"], new object[] { (float)options.StartAngleDeg });
		PublishOutputValue(port.Children["DetectAnnulusAngleExtend"], new object[] { (float)options.AngleExtendDeg });
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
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
			throw new InvalidOperationException($"圆环展开缺少参数 {key}（检查 IMVSPolarUnwarpModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}
