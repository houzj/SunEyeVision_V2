using System;

namespace SunEyeVision.Tool.CoordinateModule;

/// <summary>结果契约：坐标系模块（原厂 Calibration/CoordinateModule）。</summary>
	/// <summary>逐字照搬 IVmCoordinate.h:24-32。</summary>
	public enum CordinateCreateEnum
	{
		/// <summary>绘制 IVmCoordinate.h:27</summary>
		Draw = 0x0,
		/// <summary>订阅 :30</summary>
		Subscribe = 0x1
	}

	/// <summary>逐字照搬 IVmCoordinate.h:35-46。</summary>
	public enum InputWayEnum
	{
		/// <summary>按点 :38</summary>
		ByPoint = 0x0,
		/// <summary>按坐标 :41</summary>
		ByCoordinate = 0x1,
		/// <summary>按矩阵 :44</summary>
		ByMatrix = 0x2
	}

/// <summary>本代码层已完成度标记：声明/工厂 ABI 已照搬，数值解待真机验证。</summary>
public enum CoordinateModuleSolveState
{
	DeclarationOnly = 0,
	NeedsRealMachine = 1,
}

/// <summary>
/// 结果对象：字段逐字对应原厂 *Results / I*Info 的 getter 名（见 IVm*.h）。
/// 数值字段在真机标定前不予伪造，默认 0；状态见 <see cref="SolveState"/>。
/// </summary>
public sealed class CoordinateModuleOutcome
{
	public CoordinateModuleSolveState SolveState { get; set; } = CoordinateModuleSolveState.NeedsRealMachine;

	/// <summary>原厂 ModuStatus/GetModuStatus。</summary>
	public int ModuStatus { get; set; }

	/// <summary>原厂 GetAlgRunTime / ModuRunTime（毫秒）。</summary>
	public double ModuRunTimeMs { get; set; }
	/// <summary>IVmCoordinate.h:118 GetCorCalibMatrix(int)</summary>
	public float[] CorCalibMatrix { get; set; }

	/// <summary>为何数值解未在代码层给出（铁律：不自研糊过去）。</summary>
	public string DeferReason { get; set; }
}

/// <summary>
/// 到达数值解时抛出：按用户「拿不到原厂算法体如实标待补证并停手、不自研」铁律，
/// 显式中断而不是用近似/简化算法伪造标定矩阵。
/// </summary>
public sealed class CoordinateModuleRealMachineException : NotSupportedException
{
	public CoordinateModuleRealMachineException(string message) : base(message) { }
}
