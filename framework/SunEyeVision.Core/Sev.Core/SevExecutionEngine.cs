using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>
/// 托管执行器：原厂由平台服务端按方案/流程调度原生模块的 <c>Process</c>，
/// 本产品没有服务端，改由这里驱动托管模块的 <see cref="SevModule.ExecuteModule"/>。
///
/// 执行模型（按原厂实测语义）：
/// ① 依赖只来自连线（PreModules），全局变量绑定不建依赖边；
/// ② 就绪模块并行执行（波次），扇入节点等所有前驱完成；
/// ③ 禁用节点递归跳过其下游整支路；
/// ④ 组（SevModuleSet）作为作用域：先执行组内子模块，再标记组完成；
/// ⑤ 单个模块失败不阻断其他分支（StopWhenNG 默认关），流程整体按 NG 上报；
/// ⑥ 回填模块耗时/算法耗时，流程耗时取实际墙钟（并行即关键路径）。
///
/// 执行前校验 CheckBeforeRun 尚未接入（需要 UI 错误通道），见框架能力清单 E1。
/// </summary>
internal static class SevExecutionEngine
{
	private static uint _executeCount;

	/// <summary>一次执行的共享状态（嵌套作用域共享同一个正常标记）。</summary>
	private sealed class RunContext
	{
		public bool IsNormal = true;

		public uint ExecuteCount;
	}

	/// <summary>
	/// 执行整个流程；返回 false 表示对象图里没有该流程或依赖成环。
	/// </summary>
	internal static bool ExecuteProcedure(uint processId, out bool isNormal, out uint executeCount)
	{
		isNormal = true;
		executeCount = 0;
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

		_executeCount++;
		RunContext context = new RunContext
		{
			ExecuteCount = _executeCount
		};
		set.ExecuteCount = _executeCount;
		executeCount = _executeCount;

		Stopwatch total = Stopwatch.StartNew();
		bool ok = ExecuteScope(set, context);
		total.Stop();
		isNormal = context.IsNormal;
		LogHelper.Info($"流程执行结束:{set.Name}({set.ID}) 耗时={total.Elapsed.TotalMilliseconds:F2}ms 正常={isNormal}");
		return ok;
	}

	/// <summary>
	/// 执行一个作用域（流程或组）：按连线依赖分波次并行执行。
	/// </summary>
	private static bool ExecuteScope(SevModuleSet set, RunContext context)
	{
		List<SevModule> modules = ChildrenOf(set);
		if (modules.Count == 0)
		{
			return true;
		}

		HashSet<uint> scope = new HashSet<uint>(modules.Select(m => m.ID));
		Dictionary<uint, int> indegree = modules.ToDictionary(m => m.ID, m => 0);
		Dictionary<uint, List<SevModule>> successors = modules.ToDictionary(m => m.ID, m => new List<SevModule>());

		foreach (SevModule module in modules)
		{
			foreach (SevModule pre in module.PreModules)
			{
				if (pre != null && scope.Contains(pre.ID))
				{
					indegree[module.ID]++;
					successors[pre.ID].Add(module);
				}
			}
		}

		HashSet<uint> skipped = CollectForbiddenSubtree(modules, successors);
		HashSet<uint> completed = new HashSet<uint>();
		int guard = 0;

		while (completed.Count < modules.Count)
		{
			if (++guard > modules.Count + 8)
			{
				LogHelper.Error($"执行依赖成环:{set.Name}({set.ID})");
				context.IsNormal = false;
				return false;
			}

			List<SevModule> ready = modules
				.Where(m => !completed.Contains(m.ID) && indegree[m.ID] == 0)
				.ToList();
			if (ready.Count == 0)
			{
				LogHelper.Error($"执行依赖成环（无就绪节点）:{set.Name}({set.ID})");
				context.IsNormal = false;
				return false;
			}

			List<Task> tasks = new List<Task>();
			foreach (SevModule module in ready)
			{
				SevModule local = module;
				bool isSkipped = skipped.Contains(local.ID);
				tasks.Add(Task.Run(() => ExecuteOne(local, context, isSkipped)));
			}
			Task.WaitAll(tasks.ToArray());

			foreach (SevModule module in ready)
			{
				completed.Add(module.ID);
				foreach (SevModule next in successors[module.ID])
				{
					indegree[next.ID]--;
				}
			}
		}
		return true;
	}

