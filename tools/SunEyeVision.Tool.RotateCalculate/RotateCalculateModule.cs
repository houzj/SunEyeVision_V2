using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.RotateCalculate;

/// <summary>
/// 旋转计算模块（原厂 Calculation/IMVSRotateCalculateModu）。
///
/// 端口与参数声明沿用原厂包（IMVSRotateCalculateModu.xml / …Algorithm.xml / …AlgorithmTab.xml / …Display.xml）。
/// 执行链（原厂 Process 0x18001fc60）：
///   GetProcessInput(0x18001e770) → ProcessAlg(0x18001f120) → ProcessOutput(0x18001f470)。
/// 输入类型由 Algorithm.xml 的 InputType 决定：0=按点（逐点旋转），1=按线（旋转两端点）。
/// 按点模式读 Input Point/PointX、PointY 的全部元素；X 与 Y 元素数不一致时原厂返回 0xE000050E（-0x1FFFFAF2）。
/// 旋转中心与角度只取数组第 0 个（原厂 VM_M_GetFloat 索引 0），批量输入不参与。
/// 角度绝对值 &gt; 10000 原厂返回 0xE0000001；本模块同样报错，不钳位、不静默。
/// 输出写入顺序照原厂 ProcessOutput：ModuStatus → InOutRotatePointX/Y →（按点）逐点
/// InOutPointX/Y + OutPointX/Y →（按线）InOutLinePointStartX/Y、EndX/Y + OutLineStartPointX/Y、EndPointX/Y。
/// 原厂状态非 1 时除 ModuStatus 与运行时间外不写任何结果端口；本模块计算成功才写，失败直接抛错。
/// 原厂 ProcessAlg 自己算运行时间并写结果结构 +0x28，由 ProcessOutput 交给 SetModuleRuntimeInfo；
/// 平台结果上报仍会按执行耗时写 ModuRunTime（已知平台级覆盖缺口），本模块照既有工具口径发布该端口。
/// </summary>
public class RotateCalculateModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public RotateCalculateModule(object param)
		: base(param, "IMVSRotateCalculateModu")
	{
	}

	public override void ExecuteModule()
	{
		ValidateImageInputIntegrity(); // InputImage 声明为 IsForce，按原厂 GetInputImage 口径校验完整性
		int inputType = ParseEnum("InputType");
		RotateCalculateInput input = new RotateCalculateInput
		{
			InputType = inputType,
			RotateCenterX = ReadScalar("RotateCenter", "RotatePointX", "旋转中心 X"),
			RotateCenterY = ReadScalar("RotateCenter", "RotatePointY", "旋转中心 Y"),
			Angle = ReadScalar(null, "Angle", "旋转角度")
		};

		if (inputType == RotateCalculateAlgorithm.InputTypePoint)
		{
			input.Points = ReadPoints();
		}
		else if (inputType == RotateCalculateAlgorithm.InputTypeLine)
		{
			input.Line = ReadLine();
		}

		long started = Stopwatch.GetTimestamp();
		RotateCalculateOutcome outcome = RotateCalculateAlgorithm.Run(input);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(input, outcome, runTime);
	}

	/// <summary>
	/// 读按点模式的点集：原厂 GetProcessInput 先读 PointX[0]、PointY[0] 取得元素数并比较，
	/// 数量不等返回 0xE000050E；随后按索引逐个读入（0x18001e770）。
	/// </summary>
	private IReadOnlyList<RotateCalculatePoint> ReadPoints()
	{
		SevIO group = Inputs["Input Point"] ?? throw new InvalidOperationException(
			"旋转计算缺少输入端口 Input Point（检查 IMVSRotateCalculateModu.xml 声明）");
		SevIO xs = group.Children["PointX"] ?? throw new InvalidOperationException(
			"旋转计算缺少输入端口 Input Point/PointX（检查 IMVSRotateCalculateModu.xml 声明）");
		SevIO ys = group.Children["PointY"] ?? throw new InvalidOperationException(
			"旋转计算缺少输入端口 Input Point/PointY（检查 IMVSRotateCalculateModu.xml 声明）");
		int count = xs.GetValueCount();
		int yCount = ys.GetValueCount();
		if (count != yCount)
		{
			throw new InvalidOperationException(
				$"旋转计算输入点数量不一致：PointX={count}、PointY={yCount}，原厂 GetProcessInput(0x18001e770) 返回 0xE000050E");
		}
		if (count == 0)
		{
			throw new InvalidOperationException(
				"旋转计算按点模式输入点为空：原厂 GetProcessInput(0x18001e770) 读 PointX[0] 失败即返回错误");
		}
		List<RotateCalculatePoint> points = new List<RotateCalculatePoint>(count);
		for (int i = 0; i < count; i++)
		{
			points.Add(new RotateCalculatePoint(
				ReadElement(xs, i, "输入点 X"),
				ReadElement(ys, i, "输入点 Y")));
		}
		return points;
	}

	/// <summary>
	/// 读按线模式的直线：原厂 GetProcessInput 依次读 LinePointStartX/Y、LinePointEndX/Y（索引 0）。
	/// </summary>
	private RotateCalculateLine ReadLine()
	{
		SevIO group = Inputs["Input Line"] ?? throw new InvalidOperationException(
			"旋转计算缺少输入端口 Input Line（检查 IMVSRotateCalculateModu.xml 声明）");
		SevIO start = group.Children["LineStartPoint"] ?? throw new InvalidOperationException(
			"旋转计算缺少输入端口 Input Line/LineStartPoint（检查 IMVSRotateCalculateModu.xml 声明）");
		SevIO end = group.Children["LineEndPoint"] ?? throw new InvalidOperationException(
			"旋转计算缺少输入端口 Input Line/LineEndPoint（检查 IMVSRotateCalculateModu.xml 声明）");
		return new RotateCalculateLine(
			ReadLeaf(start, "LinePointStartX", "直线起点 X"),
			ReadLeaf(start, "LinePointStartY", "直线起点 Y"),
			ReadLeaf(end, "LinePointEndX", "直线终点 X"),
			ReadLeaf(end, "LinePointEndY", "直线终点 Y"));
	}

	/// <summary>
	/// 回填输出（顺序照原厂 ProcessOutput 0x18001f470）。
	/// </summary>
	private void PublishResult(RotateCalculateInput input, RotateCalculateOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1=通过（下文 if (Status != 1) 分支即 NG）；ModuStatus 端口由引擎统一发布。
		ReportedResultOk = outcome.Status == 1;
		if (outcome.Status != 1)
		{
			return;
		}

		SevIO inOutCenter = RequireOutput("InOutRotateCenter");
		PublishOutputValue(inOutCenter.Children["InOutRotatePointX"], new object[] { (float)outcome.RotateCenterX });
		PublishOutputValue(inOutCenter.Children["InOutRotatePointY"], new object[] { (float)outcome.RotateCenterY });

		if (input.InputType == RotateCalculateAlgorithm.InputTypePoint)
		{
			SevIO inOutGroup = RequireOutput("InputOut Point");
			SevIO inOutX = inOutGroup.Children["InOutPointX"] ?? throw new InvalidOperationException(
				"旋转计算缺少输出端口 InputOut Point/InOutPointX（检查 IMVSRotateCalculateModu.xml 声明）");
			SevIO inOutY = inOutGroup.Children["InOutPointY"] ?? throw new InvalidOperationException(
				"旋转计算缺少输出端口 InputOut Point/InOutPointY（检查 IMVSRotateCalculateModu.xml 声明）");
			SevIO outGroup = RequireOutput("OutPoint");
			SevIO outX = outGroup.Children["OutPointX"] ?? throw new InvalidOperationException(
				"旋转计算缺少输出端口 OutPoint/OutPointX（检查 IMVSRotateCalculateModu.xml 声明）");
			SevIO outY = outGroup.Children["OutPointY"] ?? throw new InvalidOperationException(
				"旋转计算缺少输出端口 OutPoint/OutPointY（检查 IMVSRotateCalculateModu.xml 声明）");

			int count = input.Points.Count;
			object[] inputXs = new object[count];
			object[] inputYs = new object[count];
			object[] outXs = new object[count];
			object[] outYs = new object[count];
			for (int i = 0; i < count; i++)
			{
				inputXs[i] = input.Points[i].X;
				inputYs[i] = input.Points[i].Y;
				outXs[i] = outcome.OutPoints[i].X;
				outYs[i] = outcome.OutPoints[i].Y;
			}
			PublishOutputValue(inOutX, inputXs);
			PublishOutputValue(inOutY, inputYs);
			PublishOutputValue(outX, outXs);
			PublishOutputValue(outY, outYs);
			return;
		}

		SevIO inOutLine = RequireOutput("InputOut Line");
		SevIO inOutStart = inOutLine.Children["InOutLineStartPoint"] ?? throw new InvalidOperationException(
			"旋转计算缺少输出端口 InputOut Line/InOutLineStartPoint（检查 IMVSRotateCalculateModu.xml 声明）");
		SevIO inOutEnd = inOutLine.Children["InOutLineEndPoint"] ?? throw new InvalidOperationException(
			"旋转计算缺少输出端口 InputOut Line/InOutLineEndPoint（检查 IMVSRotateCalculateModu.xml 声明）");
		PublishOutputValue(inOutStart.Children["InOutLinePointStartX"], new object[] { (float)input.Line.StartX });
		PublishOutputValue(inOutStart.Children["InOutLinePointStartY"], new object[] { (float)input.Line.StartY });
		PublishOutputValue(inOutEnd.Children["InOutLinePointEndX"], new object[] { (float)input.Line.EndX });
		PublishOutputValue(inOutEnd.Children["InOutLinePointEndY"], new object[] { (float)input.Line.EndY });

		SevIO outLine = RequireOutput("OutLine");
		SevIO outStart = outLine.Children["OutLineStartPoint"] ?? throw new InvalidOperationException(
			"旋转计算缺少输出端口 OutLine/OutLineStartPoint（检查 IMVSRotateCalculateModu.xml 声明）");
		SevIO outEnd = outLine.Children["OutLineEndPoint"] ?? throw new InvalidOperationException(
			"旋转计算缺少输出端口 OutLine/OutLineEndPoint（检查 IMVSRotateCalculateModu.xml 声明）");
		PublishOutputValue(outStart.Children["OutLineStartPointX"], new object[] { (float)outcome.OutLine.StartX });
		PublishOutputValue(outStart.Children["OutLineStartPointY"], new object[] { (float)outcome.OutLine.StartY });
		PublishOutputValue(outEnd.Children["OutLineEndPointX"], new object[] { (float)outcome.OutLine.EndX });
		PublishOutputValue(outEnd.Children["OutLineEndPointY"], new object[] { (float)outcome.OutLine.EndY });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"旋转计算缺少输出端口 {portName}（检查 IMVSRotateCalculateModu.xml 声明）");
	}

	/// <summary>读标量端口（索引 0）：原厂 VM_M_GetFloat(name,0,…)，无值即返回错误码。</summary>
	private float ReadScalar(string groupName, string leafName, string displayName)
	{
		SevIO port;
		if (groupName == null)
		{
			port = Inputs[leafName] ?? throw new InvalidOperationException(
				$"旋转计算缺少输入端口 {leafName}（检查 IMVSRotateCalculateModu.xml 声明）");
		}
		else
		{
			SevIO group = Inputs[groupName] ?? throw new InvalidOperationException(
				$"旋转计算缺少输入端口 {groupName}（检查 IMVSRotateCalculateModu.xml 声明）");
			port = group.Children[leafName] ?? throw new InvalidOperationException(
				$"旋转计算缺少输入端口 {groupName}/{leafName}（检查 IMVSRotateCalculateModu.xml 声明）");
		}
		return ReadElement(port, 0, displayName);
	}

	private float ReadLeaf(SevIO group, string leafName, string displayName)
	{
		SevIO leaf = group.Children[leafName] ?? throw new InvalidOperationException(
			$"旋转计算缺少输入端口 {group.Name}/{leafName}（检查 IMVSRotateCalculateModu.xml 声明）");
		return ReadElement(leaf, 0, displayName);
	}

	private float ReadElement(SevIO port, int index, string displayName)
	{
		object value = port.GetValue(ExecuteCount, index);
		if (value == null)
		{
			throw new InvalidOperationException(
				$"旋转计算输入 {displayName} 本次执行无值（原厂 GetProcessInput(0x18001e770) 读取失败即返回错误码）");
		}
		return Convert.ToSingle(value, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 读枚举参数：Algorithm.xml 的 DefaultValue 与参数页 EnumEntry 的 Value 都是 <c>0x0</c>/<c>0x1</c> 形态，
	/// 带 <c>0x</c> 前缀按十六进制解析。
	/// </summary>
	private int ParseEnum(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"旋转计算缺少参数 {key}（检查 IMVSRotateCalculateModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"旋转计算参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
