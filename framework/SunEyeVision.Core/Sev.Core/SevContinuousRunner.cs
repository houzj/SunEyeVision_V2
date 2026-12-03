using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using SunEyeVision.Log;

namespace SunEyeVision.Core;

/// <summary>
/// 托管连续运行器。
///
/// 原厂连续执行由平台侧按流程循环调度（iMVS-6000PlatformSDKC.h：IMVS_PF_ContinousExecute_V30
/// 「算法平台特定流程连续执行开始」、IMVS_PF_StopExecute_V30「停止执行，等待时间单位秒」、
/// IMVS_PF_SetContinousExecuteInterval_V30「两次运行之间时间间隔，单位毫秒」）。
/// 本产品没有平台进程，这里用界面线程的定时器按同一语义循环执行流程。
///
/// 每轮都走 <see cref="SevProcedure.Run(bool)"/> 完整执行链（进程注册、结果回调、工作状态上报），
/// 保证连续执行与单次执行的结果、执行历史和节点状态完全一致。
/// 定时器挂在界面线程：结果回调和界面刷新本来就在界面线程消费，
/// 放到后台线程会出现「调用线程无法访问此对象」（ModuleResultView / ModuleDisplayDecorator）。
/// </summary>
internal static class SevContinuousRunner
{
	private sealed class Loop
	{
		internal DispatcherTimer Timer;
		internal uint Interval;
	}

	private static readonly object Gate = new object();
	private static readonly Dictionary<uint, Loop> Loops = new Dictionary<uint, Loop>();
	private static readonly Dictionary<uint, uint> Intervals = new Dictionary<uint, uint>();
	private static uint _defaultInterval;

	/// <summary>开启单个流程的连续运行；返回 false 表示对象图里没有该流程。</summary>
	internal static bool Start(uint processId)
	{
		if (FindProcedure(processId) == null)
		{
			return false;
		}
		Dispatcher dispatcher = ResolveDispatcher();
		if (dispatcher == null)
		{
			return false;
		}
		return Invoke(dispatcher, () => StartCore(dispatcher, processId));
	}

	/// <summary>
	/// 停止单个流程的连续运行，<paramref name="waitMilliseconds"/> 内等在跑的一轮结束。
	/// 返回 false 表示对象图里没有该流程。
	/// </summary>
	internal static bool Stop(uint processId, uint waitMilliseconds)
	{
		if (FindProcedure(processId) == null)
		{
			return false;
		}
		Dispatcher dispatcher = ResolveDispatcher();
		if (dispatcher == null)
		{
			return false;
		}
		return Invoke(dispatcher, () => StopCore(processId));
	}

	/// <summary>开启方案内全部流程的连续运行；返回 false 表示方案里没有流程。</summary>
	internal static bool StartAll()
	{
		List<SevProcedure> procedures = Procedures();
		if (procedures.Count == 0)
		{
			return false;
		}
		Dispatcher dispatcher = ResolveDispatcher();
		if (dispatcher == null)
		{
			return false;
		}
		return Invoke(dispatcher, () =>
		{
			foreach (SevProcedure procedure in procedures)
			{
				StartCore(dispatcher, procedure.ID);
			}
			return true;
		});
	}

	/// <summary>停止方案内全部流程的连续运行；返回 false 表示方案里没有流程。</summary>
	internal static bool StopAll(uint waitMilliseconds)
	{
		List<SevProcedure> procedures = Procedures();
		if (procedures.Count == 0)
		{
			return false;
		}
		Dispatcher dispatcher = ResolveDispatcher();
		if (dispatcher == null)
		{
			return false;
		}
		return Invoke(dispatcher, () =>
		{
			foreach (SevProcedure procedure in procedures)
			{
				StopCore(procedure.ID);
			}
			return true;
		});
	}

	/// <summary>设置单个流程的连续运行间隔（毫秒）；返回 false 表示对象图里没有该流程。</summary>
	internal static bool SetInterval(uint processId, uint milliseconds)
	{
		if (FindProcedure(processId) == null)
		{
			return false;
		}
		Dispatcher dispatcher = ResolveDispatcher();
		if (dispatcher == null)
		{
			return false;
		}
		return Invoke(dispatcher, () =>
		{
			lock (Gate)
			{
				Intervals[processId] = milliseconds;
				if (Loops.TryGetValue(processId, out Loop loop))
				{
					loop.Interval = milliseconds;
					loop.Timer.Interval = ToInterval(milliseconds);
				}
			}
			return true;
		});
	}

