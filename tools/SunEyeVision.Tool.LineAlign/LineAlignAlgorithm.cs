using System;
using System.Collections.Generic;
using HalconDotNet;

namespace SunEyeVision.Tool.LineAlign;

/// <summary>
/// 线对位算法（原厂 Calculation/IMVSLineAlignModu，算法实现为 MVDAlgorithmSDK 的 MVDLineAlignCpp.dll + MVD_Algorithm.dll）。
///
/// 原厂链路证据：
///   IMVSLineAlignModu.dll : CIMVSLineAlignModu::GetProcessInput → ProcessAlg → ProcessOutput。
///   ProcessAlg 把每组的对象线/目标线塞进 ILineAlignTool 后调用 AddAlignPairLine(object, target)，
///   随后 Run() 一次；行数不大于 1 时直接返回 0xE0000001（不执行算法）。
///   MVDAlgorithmSDK\Includes\Algorithms\LineAlignCpp.h:29 注解「最少2对」、:31 声明 AddAlignPairLine(objectLine, targetLine)。
///
/// 原理证据（原厂帮助 线对位，Applications\Help\CH\GUID-FDB35A90-E2C7-408C-930A-04D860F5DEAA.html）：
///   「该模块的原理和功能与点集对位模块类似，差别点仅在于点集对位模块针对的是点，而该模块针对的是线。」
///   「theta偏移 float型，代表示教点到运行点的角度偏移量，顺时针为正。」
/// 因此本实现与点集对位同源：把 N 条线展开成 2N 组端点（起点、终点）做刚体（旋转+平移）最小二乘拟合，
/// 用 HALCON vector_to_rigid 求 object→target 的齐次矩阵，再用 hom_mat2d_to_affine_par 取旋转角与平移量。
///
/// 角度单位证据：LineAlignCpp.h:170「旋转角度(角度制)」，故 DeltaTheta 输出为度（点集对位输出弧度，两者不同）。
///
/// 对位形状（AlignMode，0 开 / 1 闭，AlgorithmTab.xml:4378-4393，默认 1）：
///   帮助原文「选择闭时：特征线必须形成闭合形状，方能检测……选择开时：特征线无需形成闭合形状也能检测。」
///   据此把 AlignMode 作为输入有效性闸门：闭口且线数 ≥3 时要求目标线首尾相接成闭合链，否则拒绝执行；
///   2 条线无法构成闭合形状，按开口处理（该细节原厂未给出证据，见 AlgorithmUnconfirmed）。
/// </summary>
internal static class LineAlignAlgorithm
{
	/// <summary>线数下限（LineAlignCpp.h:31「最少2对」；ProcessAlg 在 count&lt;=1 时返回 0xE0000001）。</summary>
	internal const int MinimumLineCount = 2;

	/// <summary>闭口模式判定首尾相接的容差（像素）。原厂未给出容差值，此处取工程容差并登记为未证实。</summary>
	private const double ClosureTolerance = 1e-3;

	/// <summary>执行线对位，返回 ΔX / ΔY / Δθ（度）与 object→target 的齐次矩阵。</summary>
	public static LineAlignOutcome Run(LineAlignInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException(nameof(input));
		}

		IReadOnlyList<LineAlignLine> objectLines = input.ObjectLines;
		IReadOnlyList<LineAlignLine> targetLines = input.TargetLines;
		int objectCount = objectLines == null ? 0 : objectLines.Count;
		int targetCount = targetLines == null ? 0 : targetLines.Count;

		if (objectCount != targetCount)
		{
			throw new InvalidOperationException(
				$"线对位要求对象线与目标线数量一致（当前对象线 {objectCount} 条、目标线 {targetCount} 条）：" +
				"原厂 CLineAlignTool.BuildPreConditon 在数量不等时抛 MVD_E_PRECONDITION。");
		}

