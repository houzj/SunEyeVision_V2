using System;

namespace SunEyeVision.Tool.CalibBoardCalib;

/// <summary>结果契约：标定板标定模块（原厂 Calibration/IMVSCalibBoardCalibModu）。</summary>
	/// <summary>逐字照搬 IVmCalibBoardCalib.h:35-55。</summary>
	public enum CalibBoardTypeEnum
	{
		/// <summary>棋盘格标定板 IVmCalibBoardCalib.h:38</summary>
		TypeChecker = 0x1,
		/// <summary>圆标定板 :41</summary>
		TypeCircle = 0x2,
		/// <summary>海康I型 :44</summary>
		TypeHKI = 0x7,
		/// <summary>海康II型 :47</summary>
		TypeHKII = 0x6,
		/// <summary>海康扩展I型 :50</summary>
		TypeHKIV2 = 0x9,
		/// <summary>海康扩展II型 :53</summary>
		TypeHKIIV2 = 0x8
	}

	/// <summary>逐字照搬 IVmCalibBoardCalib.h:24-32。</summary>
	public enum CoordinateModeEnum
	{
		/// <summary>左手坐标系 :27</summary>
		CoordinateModeLeft = 0x1,
		/// <summary>右手坐标系 :30</summary>
		CoordinateModeRight = 0x2
	}

	/// <summary>逐字照搬 IVmCalibBoardCalib.h:58-69。</summary>
	public enum HomoFreedomEnum
	{
		/// <summary>透视 :61</summary>
		Perspective = 0x1,
		/// <summary>仿射 :64</summary>
		Affine = 0x2,
		/// <summary>相似 :67</summary>
		Similarity = 0x3
	}

	/// <summary>逐字照搬 IVmCalibBoardCalib.h:105-116。</summary>
	public enum CalibBoardWeightFunEnum
	{
		/// <summary>最小二乘 :108</summary>
		LeastSqure = 0x1,
		/// <summary>Huber :111</summary>
		Huber = 0x2,
		/// <summary>Tukey :114</summary>
		Tukey = 0x3
	}

/// <summary>本代码层已完成度标记：声明/工厂 ABI 已照搬，数值解待真机验证。</summary>
public enum CalibBoardCalibSolveState
{
	DeclarationOnly = 0,
	NeedsRealMachine = 1,
}

/// <summary>
/// 结果对象：字段逐字对应原厂 *Results / I*Info 的 getter 名（见 IVm*.h）。
/// 数值字段在真机标定前不予伪造，默认 0；状态见 <see cref="SolveState"/>。
/// </summary>
public sealed class CalibBoardCalibOutcome
{
	public CalibBoardCalibSolveState SolveState { get; set; } = CalibBoardCalibSolveState.NeedsRealMachine;

	/// <summary>原厂 ModuStatus/GetModuStatus。</summary>
	public int ModuStatus { get; set; }

	/// <summary>原厂 GetAlgRunTime / ModuRunTime（毫秒）。</summary>
	public double ModuRunTimeMs { get; set; }
	/// <summary>GetCalibPointNum</summary>
	public int CalibPointNum { get; set; }

	/// <summary>GetCalibPointImageCoordinate.X</summary>
	public float[] CalibPointX { get; set; }

	/// <summary>GetCalibPointImageCoordinate.Y</summary>
	public float[] CalibPointY { get; set; }

	/// <summary>GetEstimationError</summary>
	public float EstimationError { get; set; }

	/// <summary>GetScale</summary>
	public float Scale { get; set; }

	/// <summary>GetOriginPoint.X</summary>
	public float OriginPointX { get; set; }

	/// <summary>GetOriginPoint.Y</summary>
	public float OriginPointY { get; set; }

	/// <summary>GetXVector.X</summary>
	public float XVectorX { get; set; }

	/// <summary>GetXVector.Y</summary>
	public float XVectorY { get; set; }

	/// <summary>GetYVector.X</summary>
	public float YVectorX { get; set; }

	/// <summary>GetYVector.Y</summary>
	public float YVectorY { get; set; }

	/// <summary>GetOffsetX</summary>
	public float TranslateX { get; set; }

	/// <summary>GetOffsetY</summary>
	public float TranslateY { get; set; }

	/// <summary>GetRotate</summary>
	public float RotateRad { get; set; }

	/// <summary>GetSkew</summary>
	public float Skew { get; set; }

	/// <summary>GetAspect</summary>
	public float Aspect { get; set; }

	/// <summary>GetPixelPrecision</summary>
	public float PixelPrecision { get; set; }

	/// <summary>为何数值解未在代码层给出（铁律：不自研糊过去）。</summary>
	public string DeferReason { get; set; }
}

/// <summary>
/// 到达数值解时抛出：按用户「拿不到原厂算法体如实标待补证并停手、不自研」铁律，
/// 显式中断而不是用近似/简化算法伪造标定矩阵。
/// </summary>
public sealed class CalibBoardCalibRealMachineException : NotSupportedException
{
	public CalibBoardCalibRealMachineException(string message) : base(message) { }
}
