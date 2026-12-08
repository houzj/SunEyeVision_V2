using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.IfBranchModule;

/// <summary>
/// 条件分支模块（原厂 Logic/IfBranchModule）。
///
/// 语义见 <see cref="IfBranchRuleLogic"/>：逐行判断订阅数据是否落在有效值范围，
/// 与行配置的 OK/NG 判断一致时把该行的执行模块 ID 收进 BranchMatch。
/// 结果按手册 13.14.1：ModuStatus（0=NG/1=OK）、BranchMatch（可执行分支模块 ID 列表）。
///
/// 路由缺口：原厂把 BranchMatch 里的模块 ID 交给执行层（VM_M_SetNextModuleListEx）实现 IFBRANCH 路由；
/// 本平台执行引擎没有该通道，本模块不伪造路由，只发布结果端口。
/// 条件数据来源：行条件名即动态输入端口名（原厂由 GetModuInputIOInfo 动态声明），
/// 端口不存在时该行按 NG 处理并照常发布结果。
/// </summary>
public class IfBranchModuleModule : SevModule
{
	private const string ConditionTextKey = "IfBranchText";

	public IfBranchModuleModule(object param)
		: base(param, "IfBranchModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		if (!TryGetParam(ConditionTextKey, out string text))
		{
			text = string.Empty;
		}
		List<IfBranchRule> rows = IfBranchRuleLogic.Parse(text);

		List<int> matched = IfBranchRuleLogic.Select(rows, ReadConditionValue);
		string branchMatch = IfBranchRuleLogic.FormatBranchMatch(matched);

		PublishOutputValue(Outputs["BranchMatch"], new object[] { branchMatch });
		// 原厂：命中列表非空 ModuStatus=1，否则 0（同分支模块口径）；引擎统一发布该端口。
		ReportedResultOk = matched.Count > 0;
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