		if (objectCount < MinimumLineCount)
		{
			throw new InvalidOperationException(
				$"线对位至少需要 2 对线（当前 {objectCount} 对）：" +
				"原厂 ProcessAlg 在行数不大于 1 时返回 0xE0000001，LineAlignCpp.h 亦注明「最少2对」。");
		}

		EnsureLinesUsable(objectLines, "对象线");
		EnsureLinesUsable(targetLines, "目标线");
		EnsureShapeIsClosed(input.AlignMode, targetLines);

		HTuple objectX = new HTuple();
		HTuple objectY = new HTuple();
		HTuple targetX = new HTuple();
		HTuple targetY = new HTuple();
		for (int i = 0; i < objectCount; i++)
		{
			// 每条线贡献「起点、终点」两组对应点（与点集对位同样按点对做刚体拟合）。
			objectX = objectX.TupleConcat(objectLines[i].StartX).TupleConcat(objectLines[i].EndX);
			objectY = objectY.TupleConcat(objectLines[i].StartY).TupleConcat(objectLines[i].EndY);
			targetX = targetX.TupleConcat(targetLines[i].StartX).TupleConcat(targetLines[i].EndX);
			targetY = targetY.TupleConcat(targetLines[i].StartY).TupleConcat(targetLines[i].EndY);
		}

		HTuple homMat2D;
		try
		{
			HOperatorSet.VectorToRigid(objectX, objectY, targetX, targetY, out homMat2D);
		}
		catch (HalconException ex)
		{
			throw new InvalidOperationException(
				$"线对位刚体拟合失败（输入退化：端点重合或线长为 0）：{ex.Message}", ex);
		}

		HOperatorSet.HomMat2dToAffinePar(
			homMat2D,
			out HTuple scaleX,
			out HTuple scaleY,
			out HTuple phi,
			out HTuple theta,
			out HTuple translateX,
			out HTuple translateY);

		// 刚体拟合的缩放因子恒为 1，输出端口只有 ΔX / ΔY / Δθ。
		_ = scaleX;
		_ = scaleY;
		_ = theta;

		double deltaThetaDegrees = NormalizeDegrees(phi.D * 180.0 / Math.PI);
		return new LineAlignOutcome(translateX.D, translateY.D, deltaThetaDegrees, homMat2D);
	}

	/// <summary>角度归一化到 (-180, 180]（度），与 HALCON 旋转角的周期一致。</summary>
	internal static double NormalizeDegrees(double angle)
	{
		if (double.IsNaN(angle) || double.IsInfinity(angle))
		{
			return angle;
		}

		double wrapped = angle % 360.0;
		if (wrapped <= -180.0)
		{
			wrapped += 360.0;
		}
		else if (wrapped > 180.0)
		{
			wrapped -= 360.0;
		}

		return wrapped;
	}

	private static void EnsureLinesUsable(IReadOnlyList<LineAlignLine> lines, string displayName)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			LineAlignLine line = lines[i];
			if (!IsFinite(line.StartX) || !IsFinite(line.StartY) || !IsFinite(line.EndX) || !IsFinite(line.EndY))
			{
				throw new InvalidOperationException(
					$"线对位第 {i + 1} 条{displayName}含非法数值（NaN/Inf），拒绝执行。");
			}

			if (Math.Abs(line.EndX - line.StartX) <= ClosureTolerance &&
				Math.Abs(line.EndY - line.StartY) <= ClosureTolerance)
			{
				throw new InvalidOperationException(
					$"线对位第 {i + 1} 条{displayName}首尾重合（线长为 0），刚体拟合无解：" +
					"原厂 ProcessAlg 在行数非法时返回错误码，不产出可疑结果。");
			}
		}
	}

	private static void EnsureShapeIsClosed(int alignMode, IReadOnlyList<LineAlignLine> targetLines)
	{
		// AlignMode: 0=开(Opening)、1=闭(Close)，默认 1（AlgorithmTab.xml:4378-4393）。
		if (alignMode != LineAlignMode.Close)
		{
			return;
		}

		// 闭合形状至少 3 条边；2 条线无法闭合，按开口处理（未证实细节，见 AlgorithmUnconfirmed）。
		if (targetLines.Count < 3)
		{
			return;
		}

		for (int i = 0; i < targetLines.Count; i++)
		{
			LineAlignLine current = targetLines[i];
			LineAlignLine next = targetLines[(i + 1) % targetLines.Count];
			if (Math.Abs(current.EndX - next.StartX) > ClosureTolerance ||
				Math.Abs(current.EndY - next.StartY) > ClosureTolerance)
			{
				throw new InvalidOperationException(
					$"线对位为闭口模式（AlignMode=Close）时目标线必须按顺序首尾相接成闭合形状：" +
					$"第 {i + 1} 条终点与第 {(i + 1) % targetLines.Count + 1} 条起点不重合。" +
					"（原厂帮助：选择闭时，特征线必须形成闭合形状方能检测；不需要闭合形状时请选开口。）");
			}
		}
	}

	private static bool IsFinite(double value)
	{
		return !double.IsNaN(value) && !double.IsInfinity(value);
	}
}

