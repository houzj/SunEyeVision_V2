using System;
using System.Collections.Generic;
using System.Diagnostics;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.BranchStringCpmL;

/// <summary>
/// 分支字符模块（原厂 Logic/BranchStringCpmL）。
///
/// 语义见 <see cref="BranchStringRouteLogic"/>：按条件字符（OK/NG 等）匹配路线表，
/// 调试模式行不论是否匹配都执行；发布 BranchMatch（"ID{n};"，无命中 "No Module"）与
/// StringMatch（订阅到的条件字符，手册 13.14.4「分支条件字符」）。
///
/// 路由缺口：原厂把命中路线经 VM_M_SetNextModuleListEx 交给执行层；本平台执行引擎没有
/// IFBRANCH 分支路由，这里只发布结果，不伪造分支执行。
/// </summary>
public class BranchStringCpmLModule : SevModule
{
	private const string RouteTextKey = "ModuleInfoList";

	private const string InputKey = "StringA";

	public BranchStringCpmLModule(object param)
		: base(param, "BranchStringCpmL")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		string input = ReadInputString(InputKey);
		if (!TryGetParam(RouteTextKey, out string routeText))
		{
			routeText = string.Empty;
		}
		List<BranchStringRoute> rows = BranchStringRouteLogic.Parse(routeText);

		List<int> matched = BranchStringRouteLogic.Select(rows, input);
		string branchMatch = BranchStringRouteLogic.FormatBranchMatch(matched);

		PublishOutputValue(Outputs["StringMatch"], new object[] { input });
		PublishOutputValue(Outputs["BranchMatch"], new object[]
		{
			branchMatch.Length == 0 ? BranchStringRouteLogic.NoRouteText : branchMatch
		});
		// 原厂：命中列表非空 ModuStatus=1，否则 0（同 BranchModule_STD 口径）；引擎统一发布该端口。
		ReportedResultOk = matched.Count > 0;
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	private string ReadInputString(string inputName)
	{
		SevIO io = Inputs[inputName];
		if (io == null)
		{
			return string.Empty;
		}
		object raw = io.GetValue(ExecuteCount, 0);
		if (raw is Array array)
		{
			raw = array.Length > 0 ? array.GetValue(0) : null;
		}
		return raw as string ?? Convert.ToString(raw) ?? string.Empty;
	}
}
