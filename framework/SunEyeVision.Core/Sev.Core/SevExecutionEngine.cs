using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Data;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.ModuleFrame;

namespace SunEyeVision.Core;

/// <summary>
/// 托管执行器：原厂由平台服务端按方案/流程调度原生模块的 <c>Process</c>，
/// 本产品没有服务端，改由这里驱动托管模块的 <see cref="SevModule.ExecuteModule"/>。
///
/// 执行模型（按原厂 CWorkFlow::ScheduleHelper，ModuleFrame 0x180100090）：
/// ① 依赖只来自连线（PreModules），全局变量绑定不建依赖边；
/// ② 严格串行：同一时刻只有一个模块在执行，派发在调度线程内同步递归；
/// ③ 前驱全部完成的模块立即执行，不等同一层其它节点（扇入节点等所有前驱完成）；
/// ④ 禁用节点递归跳过其下游整支路；
/// ⑤ 组（SevModuleSet）作为作用域：先执行组内子模块，再标记组完成；
/// ⑥ 单个模块失败不阻断其他分支（StopWhenNG 默认关），流程整体按 NG 上报；
/// ⑦ 回填模块耗时/算法耗时，流程耗时取实际墙钟。
///
/// 执行前校验 CheckBeforeRun 尚未接入（需要 UI 错误通道），见框架能力清单 E1。
/// </summary>
internal static class SevExecutionEngine
{
	/// <summary>正在执行的流程 ID（删流程前判忙碌，对齐原厂 0xE0000300）。</summary>
	private static readonly HashSet<uint> RunningProcedures = new HashSet<uint>();

	/// <summary>一次执行的共享状态（嵌套作用域共享同一个正常标记）。</summary>
	private sealed class RunContext
	{
		public bool IsNormal = true;

		public uint ExecuteCount;

		/// <summary>所属流程 ID（原厂结果分发按流程等待，见 SevResultDispatcher.WaitProcedureFree）。</summary>
		public uint ProcessId;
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
		// 每轮开始清空该流程的失败记录：GetModuErrorInfoList 语义是「最近一次执行」的失败项。
		SevModuleErrorLog.ClearProcess(processId);
		RunContext context = new RunContext
		{
			ExecuteCount = executeCount,
			ProcessId = processId
		};
		set.ExecuteCount = executeCount;

		// 原厂服务端在执行开始时推 nWorkStatus=1：界面进入运行态，并按 IsClearLastExecuteResult
		// 清掉上一轮结果值。本产品没有服务端，在 seam 层补同一回调（不涉及运行等待标志，
		// 等待由执行结束的 ReportIdle 释放）。
		ReportBusy(processId, executeCount);

		lock (RunningProcedures)
		{
			RunningProcedures.Add(processId);
		}
		Stopwatch total = Stopwatch.StartNew();
		bool ok = false;
		try
		{
			ok = ExecuteScope(set, context);
		}
		finally
		{
			lock (RunningProcedures)
			{
				RunningProcedures.Remove(processId);
			}
			total.Stop();
			// 原厂服务端执行结束时推 nWorkStatus=0（空闲）：客户端据此把流程执行号推到本轮、
			// 结束运行态并按本轮执行号做结果区渲染交换
			// （ModuleResultView.OnPreduceResultCallBackArrived:659-672），
			// 同步等待方据此释放等待标志（ProcessManager.GetWorkStatusCallBackInfo:630-638）。
			// 此前只报 busy 不报 idle：界面的执行号停在上一轮，切换节点按执行号取值取不到本轮结果。
			ReportIdle(processId, executeCount, context.IsNormal, total.Elapsed.TotalMilliseconds);
		}
		isNormal = context.IsNormal;
		LogHelper.Info($"流程执行结束:{set.Name}({set.ID}) 第{executeCount}次 耗时={total.Elapsed.TotalMilliseconds:F2}ms 正常={isNormal}");
		return ok;
	}

	/// <summary>流程是否正在执行（原厂删流程前判忙碌用，见 CTopoDataMgr::DeleteProcedure 的 0xE0000300）。</summary>
	internal static bool IsProcedureRunning(uint processId)
	{
		lock (RunningProcedures)
		{
			return RunningProcedures.Contains(processId);
		}
	}

