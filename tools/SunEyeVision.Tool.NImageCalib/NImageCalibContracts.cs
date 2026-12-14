using System;

namespace SunEyeVision.Tool.NImageCalib;

/// <summary>结果契约：N图像标定模块（原厂 Calibration/IMVSNImageCalibModu）。</summary>
	/// <summary>逐字照搬 IVmNImageCalib.h:24-32。</summary>
	public enum MoveFirstTypeEnum
	{
		/// <summary>X优先 IVmNImageCalib.h:27</summary>
		XFirst = 0x1,
		/// <summary>Y优先 :30</summary>
		YFirst = 0x2
	}

	/// <summary>逐字照搬 IVmNImageCalib.h:35-48。</summary>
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

/// <summary>本代码层已完成度标记：声明/工厂 ABI 已照搬，数值解待真机验证。</summary>
public enum NImageCalibSolveState
{
	DeclarationOnly = 0,
	NeedsRealMachine = 1,
}

/// <summary>
/// 结果对象：字段逐字对应原厂 *Results / I*Info 的 getter 名（见 IVm*.h）。
/// 数值字段在真机标定前不予伪造，默认 0；状态见 <see cref="SolveState"/>。
/// </summary>
public sealed class NImageCalibOutcome
{
	public NImageCalibSolveState SolveState { get; set; } = NImageCalibSolveState.NeedsRealMachine;

	/// <summary>原厂 ModuStatus/GetModuStatus。</summary>
	public int ModuStatus { get; set; }

	/// <summary>原厂 GetAlgRunTime / ModuRunTime（毫秒）。</summary>
	public double ModuRunTimeMs { get; set; }
	/// <summary>GetTransPoint.X</summary>
	public float TransPointX { get; set; }

	/// <summary>GetTransPoint.Y</summary>
	public float TransPointY { get; set; }

	/// <summary>GetScale</summary>
	public float Scale { get; set; }

	/// <summary>GetRotate</summary>
	public float Rotate { get; set; }

	/// <summary>GetTransError</summary>
	public float TransError { get; set; }

	/// <summary>GetTransWorldError</summary>
	public float TransWorldError { get; set; }

	/// <summary>GetRotError</summary>
	public float RotError { get; set; }

	/// <summary>GetRotWorldError</summary>
	public float RotWorldError { get; set; }

	/// <summary>GetRotAngleError</summary>
	public float RotAngleError { get; set; }

	/// <summary>为何数值解未在代码层给出（铁律：不自研糊过去）。</summary>
	public string DeferReason { get; set; }
}

/// <summary>
/// 到达数值解时抛出：按用户「拿不到原厂算法体如实标待补证并停手、不自研」铁律，
/// 显式中断而不是用近似/简化算法伪造标定矩阵。
/// </summary>
public sealed class NImageCalibRealMachineException : NotSupportedException
{
	public NImageCalibRealMachineException(string message) : base(message) { }
}
