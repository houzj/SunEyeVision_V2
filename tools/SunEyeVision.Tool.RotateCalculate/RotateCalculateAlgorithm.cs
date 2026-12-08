using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.RotateCalculate;

/// <summary>旋转计算用的二维点（float，与原厂 `_ROTATE_CALCULATE_MODU_INPUT` 的 8 字节点一致）。</summary>
public sealed class RotateCalculatePoint
{
	public RotateCalculatePoint(float x, float y)
	{
		X = x;
		Y = y;
	}
	public float X { get; }
	public float Y { get; }
}

/// <summary>旋转计算用的直线（起点 + 终点）。</summary>
public sealed class RotateCalculateLine
{
	public RotateCalculateLine(float startX, float startY, float endX, float endY)
	{
		StartX = startX;
		StartY = startY;
		EndX = endX;
		EndY = endY;
	}
	public float StartX { get; }
	public float StartY { get; }
	public float EndX { get; }
	public float EndY { get; }
}

/// <summary>模块输入（原厂 `CIMVSRotateCalculateModu::_ROTATE_CALCULATE_MODU_INPUT`）。</summary>
public sealed class RotateCalculateInput
{
	/// <summary>输入类型：0=按点（RunParam_By Point），1=按线（RunParam_Line）。</summary>
	public int InputType { get; set; }

	/// <summary>按点模式的输入点集（原厂 IN+0x00 指向的点数组，元素数 = IN+0x2c）。</summary>
	public IReadOnlyList<RotateCalculatePoint> Points { get; set; } = Array.Empty<RotateCalculatePoint>();

	/// <summary>按线模式的输入直线（原厂 IN+0x08/0x0c 起点、IN+0x10/0x14 终点）。</summary>
	public RotateCalculateLine Line { get; set; }

	/// <summary>旋转中心（原厂 IN+0x1c / IN+0x20，取数组第 0 个）。</summary>
	public float RotateCenterX { get; set; }
	public float RotateCenterY { get; set; }

	/// <summary>旋转角度（度，原厂 IN+0x24，取数组第 0 个）。</summary>
	public float Angle { get; set; }
}

/// <summary>模块输出（原厂 `CIMVSRotateCalculateModu::_ROTATE_CALCULATE_MODU_OUTPUT`）。</summary>
public sealed class RotateCalculateOutcome
{
	/// <summary>模块状态：1=计算成功，0=失败（原厂 ProcessAlg 写 this+0x15d94，ProcessOutput 先写 ModuStatus）。</summary>
	public int Status { get; set; }

	/// <summary>按点模式的旋转后点集（原厂 OUT+0x00）。</summary>
	public List<RotateCalculatePoint> OutPoints { get; } = new List<RotateCalculatePoint>();

	/// <summary>按线模式的旋转后直线（原厂 OUT+0x08…0x14）。</summary>
	public RotateCalculateLine OutLine { get; set; }

	/// <summary>回填的旋转中心（原厂 ProcessOutput 直接写输入中心，未参与变换）。</summary>
	public float RotateCenterX { get; set; }
	public float RotateCenterY { get; set; }
}

/// <summary>
/// 旋转计算（原厂 IMVSRotateCalculateModu，PE SHA256 5bb7f4dfaa80318f…）。
///
/// 公式证据：`CIMVSRotateCalculateModu::RotateAngleCalculate`（0x18001f040，导出序号 13）
/// 反编译为
///   rad = (float)((double)(angle / 180f) * PI)   // DIVSS 180f → CVTSS2SD → MULSD PI → CVTPD2PS
///   c = cosf(rad); s = sinf(rad)
///   outX = ((px - cx) * c - (py - cy) * s) + cx
///   outY = (s * (px - cx) + (py - cy) * c) + cy
/// 常量已按字节核对：0x180028e78 = float 180（00003443），0x180028e40 = double PI（182d4454fb210940）。
/// Y 轴向下坐标系下该式为数学正角（逆时针为正对应屏幕顺时针），实现原样保留，不做方向翻转。
///
/// 分支证据：`ProcessAlg`（0x18001f120）按 `this+0x15d98`（InputType）分派：
///   0 → 遍历输入点数组逐点调用 RotateAngleCalculate（数量 = IN+0x2c）；
///   1 → 只对直线起点、终点各调用一次。
/// 任一次调用返回非 0 即中断并把状态置 0；全部成功状态置 1。
/// </summary>
public static class RotateCalculateAlgorithm
{
	/// <summary>输入类型：按点（原厂 RunParam_By Point）。</summary>
	public const int InputTypePoint = 0;