	/// <summary>执行单个节点：组递归成作用域，普通模块调 ExecuteModule。</summary>
	private static void ExecuteOne(SevModule module, RunContext context, bool skipped)
	{
		module.ExecuteCount = context.ExecuteCount;
		if (skipped)
		{
			// 禁用支路：不执行，也不回填 OK/NG（保留原有状态显示）。
			return;
		}

		Stopwatch watch = Stopwatch.StartNew();
		try
		{
			SevModuleSet group = module as SevModuleSet;
			if (group != null)
			{
				ExecuteScope(group, context);
				watch.Stop();
				// 组是容器：模块耗时为子模块聚合，算法耗时为 0。
				ReportModuleState(module, true, watch.Elapsed.TotalMilliseconds, isGroup: true);
			}
			else
			{
				module.ExecuteModule();
				watch.Stop();
				ReportModuleState(module, true, watch.Elapsed.TotalMilliseconds, isGroup: false);
			}
			module.RecordExecution();
		}
		catch (Exception ex)
		{
			watch.Stop();
			ReportModuleState(module, false, watch.Elapsed.TotalMilliseconds, isGroup: module is SevModuleSet);
			LogHelper.Error($"模块执行失败:{module.Name}({module.ID}) {ex.Message}\r\n{ex.StackTrace}");
			// 原厂实测：单模块 NG 不阻断其他分支；StopWhenNG 默认关。
			context.IsNormal = false;
		}
	}

	/// <summary>禁用的节点连同其下游整支路一起跳过（原厂实测）。</summary>
	private static HashSet<uint> CollectForbiddenSubtree(List<SevModule> modules, Dictionary<uint, List<SevModule>> successors)
	{
		HashSet<uint> skipped = new HashSet<uint>();
		Queue<SevModule> queue = new Queue<SevModule>(modules.Where(m => m.IsForbidden));
		while (queue.Count > 0)
		{
			SevModule current = queue.Dequeue();
			if (!skipped.Add(current.ID))
			{
				continue;
			}
			foreach (SevModule next in successors[current.ID])
			{
				queue.Enqueue(next);
			}
		}
		return skipped;
	}

	/// <summary>
	/// 上报模块执行状态（节点状态条 + 模块/算法耗时）。
	/// nModuProcessStatus=0 正常结束、nModuleStatus=1 为 OK；失败用 1/0。
	/// </summary>
	private static void ReportModuleState(SevModule module, bool ok, double milliseconds, bool isGroup)
	{
		float elapsed = (float)milliseconds;
		module.SetModuleState(new ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO
		{
			nModuleID = module.ID,
			nModuProcessStatus = ok ? 0u : 1u,
			nModuleStatus = ok ? 1u : 0u,
			fModuleTime = elapsed,
			fAlgorithmTime = isGroup ? 0f : elapsed,
			fProcessTime = elapsed
		});
		module.PublishFrameworkOutput("ModuStatus", new object[] { ok ? 1 : 0 });
		module.PublishFrameworkOutput("ModuRunTime", new object[] { elapsed });
	}

	/// <summary>
	/// 执行单个模块（参数页「执行」通道）。
	/// </summary>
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

		_executeCount++;
		module.ExecuteCount = _executeCount;
		uint executeCount = _executeCount;
		Stopwatch watch = Stopwatch.StartNew();
		try
		{
			module.ExecuteModule();
			watch.Stop();
			ReportModuleState(module, true, watch.Elapsed.TotalMilliseconds, isGroup: false);
			module.RecordExecution();
			return true;
		}
		catch (Exception ex)
		{
			watch.Stop();
			ReportModuleState(module, false, watch.Elapsed.TotalMilliseconds, isGroup: false);
			LogHelper.Error($"模块执行失败:{module.Name}({module.ID}) {ex.Message} | {ex.StackTrace}");
			throw;
		}
		finally
		{
			module.OnModuleResultCallBack(null, executeCount);
		}
	}

	/// <summary>
	/// 取容器下的直属模块（扁平索引按 Parent 过滤，避免懒加载递归）。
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
