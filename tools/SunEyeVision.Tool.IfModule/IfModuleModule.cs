using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.IfModule;

/// <summary>
/// 条件检测模块（原厂 Logic/IfModule）。
///
/// 语义见 <see cref="IfConditionLogic"/>：按 LogicalMode（1=全部 / 2=任意）对逐项有效值范围判定汇总，
/// 发布手册 13.14.2 的六项结果：ModuStatus、StrResult（"OK"/"NG"）、NIfResult（1/0）、
/// IfItemResult（逐项 "OK"/"NG" 数组）、IfItemStatus（逐项 1/0 数组）、ModuRunTime。
///
/// 条件数据来源：行条件名即动态输入端口名（原厂由 GetModuInputIoInfo 动态声明，参数页添加行时建端口）；
/// 端口不存在或取不到值时该行判 NG 并照常发布结果，不中止整模块。
/// </summary>
public class IfModuleModule : SevModule
{
	private const string ConditionTextKey = "IFText";

	private const string LogicalModeKey = "LogicalMode";

	public IfModuleModule(object param)
		: base(param, "IfModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		int logicalMode = IfConditionLogic.ParseLogicalMode(
			TryGetParam(LogicalModeKey, out string modeText) ? modeText : null);
		if (!TryGetParam(ConditionTextKey, out string text))
		{
			text = string.Empty;
		}
		List<IfConditionRule> rows = IfConditionLogic.Parse(text);
		List<IfConditionOutcome> outcomes = IfConditionLogic.Evaluate(rows, ReadConditionValue);
		bool ok = IfConditionLogic.Aggregate(logicalMode, outcomes);

		string[] itemTexts = new string[outcomes.Count];
		int[] itemStatus = new int[outcomes.Count];
		for (int i = 0; i < outcomes.Count; i++)
		{
			itemTexts[i] = outcomes[i].Text;
			itemStatus[i] = outcomes[i].Status;
		}

		int result = ok ? 1 : 0;
		PublishOutputValue(Outputs["StrResult"], new object[] { ok ? IfConditionLogic.OkText : IfConditionLogic.NgText });
		PublishOutputValue(Outputs["NIfResult"], new object[] { result });
		// 手册 13.14.2：ModuStatus 与 NIfResult 同取条件汇总结果（1=OK / 0=NG）；引擎统一发布该端口。
		ReportedResultOk = result == 1;
		PublishOutputValue(Outputs["IfItemResult"], new object[] { itemTexts });
		PublishOutputValue(Outputs["IfItemStatus"], new object[] { itemStatus });
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	private (bool HasValue, double Value) ReadConditionValue(string portName)
	{
		SevIO io = Inputs[portName];
		if (io == null)
		{
			return (false, 0d);
		}
		object raw = io.GetValue(ExecuteCount, 0);
		if (raw is Array array)
		{
			raw = array.Length > 0 ? array.GetValue(0) : null;
		}
		switch (raw)
		{
			case int intValue:
				return (true, intValue);
			case long longValue:
				return (true, longValue);
			case float floatValue:
				return (true, floatValue);
			case double doubleValue:
				return (true, doubleValue);
			case bool boolValue:
				return (true, boolValue ? 1d : 0d);
			case string text:
				return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed)
					? (true, parsed)
					: (false, 0d);
			default:
				return (false, 0d);
		}
	}
}