	/// <summary>读单个流程的连续运行间隔（毫秒）；返回 false 表示对象图里没有该流程。</summary>
	internal static bool GetInterval(uint processId, out uint milliseconds)
	{
		milliseconds = 0;
		if (FindProcedure(processId) == null)
		{
			return false;
		}
		lock (Gate)
		{
			milliseconds = Intervals.TryGetValue(processId, out uint value) ? value : _defaultInterval;
		}
		return true;
	}

	/// <summary>
	/// 设置方案级连续运行间隔：作用于方案内全部流程，并作为之后新建流程的默认间隔
	/// （原厂 IMVS_SetContinousRunInterval 不带流程 ID，口径为方案级）。
	/// </summary>
	internal static bool SetSolutionInterval(uint milliseconds)
	{
		List<SevProcedure> procedures = Procedures();
		if (procedures.Count == 0)
		{
			return false;
		}
		Dispatcher dispatcher = ResolveDispatcher();
		if (dispatcher == null)
		{
			return false;
		}
		return Invoke(dispatcher, () =>
		{
			lock (Gate)
			{
				_defaultInterval = milliseconds;
				foreach (SevProcedure procedure in procedures)
				{
					Intervals[procedure.ID] = milliseconds;
					if (Loops.TryGetValue(procedure.ID, out Loop loop))
					{
						loop.Interval = milliseconds;
						loop.Timer.Interval = ToInterval(milliseconds);
					}
				}
			}
			return true;
		});
	}

	private static bool StartCore(Dispatcher dispatcher, uint processId)
	{
		lock (Gate)
		{
			if (Loops.ContainsKey(processId))
			{
				return true;
			}
			uint interval = Intervals.TryGetValue(processId, out uint value) ? value : _defaultInterval;
			Loop loop = new Loop
			{
				Interval = interval,
				Timer = new DispatcherTimer(DispatcherPriority.Background, dispatcher)
				{
					Interval = ToInterval(interval)
				}
			};
			loop.Timer.Tick += (sender, args) => Tick(processId);
			Loops.Add(processId, loop);
			loop.Timer.Start();
			return true;
		}
	}

	private static bool StopCore(uint processId)
	{
		Loop loop;
		lock (Gate)
		{
			if (!Loops.TryGetValue(processId, out loop))
			{
				return true;
			}
			Loops.Remove(processId);
		}
		loop.Timer.Stop();
		return true;
	}

	private static void Tick(uint processId)
	{
		SevProcedure procedure = FindProcedure(processId);
		if (procedure == null)
		{
			StopCore(processId);
			return;
		}
		try
		{
			procedure.Run(bIsRespondToUI: false);
		}
		catch (Exception ex)
		{
			// 单轮异常不终止连续运行：失败已由执行器按流程 NG 上报，这里只留日志。
			LogHelper.Error($"连续运行流程 {processId} 单轮执行异常: {ex.Message}\r\n{ex.StackTrace}");
		}
	}

	/// <summary>原厂间隔单位毫秒；0 表示不限间隔，按定时器最小节拍连续执行。</summary>
	private static TimeSpan ToInterval(uint milliseconds)
	{
		return TimeSpan.FromMilliseconds(milliseconds > 0 ? milliseconds : 1);
	}

	private static Dispatcher ResolveDispatcher()
	{
		if (Application.Current != null)
		{
			return Application.Current.Dispatcher;
		}
		return Dispatcher.FromThread(Thread.CurrentThread);
	}

	/// <summary>
	/// 定时器只能在其所属线程上启停：停止入口来自 RefreshUIStopExecute 的后台任务，
	/// 此处切到界面线程执行；界面线程本身在消息泵里等待，不会被自己阻塞。
	/// </summary>
	private static bool Invoke(Dispatcher dispatcher, Func<bool> action)
	{
		if (dispatcher.CheckAccess())
		{
			return action();
		}
		return dispatcher.Invoke(action);
	}

	private static List<SevProcedure> Procedures()
	{
		SevSolution solution = SevSolution.Instance;
		if (solution?.Modules == null)
		{
			return new List<SevProcedure>();
		}
		return solution.Modules.OfType<SevProcedure>().ToList();
	}

	private static SevProcedure FindProcedure(uint processId)
	{
		foreach (SevProcedure procedure in Procedures())
		{
			if (procedure.ID == processId)
			{
				return procedure;
			}
		}
		return null;
	}
}
