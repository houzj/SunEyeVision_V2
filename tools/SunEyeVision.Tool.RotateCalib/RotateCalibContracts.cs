using System;

namespace SunEyeVision.Tool.RotateCalib;

/// <summary>结果契约：旋转标定模块（原厂 Calibration/RotateCalibModu）。</summary>
/// <summary>本代码层已完成度标记：声明/工厂 ABI 已照搬，数值解待真机验证。</summary>
public enum RotateCalibSolveState
{
	DeclarationOnly = 0,
	NeedsRealMachine = 1,
}

/// <summary>
/// 结果对象：字段逐字对应原厂 *Results / I*Info 的 getter 名（见 IVm*.h）。
/// 数值字段在真机标定前不予伪造，默认 0；状态见 <see cref="SolveState"/>。
/// </summary>
public sealed class RotateCalibOutcome
{
	public RotateCalibSolveState SolveState { get; set; } = RotateCalibSolveState.NeedsRealMachine;

	/// <summary>原厂 ModuStatus/GetModuStatus。</summary>
	public int ModuStatus { get; set; }

	/// <summary>原厂 GetAlgRunTime / ModuRunTime（毫秒）。</summary>
	public double ModuRunTimeMs { get; set; }
	/// <summary>GetRemainCount</summary>
	public int RemainCount { get; set; }

	/// <summary>GetRotAxisPoint.X</summary>
	public float RotAxisPointX { get; set; }

	/// <summary>GetRotAxisPoint.Y</summary>
	public float RotAxisPointY { get; set; }

	/// <summary>GetRotPhysicalPoint.X</summary>
	public float RotPhysicalPointX { get; set; }

	/// <summary>GetRotPhysicalPoint.Y</summary>
	public float RotPhysicalPointY { get; set; }

	/// <summary>GetRotError</summary>
	public float RotError { get; set; }

	/// <summary>GetRotWorldError</summary>
	public float RotWorldError { get; set; }

	/// <summary>为何数值解未在代码层给出（铁律：不自研糊过去）。</summary>
	public string DeferReason { get; set; }
}

/// <summary>
/// 到达数值解时抛出：按用户「拿不到原厂算法体如实标待补证并停手、不自研」铁律，
/// 显式中断而不是用近似/简化算法伪造标定矩阵。
/// </summary>
public sealed class RotateCalibRealMachineException : NotSupportedException
{
	public RotateCalibRealMachineException(string message) : base(message) { }
}
