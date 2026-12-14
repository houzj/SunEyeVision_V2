using System;

namespace SunEyeVision.Tool.ImageCalib;

/// <summary>结果契约：透视畸变标定模块（原厂 Calibration/IMVSImageCalibModu）。</summary>
	/// <summary>逐字照搬 IVmImageCalib.h:24-36。</summary>
	public enum CorrectModelEnum
	{
		/// <summary>线性 IVmImageCalib.h:27</summary>
		CorrectModelLinear = 0x1,
		/// <summary>径向 :30</summary>
		CorrectModelRadial = 0x2,
		/// <summary>透视径向 :33</summary>
		CorrectModelPersRadial = 0x3
	}

	/// <summary>逐字照搬 IVmImageCalib.h:38-57。</summary>
	public enum CalibBoardTypeEnum
	{
		/// <summary>棋盘格 :41</summary>
		TypeChecker = 0x1,
		/// <summary>圆 :44</summary>
		TypeCircle = 0x2,
		/// <summary>海康I型 :47</summary>
		TypeHKI = 0x7,
		/// <summary>海康II型 :50</summary>
		TypeHKII = 0x6,
		/// <summary>海康扩展I :53</summary>
		TypeHKIV2 = 0x9,
		/// <summary>海康扩展II :56</summary>
		TypeHKIIV2 = 0x8
	}

	/// <summary>逐字照搬 IVmImageCalib.h:108-118。</summary>
	public enum CalibBoardWeightFunEnum
	{
		/// <summary>最小二乘 :111</summary>
		LeastSqure = 0x1,
		/// <summary>Huber :114</summary>
		Huber = 0x2,
		/// <summary>Tukey :117</summary>
		Tukey = 0x3
	}

/// <summary>本代码层已完成度标记：声明/工厂 ABI 已照搬，数值解待真机验证。</summary>
public enum ImageCalibSolveState
{
	DeclarationOnly = 0,
	NeedsRealMachine = 1,
}

/// <summary>
/// 结果对象：字段逐字对应原厂 *Results / I*Info 的 getter 名（见 IVm*.h）。
/// 数值字段在真机标定前不予伪造，默认 0；状态见 <see cref="SolveState"/>。
/// </summary>
public sealed class ImageCalibOutcome
{
	public ImageCalibSolveState SolveState { get; set; } = ImageCalibSolveState.NeedsRealMachine;

	/// <summary>原厂 ModuStatus/GetModuStatus。</summary>
	public int ModuStatus { get; set; }

	/// <summary>原厂 GetAlgRunTime / ModuRunTime（毫秒）。</summary>
	public double ModuRunTimeMs { get; set; }
	/// <summary>ImageCalibCpp.h:51 GetPerspectiveCenterPoint.X</summary>
	public float PerspectiveCenterX { get; set; }

	/// <summary>ImageCalibCpp.h:51 GetPerspectiveCenterPoint.Y</summary>
	public float PerspectiveCenterY { get; set; }

	/// <summary>IVmImageCalib.h:345 GetCalibPointError</summary>
	public float CalibPointError { get; set; }

	/// <summary>IVmImageCalib.h:350 GetEvaluationError</summary>
	public float EvaluationError { get; set; }

	/// <summary>GetEstimationError</summary>
	public float EstimationError { get; set; }

	/// <summary>GetScale</summary>
	public float Scale { get; set; }

	/// <summary>为何数值解未在代码层给出（铁律：不自研糊过去）。</summary>
	public string DeferReason { get; set; }
}

/// <summary>
/// 到达数值解时抛出：按用户「拿不到原厂算法体如实标待补证并停手、不自研」铁律，
/// 显式中断而不是用近似/简化算法伪造标定矩阵。
/// </summary>
public sealed class ImageCalibRealMachineException : NotSupportedException
{
	public ImageCalibRealMachineException(string message) : base(message) { }
}