	/// <summary>上报流程「忙碌」工作状态（原厂执行开始由服务端推送）。</summary>
	private static void ReportBusy(uint processId, uint executeCount)
	{
		ImvsSdkDefine.IMVS_MODULE_WORK_STAUS status = new ImvsSdkDefine.IMVS_MODULE_WORK_STAUS
		{
			nWorkStatus = 1u,
			nProcessID = processId,
			nExecuteCount = executeCount,
			nIsExecuteNormal = 1u,
			strReCommand = new byte[16],
			nReserved = new uint[3]
		};
		try
		{
			SevSolution.MProcessManager_OnWorkStatusCallBack(status);
		}
		catch (Exception ex)
		{
			LogHelper.Error($"上报流程忙碌状态失败:{processId} {ex.Message}");
		}
		// 两进程：原厂服务端在执行开始同样推工作状态 2003（nWorkStatus=1，客户端
		// ModuleResultView 的忙碌分支据此把本视图执行号推到本轮，VmModuleResultView 同源）。
		// 只在本进程回调不推送时，客户端停在旧执行号，空闲 2003 到达就会被判「不应该进这个分支」。
		SevPlatformHostBackend.NotifyWorkStatus(status);
	}

	/// <summary>
	/// 上报流程「空闲」工作状态（原厂执行结束时由服务端推送 nWorkStatus=0）。
	/// </summary>
	/// <remarks>
	/// 这条回调是执行闭环的收尾：客户端把流程执行号推到本轮、记录流程耗时、结束运行态，
	/// 并按本轮执行号触发结果区渲染交换；同步调用方（ProcessManager 的 PrecisionWait）也靠它释放标志。
	/// 缺了它，界面停留在上一轮执行号，结果区在切换节点后按执行号取值会判「不属于本轮」而空白。
	/// </remarks>
	private static void ReportIdle(uint processId, uint executeCount, bool isNormal, double milliseconds)
	{
		try
		{
			SevSolution.MProcessManager_OnWorkStatusCallBack(new ImvsSdkDefine.IMVS_MODULE_WORK_STAUS
			{
				nWorkStatus = 0u,
				nProcessID = processId,
				nExecuteCount = executeCount,
				nIsTimeValid = 1u,
				nIsExecuteNormal = isNormal ? 1u : 0u,
				fProcessTime = (float)milliseconds,
				strReCommand = new byte[16],
				nReserved = new uint[3]
			});
		}
		catch (Exception ex)
		{
			// 回调链里有界面与等待方参与，异常不能影响执行结果，但必须留痕。
			LogHelper.Error($"上报流程空闲状态失败:{processId} 第{executeCount}次 {ex.Message}\r\n{ex.StackTrace}");
		}
	}

	/// <summary>
	/// 执行一个作用域（流程或组）：按连线依赖推进，前驱全部完成的模块立即执行。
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

		// 原厂 CWorkFlow::ScheduleHelper（ModuleFrame 0x180100090，02859_180100090）：
		// 节点执行结束后遍历后继，按「剩余前驱计数」递减（计数带模块级互斥锁，:612-625），
		// 计数减到 0 立即执行该后继（:627-655），不等同一层其它节点跑完。
		// 派发在调度线程内同步递归，同一时刻只有一个模块在执行。
		// 起点取无前驱的节点，顺序按 ChildrenOf（模块 ID）；无连线节点的原厂次序未取证。
		foreach (SevModule module in modules)
		{
			if (indegree[module.ID] == 0)
			{
				ExecuteChain(module, context, successors, indegree, completed, skipped);
			}
		}