/// <summary>对位形状取值（LineAlignCpp.h:93 GetShapeFlag：0 代表开口，1 代表闭口）。</summary>
internal static class LineAlignMode
{
	/// <summary>开口：特征线无需形成闭合形状。</summary>
	public const int Open = 0;

	/// <summary>闭口：特征线必须形成闭合形状（原厂默认值 1，Algorithm.xml AlignMode DefaultValue）。</summary>
	public const int Close = 1;
}

/// <summary>一条线：起点/终点（原厂端口 TargetLineStartPointX{0} 等 4 个 float）。</summary>
internal readonly struct LineAlignLine
{
	public LineAlignLine(double startX, double startY, double endX, double endY)
	{
		StartX = startX;
		StartY = startY;
		EndX = endX;
		EndY = endY;
	}

	public double StartX { get; }

	public double StartY { get; }

	public double EndX { get; }

	public double EndY { get; }
}

/// <summary>线对位输入：对象线（运行线）与目标线（示教线）各一组，外加对位形状。</summary>
internal sealed class LineAlignInput
{
	public LineAlignInput(IReadOnlyList<LineAlignLine> objectLines, IReadOnlyList<LineAlignLine> targetLines, int alignMode)
	{
		ObjectLines = objectLines;
		TargetLines = targetLines;
		AlignMode = alignMode;
	}

	public IReadOnlyList<LineAlignLine> ObjectLines { get; }

	public IReadOnlyList<LineAlignLine> TargetLines { get; }

	/// <summary>0=开、1=闭（原厂 AlignMode，默认 1）。</summary>
	public int AlignMode { get; }
}

/// <summary>线对位结果（输出端口 DeltaX / DeltaY / DeltaTheta）。</summary>
internal readonly struct LineAlignOutcome
{
	public LineAlignOutcome(double deltaX, double deltaY, double deltaTheta, HTuple homMat2D)
	{
		DeltaX = deltaX;
		DeltaY = deltaY;
		DeltaTheta = deltaTheta;
		HomMat2D = homMat2D;
	}

	/// <summary>示教点到运行点的 X 方向移动量（与原厂输出 x偏移 语义一致）。</summary>
	public double DeltaX { get; }

	/// <summary>示教点到运行点的 Y 方向移动量。</summary>
	public double DeltaY { get; }

	/// <summary>示教点到运行点的角度偏移量，单位度，顺时针为正（LineAlignCpp.h:170 角度制 + 帮助）。</summary>
	public double DeltaTheta { get; }

	/// <summary>object→target 的 2D 齐次矩阵（供自测断言「对齐后线上点」，不作为端口输出）。</summary>
	public HTuple HomMat2D { get; }
}
