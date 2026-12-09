using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.L2CMeasure;

/// <summary>
/// 测量标定矩阵（输入端口 <c>CalibMatrix</c> / 输出端口 <c>MeasureCalibMatrix</c>）。
///
/// 语义已实机取证（2026-12-09，T154 / 文档第 91 节，<c>artifacts/vm-evidence/calib-matrix-findings.md</c>）：
/// 9 个 float = 行优先 3×3 齐次矩阵 <c>[m00 m01 m02 m10 m11 m12 m20 m21 m22]</c>，<c>m20=m21=0、m22=1</c>；
/// <c>[x' y' 1]ᵀ = M·[x y 1]ᵀ</c>，平移在第 3 列（索引 2、5）；方向 = 图像 pixel → 物理 world。
/// 方向补充证据：原厂 SDK <c>MVDAlgorithmSDK/Includes/Algorithms/CalibTransCpp.h:106</c> <c>SetHomoMatrix(9)</c>、
/// <c>:113</c> 输入坐标、<c>:183</c> 机械坐标系 —— 输入图像坐标、输出机械（物理）坐标，即矩阵按 M·p 正向应用。
/// 原厂模块证据：<c>IMVSL2CMeasureModu.dll</c>（SHA256 833258c325f85c0d…）
/// <c>0x180015750</c> GetProcessCalibMatrixInput 读 9 个元素到 <c>this+0x14b48</c> 并置 <c>this[0x14b6c]=1</c>；
/// <c>0x180017260</c> ProcessOutput:154-172 在「标志为 1 且 ChooseCoordinate=="2"」时原样写 9 个 float 到
/// <c>MeasureCalibMatrix</c>，并对直线两端与圆心做 <c>CalibTrans</c>；:263-343 再变换两个交点与垂足
/// （半径、直线角度、夹角、距离不参与变换）。
/// </summary>
public sealed class MeasureCalib
{
	/// <summary>矩阵元素个数（原厂 <c>VM_M_BatchSetFloat(...,9)</c> 与 <c>0xE0000001</c> 的 9 元素约束）。</summary>
	public const int ValueCount = 9;

	/// <summary>非零判定容差：小于该值视为 0（只用于拒绝非法矩阵，不参与正常变换）。</summary>
	private const double RowTolerance = 1e-6;

	/// <summary>奇异判定相对容差：|det| 小于线性块量级的该倍数即视为不可逆。</summary>
	private const double SingularTolerance = 1e-9;

	private readonly double m00;

	private readonly double m01;

	private readonly double m02;

	private readonly double m10;

	private readonly double m11;

	private readonly double m12;

	private readonly float[] raw;

	private MeasureCalib(float[] values)
	{
		raw = values;
		m00 = values[0];
		m01 = values[1];
		m02 = values[2];
		m10 = values[3];
		m11 = values[4];
		m12 = values[5];
	}

	/// <summary>
	/// 从端口读标定矩阵：未连接返回 null（保持像素口径）；已连接但无值/不足 9 个/非法元素直接报错（不静默回退）。
	/// 全零 9 值按「未标定」处理（任务约定：矩阵未连接或全零时保持现有像素口径）。
	/// </summary>
	public static MeasureCalib ReadInputOrNull(SevIO port, uint executeCount)
	{
		if (port == null || port.RelateIO == null)
		{
			return null;
		}
		object raw = port.GetValue(uint.MaxValue, -1);
		if (raw == null)
		{
			throw new InvalidOperationException(
				"线圆测量 CalibMatrix 输入已连接但本次执行无值：不得按空矩阵静默回退成图像坐标");
		}
		return FromValuesOrNull(ToFloatValues(raw));
	}

