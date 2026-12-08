using System;

namespace SunEyeVision.Tool.Fixture;

/// <summary>输入端口取值状态（对应原厂 VM_M_GetFloat 返回码的三种结果）。</summary>
public enum FixtureInputState
{
	/// <summary>取到值（原厂返回 0）。</summary>
	Ok = 1,

	/// <summary>已连接但本次执行无值（原厂返回 0xE000031C → 状态 2）。</summary>
	NoValue = 2,

	/// <summary>未连接/无元素（原厂返回 0xE000031B → 状态 3；可选端口取默认值）。</summary>
	Absent = 3
}

/// <summary>一组位置修正数据（基准组 / 运行组各一份）。</summary>
public sealed class FixtureValues
{
	public float PointX;

	public float PointY;

	public float Angle;

	public float ScaleX;

	public float ScaleY;

	public FixtureValues Clone()
	{
		return new FixtureValues
		{
			PointX = PointX,
			PointY = PointY,
			Angle = Angle,
			ScaleX = ScaleX,
			ScaleY = ScaleY
		};
	}
}

/// <summary>一次执行的输入（值 + 各自取值状态）。</summary>
public sealed class FixtureInput
{
	public float PointX;

	public float PointY;

	public float Angle;

	public float ScaleX = 1f;

	public float ScaleY = 1f;

	public FixtureInputState PointXState = FixtureInputState.Absent;

	public FixtureInputState PointYState = FixtureInputState.Absent;

	public FixtureInputState AngleState = FixtureInputState.Absent;

	public FixtureInputState ScaleXState = FixtureInputState.Absent;

	public FixtureInputState ScaleYState = FixtureInputState.Absent;
}

/// <summary>
/// 模块内部状态（原厂 CMyAlgorithmManager 的运行/基准字段 + 两个标志）。
/// 原件字段：运行组 this+0x3c..0x4c、基准组 this+0x10..0x20、锁定标志 this+0x68、上次执行成功标志 this+0x6c。
/// </summary>
public sealed class FixtureState
{
	/// <summary>运行组（原厂 this+0x3c..0x4c）。</summary>
	public FixtureValues Run { get; private set; } = new FixtureValues();

	/// <summary>基准组（原厂 this+0x10..0x20）。</summary>
	public FixtureValues Init { get; private set; } = new FixtureValues();

	/// <summary>基准是否已锁定（原厂 this+0x68：1 = 锁定，Process 不再用运行值覆盖基准）。</summary>
	public bool IsBasisLocked { get; private set; }

	/// <summary>上次执行是否取到全部输入（原厂 this+0x6c；只有为真时 FixtureInit 命令才生效）。</summary>
	public bool LastProcessSucceeded { get; private set; }

	internal void SetRun(FixtureValues values)
	{
		Run = values;
	}

	internal void SetInit(FixtureValues values)
	{
		Init = values;
	}

	internal void SetBasisLocked(bool locked)
	{
		IsBasisLocked = locked;
	}

	internal void SetLastProcessSucceeded(bool succeeded)
	{
		LastProcessSucceeded = succeeded;
	}
}

/// <summary>一次执行的输出。</summary>
public sealed class FixtureOutcome
{
	/// <summary>1 = 成功（写基准组与运行组），0 = 输入未就绪（只写 ModuStatus=0）。</summary>
	public int Status;

	public FixtureValues Init = new FixtureValues();

	public FixtureValues Run = new FixtureValues();
}

/// <summary>
/// 基准点/位置修正状态机（原厂 CMyAlgorithmManager::Process 0x180009a80 与
/// SetParam 0x18000a6e0 的 "FixtureInit" 分支）。
///
/// 原件行为：
/// 1) Process 依次读 InPointX、InPointY、InAngle、MatchScaleX、MatchScaleY；
///    可选缩放端口"未连接"时取默认 1.0 且视为就绪，其余任何未就绪都令 ModuStatus=0 且不写结果。
/// 2) 缩放取值落在 [0, 10000] 外时原件返回 0xE000032E（-0x1FFFFCD2）。
/// 3) 全部就绪时把运行值写入运行组；基准未锁定（this+0x68==0）则同时写入基准组。
/// 4) FixtureInit 命令：上次执行未成功 → 锁定标志清 0 并返回 0xA0000002（调用顺序错误）；
///    已锁定 → 用当前运行组重建基准组；随后置锁定标志 1。
/// 原件运行组/基准组各为固定结构（含 5 个有效 float 与固定填充），填充字段恒为 0 且不参与输出，此处不建模。
/// </summary>
public static class FixtureAlgorithm
{
	/// <summary>缩放上限（原厂 Process 0x180009a80：&gt;10000.0 或 &lt;0.0 返回 0xE000032E）。</summary>
	public const float ScaleLimit = 10000f;