		if (completed.Count < modules.Count)
		{
			LogHelper.Error($"执行依赖成环:{set.Name}({set.ID})");
			context.IsNormal = false;
			return false;
		}
		return true;
	}

	/// <summary>
	/// 执行一个节点，并在其后继的前驱计数减到 0 时立即递归执行该后继。
	/// 对应原厂 ScheduleHelper 的后继遍历 + 就绪即跑：递归即深度优先推进，
	/// 一条链跑到底后才回到同层其它节点。
	/// </summary>
	private static void ExecuteChain(SevModule module, RunContext context,
		Dictionary<uint, List<SevModule>> successors, Dictionary<uint, int> indegree,
		HashSet<uint> completed, HashSet<uint> skipped)
	{
		if (!completed.Add(module.ID))
		{
			return;
		}
		ExecuteOne(module, context, skipped.Contains(module.ID));
		foreach (SevModule next in successors[module.ID])
		{
			indegree[next.ID]--;
			if (indegree[next.ID] == 0)
			{
				ExecuteChain(next, context, successors, indegree, completed, skipped);
			}
		}
	}

	/// <summary>执行单个节点：组递归成作用域，普通模块调 ExecuteModule。</summary>
	private static void ExecuteOne(SevModule module, RunContext context, bool skipped)
	{
		// 【对照原厂 2026-12-14】执行号推进时机恢复原厂语义：只在结果回灌时推进
		// （VmSolution.SetValue:4263 module.executeCount = result.nExecuteCount），
		// 不在执行开始推进。原厂单/双进程同一套逻辑：取输入时 SevIO.GetValue 发现
		// 模块执行号落后会调 Root.RefreshResult() 同步查结果缓存并回灌端口
		// （VmIO.cs:343/RefreshResult），端口执行号随之更新，跨模块取输入照常匹配。
		// 此前在此提前推进 module.ExecuteCount 是自研分叉，导致：
		// ① SevSolution.SetValue 原厂清空判据（执行号落后）不命中 → 端口执行号停留上一轮；
		// ② 图像值带本轮执行号（共享内存名/头）而端口执行号是上一轮 →
		//    Byte2ImageSource 的 executeCount 校验拒绝 → 大图空白。
		// 明细见 docs/collaboration/acceptance/图像源三症状-原厂取证与对照-20261214-090800.md。
		// module.ExecuteCount = context.ExecuteCount;  // 已移除：改回原厂回灌时推进
		// 原厂为每个模块的每次执行新建一份结果对象（CSingleModuleRst：构造只建空容器，
		// 字段在模块写入时才创建，见 ModuleFrame/02708_1800f4900、02743_1800f9c80）。
		module.BeginResultExecution();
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
				ReportModuleState(module, groupOk, watch.Elapsed.TotalMilliseconds, isGroup: true, context.ExecuteCount, isSelfExecute: false, context.ProcessId);
			}
			else
			{
				// 输入端口属于「这次执行」：输入端口的执行次数没跟着模块走的话，
				// SevIO.GetValue 会把上一次执行前写入的常量输入判成过期值并丢弃。
				module.Inputs.SetExecuteCount(context.ExecuteCount);
				module.ExecuteModule();
				watch.Stop();
				ReportModuleState(module, true, watch.Elapsed.TotalMilliseconds, isGroup: false, context.ExecuteCount, isSelfExecute: false, context.ProcessId);
			}
		}
		catch (Exception ex)
		{
			watch.Stop();
			ReportModuleState(module, false, watch.Elapsed.TotalMilliseconds, isGroup: module is SevModuleSet, context.ExecuteCount, isSelfExecute: false, context.ProcessId);
			LogHelper.Error($"模块执行失败:{module.Name}({module.ID}) {ex.Message}\r\n{ex.StackTrace}");
			// 原厂实测：单模块 NG 不阻断其他分支；StopWhenNG 默认关。
			context.IsNormal = false;
		}
	}

	/// <summary>
	/// 执行方案内每个流程一次（原厂全局脚本 DefaultExecuteProcess 的默认行为：
	/// Applications/GlobalScript/GlobalScript.txt「Single run, each flow execute once」）。
	/// <paramref name="isNormal"/> 为 false 表示有流程按 NG 结束；返回 false 表示对象图里没有方案。
	/// </summary>
	internal static bool ExecuteSolutionOnce(out bool isNormal)
	{
		isNormal = true;
		SevSolution solution = SevSolution.Instance;
		if (solution?.Modules == null)
		{
			return false;
		}
		System.Collections.Generic.List<SevProcedure> procedures =
			solution.Modules.OfType<SevProcedure>().ToList();
		if (procedures.Count == 0)
		{
			return false;
		}
		foreach (SevProcedure procedure in procedures)
		{
			try
			{
				procedure.Run(bIsRespondToUI: true);
			}
			catch (Exception ex)
			{
				isNormal = false;
				LogHelper.Error($"流程执行失败:{procedure.Name}({procedure.ID}) {ex.Message}\r\n{ex.StackTrace}");
			}
		}
		return true;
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
	private static void ReportModuleState(SevModule module, bool ok, double milliseconds, bool isGroup, uint executeCount, bool isSelfExecute, uint processId)
	{
		float elapsed = (float)milliseconds;
		// 原厂把「执行过程状态」与「模块结果状态」分成两个字段：nModuProcessStatus 只表示执行是否异常，
		// nModuleStatus/ModuStatus 由工具自己的判据写入（如轮廓匹配的 LimitJudge 限值判定）。
		// 工具未自报时仍沿用「无异常即 OK」；执行抛异常时以异常为准，不让工具覆盖。
		bool resultOk = ok && (module.ReportedResultOk ?? true);
		module.SetModuleState(new ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO
		{
			nModuleID = module.ID,
			nModuProcessStatus = ok ? 0u : 1u,
			nModuleStatus = resultOk ? 1u : 0u,
			fModuleTime = elapsed,
			fAlgorithmTime = isGroup ? 0f : elapsed,
			fProcessTime = elapsed
		});
		module.PublishFrameworkOutput("ModuStatus", new object[] { resultOk ? 1 : 0 });
		module.PublishFrameworkOutput("ModuRunTime", new object[] { elapsed });

		// 保留上次结果：失败轮不覆盖结果缓存、不推送结果回调，但状态与耗时照常上报。
		if (!ok && module.KeepLastResult)
		{
			// 失败记录仍要落，否则「上次失败原因」在启用保留结果时永远查不到。
			SevModuleErrorLog.Record(processId, module.ID, module.StrModuleName, module.Name,
				SevModuleErrorLog.GenericFailureCode);
			return;
		}
		if (!ok)
		{
			SevModuleErrorLog.Record(processId, module.ID, module.StrModuleName, module.Name,
				SevModuleErrorLog.GenericFailureCode);
		}

		// 【全链路对齐原厂】模块执行期只把本轮结果快照写入缓存（原厂 CModuleRstCache::AddModuleRstCache），
		// 它是流程结束时 SevPlatformHost.BroadcastExecutionResult → BuildExecutionResult 的数据源。
		// 回灌统一由服务端语义完成：双进程走 2065 网络、单进程在同进程内直投 ApplyExecutionResult，
		// 两条路共用同一套下游（OnModuleResultCallBack + SetValue）。
		// 本方法不再自己回灌：此前 SevResultDispatcher 异步回灌抢在 ReportIdle(状态0) 之后到达，
		// "结果先/状态后"顺序错乱 → 前几张图不显示。
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data record = BuildResultRecord(
			module, ok, elapsed, executeCount, isSelfExecute);
		SevModuleResultCache.Add(module.ID, record);
	}

	/// <summary>
	/// 构造一轮结果记录：状态 + 耗时 + 执行号 + 模块本轮**实际写入过**的输出字段。
	/// 原厂结果对象按需建字段、平台不按声明补字段（ModuleFrame/02708 构造只建空容器，
	/// 02743 NewFieldResult 写入时才建），因此这里不再遍历全部输出端口做快照：
	/// 模块没写过的字段本轮就不存在；NG/异常轮同样只上报已写内容。
	/// </summary>
	private static ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data BuildResultRecord(
		SevModule module, bool ok, float elapsed, uint executeCount, bool isSelfExecute)
	{
		List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data> items =
			new List<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data>();
		// 原厂 CSingleModuleRst 自带字段池，NewFieldResult 按需取字段，池空才新建
		// （02743_1800f9c80:9-18、00179_180007510:9-26）。每轮结果对应一份字段池，
		// 本轮写入过的端口才取字段，字段对象承载名字/类型标志；值仍走现有结果结构。
		SevFieldResultPool fieldPool = new SevFieldResultPool();
		foreach ((SevIO io, object[] values) in module.ResultWrites)
		{
			if (io == null || !io.IsLeafNode)
			{
				continue;
			}
			SevFieldResult field = fieldPool.Acquire();
			if (field == null)
			{
				continue;
			}
			if (string.Equals(io.TypeName, "pointset", StringComparison.Ordinal))
			{
				// pointset 类型标志 |1 + 名字（02738_1800f8ac0:41,49、01060_18003fca0:14-35）。
				// 传输项名仍用端口名，避免客户端按端口名取结果时失配。
				field.MarkPointSet();
				field.SetName(io.Name);
			}
			else
			{
				field.SetName(io.Name);
			}
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data item =
				BuildResultItem(field.Name, io.TypeName, values, module.ID, executeCount, items.Count);
			if (item.strParamName != null)
			{
				items.Add(item);
			}
		}

		return new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data
		{
			nModuleID = module.ID,
			// 原厂结果状态的「成功」是 1（循环结束用 5、循环中 2）。客户端
			// Object.GetRecordContent 以 `nStatus != 1 && nStatus != 5` 判错误
			// （framework/SunEyeVision.XmlParser/Apps.XmlParser/Object.cs:1054-1057），
			// 写成 0 会让每轮成功结果都被渲染成「模块状态:0 错误码:0 错误信息:…」。
			nStatus = ok ? 1u : 0u,
			nExecuteCount = executeCount,
			bIsSelfExecute = isSelfExecute ? 1u : 0u,
			fModuleTime = elapsed,
			fAlgorithmTime = elapsed,
			pInfo = items.ToArray(),
			nResultNum = items.Count,
			dtEndTime = DateTime.Now
		};
	}

	/// <summary>
	/// 单个输出端口 → 结果项。数据源＝写入时固化值（原厂 02743 NewFieldResult 写入即固化语义，
	/// 队员#5 接缝实证：原厂执行线程不写客户端端口，本方法不再回读 <c>io.Value</c> 现值——
	/// 端口现值属于"上一轮回调写入"，回读会把上一轮数据污染进本轮结果）。
	/// 类型编号沿用原厂 <c>IMVS_ENUM_MODULE_RESULT_TYPE</c>：
	/// 1 int / 2 float / 3 string / 4 image / 5 pointset / 6 byte。
	/// 图像按原厂 chunk 通道交付（共享内存名 + 映射指针，nUseRealData=2）；
	/// 点集在查询通道里原厂只承载 MatchOutline 轮廓点，普通点集不走本通道，故保持空值。
	/// </summary>
	private static ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data BuildResultItem(
		string ioName, string typeName, object[] publishedValues, uint moduleId, uint executeCount, int itemIndex)
	{
		ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data item = new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data
		{
			strParamName = ioName,
			nValueStatus = 0,
			nValueNum = 0
		};
		Array values = publishedValues as Array;
		if (values == null || values.Length == 0)
		{
			item.nParamType = ToParamType(typeName);
			// 原厂结果结构来自原生定长数组，客户端取值端（ModuleManager.GetValueFromServer）
			// 对相应字段直接 Array.ConvertAll；给 null 会抛 ArgumentNullException，
			// 整轮结果表的文本行全部刷不出来。空结果也必须给空数组。
			FillEmptyValueArray(ref item, typeName);
			return item;
		}

		item.nValueStatus = 1;
		item.nValueNum = values.Length;
		switch (typeName)
		{
			case "int":
				item.nParamType = 1;
				item.pIntValue = ToIntArray(values);
				break;
			case "float":
				item.nParamType = 2;
				item.pFloatValue = ToFloatArray(values);
				break;
			case "double":
				// 原厂 IMVS_MODULE_RESULT_INFO_EX（原生）没有 double 字段，查询通道无法回传 double，
				// 因此这里不伪造：标为空值并保留类型号，工具应避免用 double 发布结果。
				item.nValueStatus = 0;
				item.nValueNum = 0;
				item.nParamType = 7;
				break;
			case "string":
				item.nParamType = 3;
				item.pStringValue = ToStringArray(values);
				break;
			case "image":
				item.nParamType = 4;
				item.pImageValue = ToImageChunks(values, moduleId, executeCount, itemIndex)
					?? Array.Empty<ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data>();
				if (item.pImageValue.Length == 0)
				{
					item.nValueStatus = 0;
					item.nValueNum = 0;
				}
				break;
			case "byte":
				item.nParamType = 6;
				item.pByteValue = ToByteArray(values);
				break;
			case "pointset":
				// 原厂结果通道有 pointset：IMVS_MODULE_RESULT_INFO_EX.pChunkValue（VmIO.SetValueFromServer
				// case 5）。点集与图像一样走命名共享内存，客户端按名还原（UseRealData=2）。
				item.nParamType = 5;
				item.pChunkValue = ToPointsetChunks(values, moduleId, executeCount, itemIndex)
					?? Array.Empty<ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data>();
				if (item.pChunkValue.Length == 0)
				{
					item.nValueStatus = 0;
					item.nValueNum = 0;
				}
				break;
			default:
				// double 等无原厂承载的类型：保持空值，不伪造格式。
				item.nValueStatus = 0;
				item.nValueNum = 0;
				item.nParamType = ToParamType(typeName);
				break;
		}
		return item;
	}

	/// <summary>
	/// 按结果类型给空数组：客户端取值端对相应字段直接做 Array.ConvertAll，
	/// null 会抛 ArgumentNullException，使整轮结果文本无法刷新。
	/// </summary>
	private static void FillEmptyValueArray(
		ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data item, string typeName)
	{
		switch (typeName)
		{
			case "int":
				item.pIntValue = Array.Empty<int>();
				break;
			case "float":
				item.pFloatValue = Array.Empty<float>();
				break;
			case "double":
				item.pDoubleValue = Array.Empty<double>();
				break;
			case "string":
				item.pStringValue = Array.Empty<ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX>();
				break;
			case "image":
				item.pImageValue = Array.Empty<ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data>();
				break;
			case "byte":
				item.pByteValue = Array.Empty<ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data>();
				break;
		}
	}

	/// <summary>
	/// 图像端口值 → 原厂 chunk 项。
	/// 每张图对应一项 <c>IMVS_MODULE_CHUNK_VALUE_EX</c>：像素字节写入命名共享内存，
	/// 项内同时携带共享内存名与映射指针（原厂 <c>nUseRealData=2</c>）。
	/// 缓冲按原厂 <c>BufferNodeNum=2</c> 轮转，图像字节不随历史条数复制。
	/// 宽高与像素格式不在这里：它们由相邻的 <c>XxxWidth/XxxHeight/XxxPixelFormat</c> int 端口承载，
	/// 客户端按同一套命名规则取出（<c>ModuleResultManager.cs:415-441</c>）。
	/// </summary>
	private static ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] ToImageChunks(
		Array values, uint moduleId, uint executeCount, int itemIndex)
	{
		ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] chunks =
			new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[values.Length];
		bool any = false;
		for (int i = 0; i < values.Length; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk =
				new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data();
			chunks[i] = chunk;
			ImageData image = values.GetValue(i) as ImageData;
			if (image?.ImageBuffer == null || image.ImageBuffer.Length == 0)
			{
				continue;
			}
			string name = SevResultSharedMemory.BuildName(moduleId, itemIndex, i, (int)executeCount);
			if (SevResultSharedMemory.TryWrite(name, image.ImageBuffer, executeCount, out IntPtr ptr, out int length))
			{
				chunk.SetSharedMemoryReference(name, ptr, length);
				any = true;
				// 【错位判据·临时】取证后删除：服务端本轮实际发布的图像缓冲名（含执行号）。
				SunEyeVision.Log.LogHelper.Info($"[发布图] 模块={moduleId} 轮={executeCount} 名={name} 长={length}");
			}
		}
		return any ? chunks : null;
	}

	/// <summary>
	/// 点集端口值 → 原厂 chunk 项（<c>pChunkValue</c>，nParamType=5）。
	/// 与图像同一套命名共享内存：服务端写入字节并携带名与映射指针，
	/// 客户端按名还原后由显示层按点结构解包（<c>MultiPointShape</c> 读 <c>MatchOutline</c>）。
	/// 工具发布的 chunk 允许是进程内指针（IsMemory=false），这里统一搬进共享内存再回传。
	/// </summary>
	private static ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] ToPointsetChunks(
		Array values, uint moduleId, uint executeCount, int itemIndex)
	{
		ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] chunks =
			new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[values.Length];
		bool any = false;
		for (int i = 0; i < values.Length; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk =
				new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data();
			chunks[i] = chunk;
			byte[] data = (values.GetValue(i) as ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data)?.GetData();
			if (data == null || data.Length == 0)
			{
				continue;
			}
			string name = SevResultSharedMemory.BuildName(moduleId, itemIndex, i, (int)executeCount);
			if (SevResultSharedMemory.TryWrite(name, data, executeCount, out IntPtr ptr, out int length))
			{
				chunk.SetSharedMemoryReference(name, ptr, length);
				any = true;
			}
		}
		return any ? chunks : null;
	}

	private static int ToParamType(string typeName)
	{
		switch (typeName)
		{
			case "int": return 1;
			case "float": return 2;
			case "string": return 3;
			case "image": return 4;
			case "pointset": return 5;
			case "byte": return 6;
			case "double": return 7;
			default: return 0;
		}
	}

	private static int[] ToIntArray(Array values)
	{
		int[] result = new int[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			object value = values.GetValue(i);
			result[i] = value == null ? 0 : Convert.ToInt32(value);
		}
		return result;
	}

	private static float[] ToFloatArray(Array values)
	{
		float[] result = new float[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			object value = values.GetValue(i);
			result[i] = value == null ? 0f : Convert.ToSingle(value);
		}
		return result;
	}

	private static double[] ToDoubleArray(Array values)
	{
		double[] result = new double[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			object value = values.GetValue(i);
			result[i] = value == null ? 0d : Convert.ToDouble(value);
		}
		return result;
	}

	private static ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] ToStringArray(Array values)
	{
		ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] result =
			new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			object value = values.GetValue(i);
			// 端口值已按原厂承载类型发布（string 端口是 IMVS_MODULE_STRING_VALUE_EX），
			// 直接 ToString 会得到类型名，必须取 strValue。
			result[i] = new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX
			{
				strValue = value is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX s
					? s.strValue
					: value?.ToString() ?? string.Empty,
				nReserved = new uint[4]
			};
		}
		return result;
	}

	private static ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data[] ToByteArray(Array values)
	{
		ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data[] result =
			new ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			object value = values.GetValue(i);
			byte[] bytes = value as byte[];
			result[i] = new ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data
			{
				strValue = string.Empty,
				hexValue = bytes
					?? (value is ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data d ? d.hexValue : null)
					?? new byte[] { value == null ? (byte)0 : Convert.ToByte(value) },
				nReserved = new uint[4]
			};
		}
		return result;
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

		// 参数页自执行不推进流程执行计数：SevIO.GetValue 要求「模块计数 == 端口计数 == 上游输出计数」，
		// 单模块 +1 会让输入端口取值被计数校验拒绝（表现为「未取到输入图像」）。
		// 原厂自执行沿用当前轮计数，消费的是上游已有结果。
		uint executeCount = module.ExecuteCount;
		Stopwatch watch = Stopwatch.StartNew();
		try
		{
			module.ExecuteModule();
			watch.Stop();
			// bIsSelfExecute = 1：UI 只有拿到这个标记才做渲染缓存交换（原厂语义）。
			ReportModuleState(module, true, watch.Elapsed.TotalMilliseconds, isGroup: false, executeCount, isSelfExecute: true, module.Root?.ID ?? 0u);
			return true;
		}
		catch (Exception ex)
		{
			watch.Stop();
			ReportModuleState(module, false, watch.Elapsed.TotalMilliseconds, isGroup: false, executeCount, isSelfExecute: true, module.Root?.ID ?? 0u);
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
