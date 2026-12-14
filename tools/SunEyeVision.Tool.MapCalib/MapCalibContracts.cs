using System;

namespace SunEyeVision.Tool.MapCalib;

/// <summary>结果契约：映射标定模块（原厂 Calibration/IMVSMapCalibModu）。</summary>
	/// <summary>逐字照搬 IVmMapCalib.h:24-32。</summary>
	public enum InputTypeEnum
	{
		/// <summary>输入图像 IVmMapCalib.h:27</summary>
		InputImage = 0x1,
		/// <summary>输入文件 :30</summary>
		InputFile = 0x2
	}

	/// <summary>逐字照搬 IVmMapCalib.h:35-48。</summary>
	public enum CalibBoardTypeEnum
	{
		/// <summary>海康I型 :38</summary>
		TypeHKI = 0x7,
		/// <summary>海康II型 :41</summary>
		TypeHKII = 0x6,
		/// <summary>海康扩展I :44</summary>
		TypeHKIV2 = 0x9,
		/// <summary>海康扩展II :47</summary>
		TypeHKIIV2 = 0x8
	}

	/// <summary>逐字照搬 IVmMapCalib.h:66-77。</summary>
	public enum WeightFunEnum
	{
		/// <summary>最小二乘 :69</summary>
		LeastSqure = 0x1,
		/// <summary>Huber :72</summary>
		Huber = 0x2,
		/// <summary>Tukey :75</summary>
		Tukey = 0x3
	}

/// <summary>本代码层已完成度标记：声明/工厂 ABI 已照搬，数值解待真机验证。</summary>
public enum MapCalibSolveState
{
	DeclarationOnly = 0,
	NeedsRealMachine = 1,
}

/// <summary>
/// 结果对象：字段逐字对应原厂 *Results / I*Info 的 getter 名（见 IVm*.h）。
/// 数值字段在真机标定前不予伪造，默认 0；状态见 <see cref="SolveState"/>。
/// </summary>
public sealed class MapCalibOutcome
{
	public MapCalibSolveState SolveState { get; set; } = MapCalibSolveState.NeedsRealMachine;

	/// <summary>原厂 ModuStatus/GetModuStatus。</summary>
	public int ModuStatus { get; set; }

	/// <summary>原厂 GetAlgRunTime / ModuRunTime（毫秒）。</summary>
	public double ModuRunTimeMs { get; set; }
	/// <summary>IVmMapCalib.h:395 GetXRatio</summary>
	public float XRatio { get; set; }

	/// <summary>IVmMapCalib.h:400 GetYRatio</summary>
	public float YRatio { get; set; }

	/// <summary>GetMapError</summary>
	public float MapError { get; set; }

	/// <summary>GetSourceImageScale</summary>
	public float SourceImageScale { get; set; }

	/// <summary>GetTargetImageScale</summary>
	public float TargetImageScale { get; set; }

	/// <summary>GetPointNum</summary>
	public int PointNum { get; set; }

	/// <summary>为何数值解未在代码层给出（铁律：不自研糊过去）。</summary>
	public string DeferReason { get; set; }
}

/// <summary>
/// 到达数值解时抛出：按用户「拿不到原厂算法体如实标待补证并停手、不自研」铁律，
/// 显式中断而不是用近似/简化算法伪造标定矩阵。
/// </summary>
public sealed class MapCalibRealMachineException : NotSupportedException
{
	public MapCalibRealMachineException(string message) : base(message) { }
}
