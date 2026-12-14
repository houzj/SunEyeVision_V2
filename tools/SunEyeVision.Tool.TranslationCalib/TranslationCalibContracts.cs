using System;

namespace SunEyeVision.Tool.TranslationCalib;

/// <summary>结果契约：平移旋转标定模块（原厂 Calibration/TranslationCalibModu）。</summary>
	/// <summary>逐字照搬 IVmTranslationCalib.h:20-28。</summary>
	public enum CalibTypeEnum
	{
		/// <summary>平移标定 IVmTranslationCalib.h:23</summary>
		TransCalib = 0x0,
		/// <summary>平移+旋转 :26</summary>
		TransAndRotateCalib = 0x1
	}

	/// <summary>逐字照搬 IVmTranslationCalib.h:31-39。</summary>
	public enum CalibPointGetEnum
	{
		/// <summary>触发采集 :34</summary>
		TriggerAcquisition = 0x0,
		/// <summary>手工输入 :37</summary>
		ManualInput = 0x1
	}

	/// <summary>逐字照搬 IVmTranslationCalib.h:42-50。</summary>
	public enum CameraModeEnum
	{
		/// <summary>相机静态 :45</summary>
		CameraStatic = 0x1,
		/// <summary>相机移动 :48</summary>
		CameraMove = 0x3
	}

/// <summary>本代码层已完成度标记：声明/工厂 ABI 已照搬，数值解待真机验证。</summary>
public enum TranslationCalibSolveState
{
	DeclarationOnly = 0,
	NeedsRealMachine = 1,
}

/// <summary>
/// 结果对象：字段逐字对应原厂 *Results / I*Info 的 getter 名（见 IVm*.h）。
/// 数值字段在真机标定前不予伪造，默认 0；状态见 <see cref="SolveState"/>。
/// </summary>
public sealed class TranslationCalibOutcome
{
	public TranslationCalibSolveState SolveState { get; set; } = TranslationCalibSolveState.NeedsRealMachine;

	/// <summary>原厂 ModuStatus/GetModuStatus。</summary>
	public int ModuStatus { get; set; }

	/// <summary>原厂 GetAlgRunTime / ModuRunTime（毫秒）。</summary>
	public double ModuRunTimeMs { get; set; }
	/// <summary>GetCalibStatus</summary>
	public int CalibStatus { get; set; }

	/// <summary>GetIsRightCoorA</summary>
	public int IsRightCoorA { get; set; }

	/// <summary>GetTransError</summary>
	public float TransError { get; set; }

	/// <summary>GetRotError</summary>
	public float RotError { get; set; }

	/// <summary>GetRotAxisPoint.X</summary>
	public float RotAxisPointX { get; set; }

	/// <summary>GetRotAxisPoint.Y</summary>
	public float RotAxisPointY { get; set; }

	/// <summary>GetRotPhysicalPoint.X</summary>
	public float RotPhysicalPointX { get; set; }

	/// <summary>GetRotPhysicalPoint.Y</summary>
	public float RotPhysicalPointY { get; set; }

	/// <summary>GetScale</summary>
	public float Scale { get; set; }

	/// <summary>GetDeltaX</summary>
	public float DeltaX { get; set; }

	/// <summary>GetDeltaY</summary>
	public float DeltaY { get; set; }

	/// <summary>GetRotate</summary>
	public float Rotate { get; set; }

	/// <summary>GetTilt</summary>
	public float Tilt { get; set; }

	/// <summary>GetDirectionRatio</summary>
	public float DirectionRatio { get; set; }

	/// <summary>GetPixelPrecision</summary>
	public float PixelPrecision { get; set; }

	/// <summary>为何数值解未在代码层给出（铁律：不自研糊过去）。</summary>
	public string DeferReason { get; set; }
}

/// <summary>
/// 到达数值解时抛出：按用户「拿不到原厂算法体如实标待补证并停手、不自研」铁律，
/// 显式中断而不是用近似/简化算法伪造标定矩阵。
/// </summary>
public sealed class TranslationCalibRealMachineException : NotSupportedException
{
	public TranslationCalibRealMachineException(string message) : base(message) { }
}
