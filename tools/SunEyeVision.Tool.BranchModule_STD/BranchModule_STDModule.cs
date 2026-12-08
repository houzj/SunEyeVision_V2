using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.BranchModule_STD;

/// <summary>
/// 分支模块（原厂 Logic/BranchModule_STD）。
///
/// 执行语义见 <see cref="BranchRouteLogic"/>（原生 FUN_1800078f0，0x1800078f0）。
/// 参数：IndexUserSet（按值/按位）+ ModuleInfoList（"{模块ID}#{条件输入值}$"）。
///
/// 路由缺口：原厂用 VM_M_SetNextModuleListEx 把命中项交给执行层做 IFBRANCH 路由，
/// 本平台执行引擎没有该通道（framework 全树无 IfBranch/NextModuleList 语义），
/// 因此本模块只发布 BranchMatch（"ID{n};" 列表）/ outputint / ModuStatus，
/// 真正“只跑命中的后置模块”需要主线在执行层补分支路由，不能在本包装成已实现。
/// </summary>
public class BranchModule_STDModule : SevModule
{
	private const string RouteTextKey = "ModuleInfoList";

	private const string IndexModeKey = "IndexUserSet";

	private const string InputKey = "inputint";

	public BranchModule_STDModule(object param)
		: base(param, "BranchModule_STD")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		int indexMode = ReadIndexMode();
		if (!TryGetParam(RouteTextKey, out string routeText))
		{
			routeText = string.Empty;
		}
		List<BranchRoute> rows = BranchRouteLogic.Parse(routeText);

		if (!TryReadInputInt(InputKey, out int input) || rows.Count == 0)
		{
			// 原厂此分支清空路由后直接返回（不写结果端口）；本平台没有路由通道，
			// 按结果端口的原厂默认值发布空路线 + NG，避免沿用上一轮结果。
			PublishOutputValue(Outputs["BranchMatch"], new object[] { string.Empty });
			PublishOutputValue(Outputs["outputint"], new object[] { input });
			// 原厂此分支命中列表为空 → ModuStatus=0（BranchRouteLogic 取证）；引擎统一发布该端口，这里只自报。
			ReportedResultOk = false;
			watch.Stop();
			PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
			return;
		}

		List<uint> nextModuleIds = ReadNextModuleIds();
		List<int> matched = BranchRouteLogic.Select(indexMode, rows, input, nextModuleIds);
		string branchMatch = BranchRouteLogic.FormatBranchMatch(matched);

		PublishOutputValue(Outputs["BranchMatch"], new object[]
		{
			branchMatch.Length == 0 ? BranchRouteLogic.NoRouteText : branchMatch
		});
		// outputint 原厂回写读到的条件输入值（传输标志，手册 13.14.3「模块结果」）。
		PublishOutputValue(Outputs["outputint"], new object[] { input });
		// 原厂：命中列表非空 ModuStatus=1，否则 0（BranchRouteLogic 取证）；引擎统一发布该端口，这里只自报。
		ReportedResultOk = matched.Count > 0;
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	private int ReadIndexMode()
	{
		if (TryGetParam(IndexModeKey, out string text)
			&& int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int mode))
		{
			return mode;
		}
		return BranchRouteLogic.IndexByValue;
	}

	/// <summary>后置模块 ID 列表（原厂 VM_M_GetNextModuleListEx 同语义）。</summary>
	private List<uint> ReadNextModuleIds()
	{
		List<uint> ids = new List<uint>();
		IList nextModules = GetNextModules();
		if (nextModules == null)
		{
			return ids;
		}
		foreach (object item in nextModules)
		{
			if (item is SevModule module && module != null)
			{
				ids.Add(module.ID);
			}
		}
		return ids;
	}

	private bool TryReadInputInt(string inputName, out int value)
	{
		value = 0;
		SevIO io = Inputs[inputName];
		if (io == null)
		{
			return false;
		}
		object raw = io.GetValue(ExecuteCount, 0);
		if (raw is Array array)
		{
			raw = array.Length > 0 ? array.GetValue(0) : null;
		}
		switch (raw)
		{
			case null:
				return false;
			case int intValue:
				value = intValue;
				return true;
			case long longValue:
				value = (int)longValue;
				return true;
			case float floatValue:
				value = (int)floatValue;
				return true;
			case double doubleValue:
				value = (int)doubleValue;
				return true;
			case bool boolValue:
				value = boolValue ? 1 : 0;
				return true;
			case string text:
				return int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
			default:
				try
				{
					value = Convert.ToInt32(raw, CultureInfo.InvariantCulture);
					return true;
				}
				catch (InvalidCastException)
				{
					return false;
				}
				catch (FormatException)
				{
					return false;
				}
				catch (OverflowException)
				{
					return false;
				}
		}
	}
}
