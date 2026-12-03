using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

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
		// 执行次数：原厂由服务端递增并随结果回传；这里在托管侧递增后同步给流程与各模块，
		// 模块写输出端口时带同一计数，显示侧据此判断值是否属于当前这次执行。
		_executeCount++;
		set.ExecuteCount = _executeCount;
		executeCount = _executeCount;
		foreach (SevModule module in ChildrenOf(set))
		{
			module.ExecuteCount = _executeCount;
			Stopwatch watch = Stopwatch.StartNew();
			try
			{
				// 输入端口属于「这次执行」：输入端口的执行次数没跟着模块走的话，
				// SevIO.GetValue 会把上一次执行前写入的常量输入判成过期值并丢弃。
				// 放在 try 内：端口初始化失败按模块执行失败上报（与 ExecuteModule 同一处置）。
				module.Inputs.SetExecuteCount(_executeCount);
				module.ExecuteModule();
				watch.Stop();
				ReportModuleState(module, true, watch.Elapsed.TotalMilliseconds);
				module.RecordExecution();
			}
			catch (Exception ex)
			{
				watch.Stop();
				ReportModuleState(module, false, watch.Elapsed.TotalMilliseconds);
				LogHelper.Error($"模块执行失败:{module.Name}({module.ID}) {ex.Message}\r\n{ex.StackTrace}");
				isNormal = false;
				break;
			}
		}
		return true;
	}

	/// <summary>
	/// 执行方案内每个流程一次（原厂全局脚本 DefaultExecuteProcess 的默认行为：
	/// Applications/GlobalScript/GlobalScript.txt「Single run, each flow execute once」）。
	///
	/// 逐个走 <see cref="SevProcedure.Run(bool)"/> 完整执行链，不直接驱动模块：
	/// 进程注册、结果回调、工作状态上报都由同一条链完成，执行历史与参数页单次执行一致。
	/// 返回 false 表示方案里没有流程。
	/// </summary>
	internal static bool ExecuteSolutionOnce(out bool isNormal)
	{
		isNormal = true;
		SevSolution solution = SevSolution.Instance;
		if (solution?.Modules == null)
		{
			return false;
		}
		List<SevProcedure> procedures = solution.Modules.OfType<SevProcedure>().ToList();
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

	/// <summary>
	/// 上报模块执行状态。原厂由服务端在执行后回传模块状态（节点状态条、模块耗时都从这里取），
	/// 本产品在执行器里按同一结构回填：nModuProcessStatus=0 表示正常结束、nModuleStatus=1 表示 OK；
	/// 失败用 nModuProcessStatus=1（SevModule.SetModuleState 会置 IsRunOK=false）。
	/// </summary>
	private static void ReportModuleState(SevModule module, bool ok, double milliseconds)
	{
		float elapsed = (float)milliseconds;
		module.SetModuleState(new ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO
		{
			nModuleID = module.ID,
			nModuProcessStatus = ok ? 0u : 1u,
			nModuleStatus = ok ? 1u : 0u,
			fModuleTime = elapsed,
			fAlgorithmTime = elapsed,
			fProcessTime = elapsed
		});
		// 框架级输出：原件这两个端口由服务端按模块状态填写，本产品由执行器统一写，
		// 工具不必各自重复写（工具只负责业务输出）。
		module.PublishFrameworkOutput("ModuStatus", new object[] { ok ? 1 : 0 });
		module.PublishFrameworkOutput("ModuRunTime", new object[] { elapsed });
	}

	/// <summary>
	/// 执行单个模块（参数页「执行」按钮的通道：BottomCommand.SelfExcuteModule → VmModule.Run → SelfRun）。
	///
	/// 原厂由服务端完成执行并回传结果，服务端职责包含：递增执行次数、回传模块状态（节点状态条 + 模块耗时）、
	/// 记录执行历史、执行结束后回调订阅方（连续执行靠该回调推进）。
	/// 这里按同一序列补齐，缺任一步都会表现为「点了执行但界面无反应/连续执行卡住」。
	/// 返回 false 表示对象图里没有该模块。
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
			// 输入端口属于本次执行，次数对齐后才能读到执行前写入的常量输入（见 ExecuteProcedure 同处注释）。
			module.Inputs.SetExecuteCount(_executeCount);
			module.ExecuteModule();
			watch.Stop();
			ReportModuleState(module, true, watch.Elapsed.TotalMilliseconds);
			module.RecordExecution();
			return true;
		}
		catch (Exception ex)
		{
			watch.Stop();
			ReportModuleState(module, false, watch.Elapsed.TotalMilliseconds);
			LogHelper.Error($"模块执行失败:{module.Name}({module.ID}) {ex.Message} | {ex.StackTrace}");
			throw;
		}
		finally
		{
			// 原厂服务端每次执行结束都会回调订阅方；参数页连续执行等这个回调才会继续下一轮。
			module.OnModuleResultCallBack(null, executeCount);
		}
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
