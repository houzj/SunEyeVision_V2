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

		// 执行计数是「流程内」递增（原厂 nExecuteCount 随流程回传），不是跨流程共享的序号。
		executeCount = set.ExecuteCount + 1;
		RunContext context = new RunContext
		{
			ExecuteCount = executeCount
		};
		set.ExecuteCount = executeCount;

		// 原厂服务端在执行开始时推 nWorkStatus=1：界面进入运行态，并按 IsClearLastExecuteResult
		// 清掉上一轮结果值。本产品没有服务端，在 seam 层补同一回调（不涉及运行等待标志，
		// 等待由执行结束的 ReportIdle 释放）。
		ReportBusy(processId, executeCount);

		Stopwatch total = Stopwatch.StartNew();
		bool ok = ExecuteScope(set, context);
		total.Stop();
		isNormal = context.IsNormal;
		LogHelper.Info($"流程执行结束:{set.Name}({set.ID}) 第{executeCount}次 耗时={total.Elapsed.TotalMilliseconds:F2}ms 正常={isNormal}");
		return ok;
	}

	/// <summary>上报流程「忙碌」工作状态（原厂执行开始由服务端推送）。</summary>
	private static void ReportBusy(uint processId, uint executeCount)
	{
		try
		{
			SevSolution.MProcessManager_OnWorkStatusCallBack(new ImvsSdkDefine.IMVS_MODULE_WORK_STAUS
			{
				nWorkStatus = 1u,
				nProcessID = processId,
				nExecuteCount = executeCount,
				nIsExecuteNormal = 1u,
				strReCommand = new byte[16],
				nReserved = new uint[3]
			});
		}
		catch (Exception ex)
		{
			LogHelper.Error($"上报流程忙碌状态失败:{processId} {ex.Message}");
		}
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
				// 组是容器：自身算法耗时为 0，模块耗时为子模块聚合；
				// 组的 OK/NG 必须反映「组内」结果，不能一律报 OK。
				bool okBeforeGroup = context.IsNormal;
				ExecuteScope(group, context);
				watch.Stop();
				bool groupOk = okBeforeGroup ? context.IsNormal : true;
				ReportModuleState(module, groupOk, watch.Elapsed.TotalMilliseconds, isGroup: true, context.ExecuteCount, isSelfExecute: false);
			}
			else
			{
				module.ExecuteModule();
				watch.Stop();
				ReportModuleState(module, true, watch.Elapsed.TotalMilliseconds, isGroup: false, context.ExecuteCount, isSelfExecute: false);
			}
			module.RecordExecution();
		}
		catch (Exception ex)
		{
			watch.Stop();
			ReportModuleState(module, false, watch.Elapsed.TotalMilliseconds, isGroup: module is SevModuleSet, context.ExecuteCount, isSelfExecute: false);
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
	/// 上报模块执行状态（节点状态条 + 模块/算法耗时），并回调模块结果。
	/// nModuProcessStatus=0 正常结束、nModuleStatus=1 为 OK；失败用 1/0。
	/// 回调载荷的 bIsSelfExecute：流程执行 0、参数页单模块自执行 1（原厂语义，UI 据此决定是否做渲染交换）。
	/// </summary>
	private static void ReportModuleState(SevModule module, bool ok, double milliseconds, bool isGroup, uint executeCount, bool isSelfExecute)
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

		// 原厂由服务端回传结果列表；本产品数据已由模块通过 PublishOutputValue 写入端口，
		// 这里只回传「状态 + 执行次数」驱动 UI 的缓存交换与结果树刷新，不重复写端口值。
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data payload = new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data
		{
			nModuleID = module.ID,
			nStatus = ok ? 0u : 1u,
			nExecuteCount = executeCount,
			bIsSelfExecute = isSelfExecute ? 1u : 0u,
			fModuleTime = elapsed,
			fAlgorithmTime = isGroup ? 0f : elapsed,
			pInfo = Array.Empty<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data>(),
			nResultNum = 0
		};
		module.OnModuleResultCallBack(payload, executeCount);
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

		// 单模块自执行同样按「所属流程」递增，避免与流程执行的计数错位。
		SevModule root = module.Root;
		uint executeCount = (root ?? module).ExecuteCount + 1;
		module.ExecuteCount = executeCount;
		if (root != null)
		{
			root.ExecuteCount = executeCount;
		}
		Stopwatch watch = Stopwatch.StartNew();
		try
		{
			module.ExecuteModule();
			watch.Stop();
			// bIsSelfExecute = 1：UI 只有拿到这个标记才做渲染缓存交换（原厂语义）。
			ReportModuleState(module, true, watch.Elapsed.TotalMilliseconds, isGroup: false, executeCount, isSelfExecute: true);
			module.RecordExecution();
			return true;
		}
		catch (Exception ex)
		{
			watch.Stop();
			ReportModuleState(module, false, watch.Elapsed.TotalMilliseconds, isGroup: false, executeCount, isSelfExecute: true);
			LogHelper.Error($"模块执行失败:{module.Name}({module.ID}) {ex.Message} | {ex.StackTrace}");
			throw;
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
