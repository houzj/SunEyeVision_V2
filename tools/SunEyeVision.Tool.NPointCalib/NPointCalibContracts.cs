using System;

namespace SunEyeVision.Tool.NPointCalib;

/// <summary>结果契约：N点标定模块（原厂 Calibration/IMVSNPointCalibModu）。</summary>
	/// <summary>逐字照搬 IVmNPointCalib.h:24-32。</summary>
	public enum CalibPointGetEnum
	{
		/// <summary>触发采集 IVmNPointCalib.h:27</summary>
		TriggerAcquisition = 0x0,
		/// <summary>手工输入 :30</summary>
		ManualInput = 0x1
	}

	/// <summary>逐字照搬 IVmNPointCalib.h:46-58。</summary>
	public enum CameraModeEnum
	{
		/// <summary>相机静态上 IVmNPointCalib.h:49</summary>
		CameraStaticUp = 0x1,
		/// <summary>相机静态下 :52</summary>
		CameraStaticDown = 0x2,
		/// <summary>相机移动 :55</summary>
		CameraMove = 0x3
	}

	/// <summary>逐字照搬 IVmNPointCalib.h:74-88。</summary>
	public enum WeightFunEnum
	{
		/// <summary>最小二乘 :77</summary>
		LeastSqure = 0x1,
		/// <summary>Huber :80</summary>
		Huber = 0x2,
		/// <summary>Tukey :83</summary>
		Tukey = 0x3,
		/// <summary>Ransac :86</summary>
		Ransac = 0x4
	}

/// <summary>本代码层已完成度标记：声明/工厂 ABI 已照搬，数值解待真机验证。</summary>
public enum NPointCalibSolveState
{
	DeclarationOnly = 0,
	NeedsRealMachine = 1,
}

/// <summary>
/// 结果对象：字段逐字对应原厂 *Results / I*Info 的 getter 名（见 IVm*.h）。
/// 数值字段在真机标定前不予伪造，默认 0；状态见 <see cref="SolveState"/>。
/// </summary>
public sealed class NPointCalibOutcome
{
	public NPointCalibSolveState SolveState { get; set; } = NPointCalibSolveState.NeedsRealMachine;

	/// <summary>原厂 ModuStatus/GetModuStatus。</summary>
	public int ModuStatus { get; set; }

	/// <summary>原厂 GetAlgRunTime / ModuRunTime（毫秒）。</summary>
	public double ModuRunTimeMs { get; set; }
	/// <summary>GetHomoEstStatus</summary>
	public int HomoEstStatus { get; set; }

	/// <summary>GetOffsetError</summary>
	public float OffsetError { get; set; }

	/// <summary>GetHomoMatrix(9)</summary>
	public float[] HomoMatrix { get; set; }

	/// <summary>GetRotCenterImageCoord.X</summary>
	public float RotCenterImageX { get; set; }

	/// <summary>GetRotCenterImageCoord.Y</summary>
	public float RotCenterImageY { get; set; }

	/// <summary>GetRotCenterWorldCoord.X</summary>
	public float RotCenterWorldX { get; set; }

	/// <summary>GetRotCenterWorldCoord.Y</summary>
	public float RotCenterWorldY { get; set; }

	/// <summary>GetScale</summary>
	public float Scale { get; set; }

	/// <summary>GetOffsetX</summary>
	public float OffsetX { get; set; }

	/// <summary>GetOffsetY</summary>
	public float OffsetY { get; set; }

	/// <summary>GetRotate</summary>
	public float Rotate { get; set; }

	/// <summary>GetAspect</summary>
	public float Aspect { get; set; }

	/// <summary>GetSkew</summary>
	public float Skew { get; set; }

	/// <summary>GetPixelPrecision</summary>
	public float PixelPrecision { get; set; }

	/// <summary>为何数值解未在代码层给出（铁律：不自研糊过去）。</summary>
	public string DeferReason { get; set; }
}

/// <summary>
/// 到达数值解时抛出：按用户「拿不到原厂算法体如实标待补证并停手、不自研」铁律，
/// 显式中断而不是用近似/简化算法伪造标定矩阵。
/// </summary>
public sealed class NPointCalibRealMachineException : NotSupportedException
{
	public NPointCalibRealMachineException(string message) : base(message) { }
}
