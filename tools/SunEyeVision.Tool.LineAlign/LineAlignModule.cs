using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.LineAlign;

/// <summary>
/// 线对位模块（原厂 Calculation/IMVSLineAlignModu）。
///
/// 端口与参数声明沿用原厂包（IMVSLineAlignModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 原厂执行链：GetProcessInput(0x18000a2c0) → ProcessAlg(0x18000bf80) → ProcessOutput(0x18000c4c0)。
///   - GetProcessInput 逐个读 8 组端口，每组 8 个叶子：TargetLineStartPointX/Y{n}、TargetLineEndPointX/Y{n}、
///     ObjectLineStartPointX/Y{n}、ObjectLineEndPointX/Y{n}；同一组内各端口值个数必须一致且等于 1，
///     否则返回 -0x1fffffff（Can not find subscription value）。
///   - 声明的 TargetLineAngle{n} / ObjectLineAngle{n} 在 GetProcessInput 中「不读取」（函数只按 8 个端点名取值），
///     因此本模块同样不消费这两个可选端口。
///   - ProcessAlg 在行数 &lt;= 1 时返回 0xE0000001；否则逐对 AddAlignPairLine(object, target) 后 Run 一次。
///   - ProcessOutput 依次写 DeltaX（结果 +0x10）、DeltaY（+0x18）、DeltaTheta（+8）；
///     ModuStatus 直接取算法状态（1=OK），且状态不为 1 时只写 ModuStatus、不再写偏移量。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class LineAlignModule : SevModule
{
	/// <summary>最多 8 组线（AlgorithmTab.xml:4370 AddButton_LinePair MaxCount=8）。</summary>
	private const int MaxLineGroupCount = 8;

	private static readonly string[] TargetGroupNames =
	{
		"TargetLineInput1", "TargetLineInput2", "TargetLineInput3", "TargetLineInput4",
		"TargetLineInput5", "TargetLineInput6", "TargetLineInput7", "TargetLineInput8"
	};

	/// <summary>
	/// 对象线端口名逐字照抄原厂（注意第 2 组原厂拼写为 <c>ObjeectLineInput2</c>，
	/// 见 modules/Calculation/IMVSLineAlignModu/IMVSLineAlignModu.xml:82，不能改成 ObjectLineInput2，否则端口对不上）。
	/// </summary>
	private static readonly string[] ObjectGroupNames =
	{
		"ObjectLineInput1", "ObjeectLineInput2", "ObjectLineInput3", "ObjectLineInput4",
		"ObjectLineInput5", "ObjectLineInput6", "ObjectLineInput7", "ObjectLineInput8"
	};

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public LineAlignModule(object param)
		: base(param, "IMVSLineAlignModu")
	{
	}

	public override void ExecuteModule()
	{
		List<LineAlignLine> objectLines = new List<LineAlignLine>();
		List<LineAlignLine> targetLines = new List<LineAlignLine>();

		for (int index = 0; index < MaxLineGroupCount; index++)
		{
			int number = index + 1;
			LineAlignLine? target = ReadGroup(TargetGroupNames[index], "TargetLine", number, "目标线");
			LineAlignLine? @object = ReadGroup(ObjectGroupNames[index], "ObjectLine", number, "对象线");

			if (target.HasValue != @object.HasValue)
			{
				throw new InvalidOperationException(
					$"线对位第 {number} 组只连接了{(target.HasValue ? "目标线" : "对象线")}：" +
					"原厂 GetProcessInput(0x18000a2c0) 要求同一组的目标线与对象线成对出现，否则返回 -0x1fffffff。");
			}

			if (!target.HasValue)
			{
				continue;
			}

			targetLines.Add(target.Value);
			objectLines.Add(@object.Value);
		}

		int alignMode = ReadAlignMode();
		LineAlignOutcome outcome = LineAlignAlgorithm.Run(
			new LineAlignInput(objectLines, targetLines, alignMode));

		PublishOutputValue(RequireOutput("DeltaX"), new object[] { (float)outcome.DeltaX });
		PublishOutputValue(RequireOutput("DeltaY"), new object[] { (float)outcome.DeltaY });
		PublishOutputValue(RequireOutput("DeltaTheta"), new object[] { (float)outcome.DeltaTheta });

		// 原厂 ProcessAlg(0x18000bf80) 成功即把状态置 1（OK），ProcessOutput 只在状态为 1 时写偏移量。
		ReportedResultOk = true;
	}

	/// <summary>
	/// 读一组线（4 个端点叶子）。整组都无值视为未连接（返回 null）；
	/// 部分有值按原厂口径报错（同一组内各端口值个数必须一致且为 1）。
	/// </summary>
	private LineAlignLine? ReadGroup(string groupName, string linePrefix, int number, string displayName)
	{
		SevIO group = Inputs[groupName] ?? throw new InvalidOperationException(
			$"线对位缺少输入端口 {groupName}（检查 IMVSLineAlignModu.xml 声明）");

		string startPoint = linePrefix + "StartPoint" + number.ToString(CultureInfo.InvariantCulture);
		string endPoint = linePrefix + "EndPoint" + number.ToString(CultureInfo.InvariantCulture);
		string x = "X" + number.ToString(CultureInfo.InvariantCulture);
		string y = "Y" + number.ToString(CultureInfo.InvariantCulture);

		double? startX = ReadLeaf(group, startPoint, "StartPoint" + x, displayName);
		double? startY = ReadLeaf(group, startPoint, "StartPoint" + y, displayName);
		double? endX = ReadLeaf(group, endPoint, "EndPoint" + x, displayName);
		double? endY = ReadLeaf(group, endPoint, "EndPoint" + y, displayName);

		int present = (startX.HasValue ? 1 : 0) + (startY.HasValue ? 1 : 0) + (endX.HasValue ? 1 : 0) + (endY.HasValue ? 1 : 0);
		if (present == 0)
		{
			return null;
		}

		if (present != 4)
		{
			throw new InvalidOperationException(
				$"线对位第 {number} 组{displayName}只有 {present}/4 个端点有值：" +
				"原厂 GetProcessInput(0x18000a2c0) 要求同组各端口值个数一致，否则返回 -0x1fffffff。");
		}

		return new LineAlignLine(startX.Value, startY.Value, endX.Value, endY.Value);
	}

	/// <summary>读一个端点叶子（组合端口下的标量）。无值返回 null；值个数不为 1 按原厂口径报错。</summary>
	private double? ReadLeaf(SevIO group, string pointName, string leafName, string displayName)
	{
		SevIO point = group.Children[pointName] ?? throw new InvalidOperationException(
			$"线对位缺少输入端口 {group.Name}/{pointName}（检查 IMVSLineAlignModu.xml 声明）");
		SevIO leaf = point.Children[leafName] ?? throw new InvalidOperationException(
			$"线对位缺少输入端口 {group.Name}/{pointName}/{leafName}（检查 IMVSLineAlignModu.xml 声明）");

		object value = leaf.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return null;
		}

		if (value is Array array)
		{
			if (array.Length != 1)
			{
				throw new InvalidOperationException(
					$"线对位输入 {leafName} 本次有 {array.Length} 个值：" +
					"原厂 GetProcessInput(0x18000a2c0) 要求每个端口值个数为 1，否则返回 -0x1fffffff。");
			}

			value = array.GetValue(0);
			if (value == null)
			{
				return null;
			}
		}

		double result = Convert.ToDouble(value, CultureInfo.InvariantCulture);
		if (double.IsNaN(result) || double.IsInfinity(result))
		{
			throw new InvalidOperationException(
				$"线对位输入 {displayName}/{leafName} 为非法数值（NaN/Inf）。");
		}

		return result;
	}

	/// <summary>读对位形状参数（原厂 Algorithm.xml AlignMode 默认 1 = 闭口；AlgorithmTab.xml:4378-4393）。</summary>
	private int ReadAlignMode()
	{
		if (!TryGetParam("AlignMode", out string text) || string.IsNullOrWhiteSpace(text))
		{
			return LineAlignMode.Close;
		}

		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int mode))
		{
			throw new InvalidOperationException(
				$"线对位参数 AlignMode 的值「{text}」不是整数（原厂取值为 0=开口、1=闭口）。");
		}

		if (mode != LineAlignMode.Open && mode != LineAlignMode.Close)
		{
			throw new InvalidOperationException(
				$"线对位参数 AlignMode={mode} 越界（原厂取值为 0=开口、1=闭口）。");
		}

		return mode;
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"线对位缺少输出端口 {portName}（检查 IMVSLineAlignModu.xml 声明）");
	}
}