	/// <summary>输入类型：按线（原厂 RunParam_Line）。</summary>
	public const int InputTypeLine = 1;

	/// <summary>角度绝对值上限（原厂 GetProcessInput 0x18001e770 中 `10000.0 &lt; angle || angle &lt; -10000.0` 即返回 0xE0000001）。</summary>
	public const float MaxAbsoluteAngle = 10000f;

	/// <summary>单点绕中心旋转（原厂 0x18001f040 的逐行等价实现）。</summary>
	public static void RotatePoint(float x, float y, float centerX, float centerY, float angle, out float outX, out float outY)
	{
		double radians = (double)(angle / 180f) * Math.PI;
		float radian = (float)radians;
		float cos = MathF.Cos(radian);
		float sin = MathF.Sin(radian);
		float dx = x - centerX;
		float dy = y - centerY;
		outX = (dx * cos - dy * sin) + centerX;
		outY = (sin * dx + dy * cos) + centerY;
	}

	/// <summary>
	/// 执行旋转：输入类型 0 逐点旋转，1 旋转直线两端点。
	/// 输入类型非法、角度越界（|angle| &gt; 10000）直接报错，不静默降级。
	/// </summary>
	public static RotateCalculateOutcome Run(RotateCalculateInput input)
	{
		if (input == null)
		{
			throw new ArgumentNullException(nameof(input));
		}
		if (MathF.Abs(input.Angle) > MaxAbsoluteAngle)
		{
			throw new InvalidOperationException(
				$"旋转计算角度 {input.Angle} 超出 ±{MaxAbsoluteAngle}：原厂 GetProcessInput(0x18001e770) 返回 0xE0000001");
		}
		RotateCalculateOutcome outcome = new RotateCalculateOutcome
		{
			Status = 1,
			RotateCenterX = input.RotateCenterX,
			RotateCenterY = input.RotateCenterY
		};
		if (input.InputType == InputTypePoint)
		{
			if (input.Points == null || input.Points.Count == 0)
			{
				throw new InvalidOperationException(
					"旋转计算按点模式没有输入点：原厂 GetProcessInput(0x18001e770) 读 PointX[0] 失败即返回错误");
			}
			foreach (RotateCalculatePoint point in input.Points)
			{
				RotatePoint(point.X, point.Y, input.RotateCenterX, input.RotateCenterY, input.Angle, out float outX, out float outY);
				outcome.OutPoints.Add(new RotateCalculatePoint(outX, outY));
			}
			return outcome;
		}
		if (input.InputType == InputTypeLine)
		{
			if (input.Line == null)
			{
				throw new InvalidOperationException(
					"旋转计算按线模式没有输入直线：原厂 GetProcessInput(0x18001e770) 读 LinePointStartX[0] 失败即返回错误");
			}
			RotatePoint(input.Line.StartX, input.Line.StartY, input.RotateCenterX, input.RotateCenterY, input.Angle, out float startX, out float startY);
			RotatePoint(input.Line.EndX, input.Line.EndY, input.RotateCenterX, input.RotateCenterY, input.Angle, out float endX, out float endY);
			outcome.OutLine = new RotateCalculateLine(startX, startY, endX, endY);
			return outcome;
		}
		throw new NotSupportedException(
			$"旋转计算输入类型 {input.InputType} 不受支持（0=按点、1=按线）");
	}
}
