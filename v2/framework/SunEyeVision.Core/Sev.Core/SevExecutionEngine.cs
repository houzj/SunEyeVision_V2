using System;
using System.Collections.Generic;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Log;

namespace SunEyeVision.Core;

/// <summary>
/// 托管执行器：原厂由平台服务端按方案/流程调度原生模块的 <c>Process</c>，
/// 本产品没有服务端，改由这里驱动托管模块的 <see cref="SevModule.ExecuteModule"/>。
///
/// 当前只做最小闭环：按模块 ID 顺序执行流程下的直属模块。
/// 模块之间的连线拓扑顺序尚未取证，多输入模块的依赖排序留给后续批次，不在这里臆造。
/// </summary>
internal static class SevExecutionEngine
{
	private static uint _executeCount;

	/// <summary>
	/// 执行整个流程；返回 false 表示对象图里没有该流程。
	/// <paramref name="isNormal"/> 为 false 表示某个模块执行失败（流程按 NG 上报，不抛到全局异常）。
	/// 失败时中止后续模块：原厂的失败传播与重试策略尚无证据，这里先不臆造。
	/// </summary>
	internal static bool ExecuteProcedure(uint processId, out bool isNormal)
	{
		isNormal = true;
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null)
		{
			return false;
		}
		SevModule target;
		if (!solution.AllModules.TryGetValue(processId, out target))
		{
			return false;
		}
		SevModuleSet set = target as SevModuleSet;
		if (set == null)
		{
			return false;
		}
		// 执行次数：原厂由服务端递增并随结果回传；这里在托管侧递增后同步给流程与各模块，
		// 模块写输出端口时带同一计数，显示侧据此判断值是否属于当前这次执行。
		_executeCount++;
		set.ExecuteCount = _executeCount;
		foreach (SevModule module in ChildrenOf(set))
		{
			module.ExecuteCount = _executeCount;
			try
			{
				module.ExecuteModule();
			}
			catch (Exception ex)
			{
				LogHelper.Error($"模块执行失败:{module.Name}({module.ID}) {ex.Message}\r\n{ex.StackTrace}");
				isNormal = false;
				break;
			}
		}
		return true;
	}

	/// <summary>执行单个模块；返回 false 表示对象图里没有该模块。</summary>
	internal static bool ExecuteSingleModule(uint moduleId)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null)
		{
			return false;
		}
		SevModule module;
		if (!solution.AllModules.TryGetValue(moduleId, out module))
		{
			return false;
		}
		module.ExecuteModule();
		return true;
	}

	/// <summary>
	/// 取容器下的直属模块。不能用 IChildren.Children —— 它是懒加载入口，会回头查平台节点树形成递归，
	/// 这里直接读扁平索引并按 Parent 归属过滤（与 SevCorePlatformBackend 取子节点同一口径）。
	/// </summary>
	private static List<SevModule> ChildrenOf(SevModuleSet set)
	{
		List<SevModule> result = new List<SevModule>();
		SevSolution solution = SevSolution.Instance;
		if (solution?.AllModules == null)
		{
			return result;
		}
		foreach (KeyValuePair<uint, SevModule> pair in solution.AllModules)
		{
			SevModule module = pair.Value;
			if (module != null && !object.ReferenceEquals(module, set) && object.ReferenceEquals(module.Parent, set))
			{
				result.Add(module);
			}
		}
		result.Sort((SevModule left, SevModule right) => left.ID.CompareTo(right.ID));
		return result;
	}
}