	/// <summary>0xA0000002：调用顺序错误（原厂 FixtureInit 在上次执行未成功时返回）。</summary>
	public const int ErrorCallOrder = unchecked((int)0xA0000002);

	/// <summary>0xE000032E：缩放超范围（原厂 Process 0x180009a80 返回）。</summary>
	public const int ErrorScaleOutOfRange = unchecked((int)0xE000032E);

	/// <summary>执行一次（原厂 Process 0x180009a80）。</summary>
	public static FixtureOutcome Run(FixtureState state, FixtureInput input)
	{
		if (state == null)
		{
			throw new ArgumentNullException(nameof(state));
		}
		if (input == null)
		{
			throw new ArgumentNullException(nameof(input));
		}

		ApplyOptionalScaleDefaults(input);

		bool ready = input.PointXState == FixtureInputState.Ok
			&& input.PointYState == FixtureInputState.Ok
			&& input.AngleState == FixtureInputState.Ok
			&& input.ScaleXState == FixtureInputState.Ok
			&& input.ScaleYState == FixtureInputState.Ok;

		state.SetLastProcessSucceeded(ready);
		if (!ready)
		{
			return new FixtureOutcome
			{
				Status = 0,
				Init = state.Init,
				Run = state.Run
			};
		}

		// 原件在 5 项都就绪后才判缩放范围；未就绪时即使缩放越界也只回 ModuStatus=0。
		if (input.ScaleX < 0f || input.ScaleX > ScaleLimit || input.ScaleY < 0f || input.ScaleY > ScaleLimit)
		{
			throw new InvalidOperationException(
				$"基准点缩放超出范围（{input.ScaleX}、{input.ScaleY}，允许 [0, {ScaleLimit}]）：" +
				"原厂 Process(0x180009a80) 返回 0xE000032E");
		}

		FixtureValues run = new FixtureValues
		{
			PointX = input.PointX,
			PointY = input.PointY,
			Angle = input.Angle,
			ScaleX = input.ScaleX,
			ScaleY = input.ScaleY
		};
		state.SetRun(run);
		if (!state.IsBasisLocked)
		{
			state.SetInit(run.Clone());
		}

		return new FixtureOutcome
		{
			Status = 1,
			Init = state.Init,
			Run = state.Run
		};
	}

	/// <summary>
	/// 可选缩放端口的默认值口径（原厂 Process 0x180009a80）：<c>MatchScaleX/Y</c> 是
	/// <c>IsForce="false"</c> 的可选端口，<c>VM_M_GetFloat</c> 返回 0xE000031B（未连接/无元素）时
	/// 取默认 1.0 且视为就绪；已连接却本次无值（0xE000031C）不套默认值，仍算未就绪。
	/// </summary>
	public static void ApplyOptionalScaleDefaults(FixtureInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException(nameof(input));
		}
		if (input.ScaleXState == FixtureInputState.Absent)
		{
			input.ScaleX = 1f;
			input.ScaleXState = FixtureInputState.Ok;
		}
		if (input.ScaleYState == FixtureInputState.Absent)
		{
			input.ScaleY = 1f;
			input.ScaleYState = FixtureInputState.Ok;
		}
	}

	/// <summary>
	/// 基准点创建命令（原厂 SetParam 0x18000a6e0 的 "FixtureInit" 分支）。
	/// 返回 0 表示成功；返回 <see cref="ErrorCallOrder"/> 表示上次执行未成功（锁定标志被清 0）。
	/// </summary>
	public static int InitBasis(FixtureState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException(nameof(state));
		}
		if (!state.LastProcessSucceeded)
		{
			state.SetBasisLocked(false);
			return ErrorCallOrder;
		}
		if (state.IsBasisLocked)
		{
			state.SetInit(state.Run.Clone());
		}
		state.SetBasisLocked(true);
		return 0;
	}
}