	/// <summary>把端口值（float 数组）转成 float[]；空集合返回长度 0（由 FromValues 报元素不足），单值按 1 个元素处理。</summary>
	public static float[] ToFloatValues(object raw)
	{
		if (raw == null)
		{
			throw new ArgumentNullException(nameof(raw));
		}
		if (raw is Array array)
		{
			float[] values = new float[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				values[i] = Convert.ToSingle(array.GetValue(i), CultureInfo.InvariantCulture);
			}
			return values;
		}
		if (raw is IEnumerable enumerable)
		{
			List<float> values = new List<float>();
			foreach (object item in enumerable)
			{
				values.Add(Convert.ToSingle(item, CultureInfo.InvariantCulture));
			}
			return values.ToArray();
		}
		return new[] { Convert.ToSingle(raw, CultureInfo.InvariantCulture) };
	}

	/// <summary>
	/// 校验并构造矩阵：全零返回 null（未标定）；元素非法（m20/m21≠0、m22≠1）、非有限值、
	/// 线性块奇异（不可逆）一律抛错（rule-015，不用像素值冒充物理值）。
	/// </summary>
	public static MeasureCalib FromValuesOrNull(float[] values)
	{
		if (values == null)
		{
			throw new ArgumentNullException(nameof(values));
		}
		if (values.Length == ValueCount && IsAllZero(values))
		{
			return null;
		}
		return FromValues(values);
	}

	/// <summary>是否 9 个元素全为 0（原厂输入端的「未标定」形态）。</summary>
	public static bool IsAllZero(float[] values)
	{
		if (values == null || values.Length != ValueCount)
		{
			return false;
		}
		for (int i = 0; i < ValueCount; i++)
		{
			if (values[i] != 0f)
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>严格校验 9 个 float 的行优先 3×3 齐次矩阵。</summary>
	public static MeasureCalib FromValues(float[] values)
	{
		if (values == null)
		{
			throw new ArgumentNullException(nameof(values));
		}
		if (values.Length != ValueCount)
		{
			throw new InvalidOperationException(
				$"线圆测量 CalibMatrix 必须是 9 个 float（当前 {values.Length} 个）：原厂 GetProcessCalibMatrixInput 不足 9 个返回 0xE0000001");
		}
		for (int i = 0; i < ValueCount; i++)
		{
			if (float.IsNaN(values[i]) || float.IsInfinity(values[i]))
			{
				throw new InvalidOperationException($"线圆测量 CalibMatrix 第 {i} 个元素为非有限值（{values[i]}），拒绝执行");
			}
		}
		if (Math.Abs(values[6]) > RowTolerance || Math.Abs(values[7]) > RowTolerance
			|| Math.Abs(values[8] - 1f) > RowTolerance)
		{
			throw new InvalidOperationException(
				$"线圆测量 CalibMatrix 第 3 行必须为 (0,0,1)，当前 ({values[6]}, {values[7]}, {values[8]})："
				+ "9 值语义为行优先 3×3 齐次矩阵（文档第 91 节）");
		}
		double determinant = (double)values[0] * values[4] - (double)values[1] * values[3];
		double determinantScale = Math.Max(Math.Abs((double)values[0] * values[4]), Math.Abs((double)values[1] * values[3]));
		if (Math.Abs(determinant) <= SingularTolerance * Math.Max(1.0, determinantScale))
		{
			throw new InvalidOperationException(
				$"线圆测量 CalibMatrix 线性块奇异（m00*m11-m01*m10={determinant}），退化不可逆，拒绝执行");
		}
		return new MeasureCalib((float[])values.Clone());
	}

	/// <summary>
	/// 应用 <c>[x' y' 1]ᵀ = M·[x y 1]ᵀ</c>：<c>x' = m00·x + m01·y + m02</c>、<c>y' = m10·x + m11·y + m12</c>
	/// （<c>m20=m21=0、m22=1</c> 已在校验时保证，无需再做齐次除法）。
	/// </summary>
	public void Apply(ref double x, ref double y)
	{
		double sourceX = x;
		double sourceY = y;
		x = m00 * sourceX + m01 * sourceY + m02;
		y = m10 * sourceX + m11 * sourceY + m12;
	}

	/// <summary>输出的 9 个 float（原厂 <c>ProcessOutput</c> 原样透传输入矩阵）。</summary>
	public float[] ToArray()
	{
		return (float[])raw.Clone();
	}
}
