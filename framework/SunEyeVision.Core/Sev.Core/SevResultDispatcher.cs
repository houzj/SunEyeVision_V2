using System;
using System.Collections.Concurrent;
using System.Threading;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>
/// 结果分发器（服务端等价物）。
///
/// 原厂位置：<c>ModuleFrame.dll</c> 的 <c>CModuleRstDispatcher</c>（12 个方法）。
/// 对应关系（见取证文档 §10.2）：
/// <list type="bullet">
/// <item><c>Start</c>/<c>Stop</c> → <see cref="Start"/>/<see cref="Stop"/></item>
/// <item><c>DoDispatchWork</c>/<c>DoBatchDispatchWork</c> → 消费循环</item>
/// <item><c>DispatchModuleRst</c> → <see cref="EnqueueModuleResult"/></item>
/// <item><c>DispatchProcedureStatus</c> → 本方案由 <c>SevSolution.MProcessManager_OnWorkStatusCallBack</c>
/// 内部的 <c>EnqueueForCallBack</c> 承担（流程状态入队）；该函数里为 (流程, 执行号) 维护完成事件的职责，
/// 由本类的按流程计数 + <see cref="WaitProcedureFree"/> 承担</item>
/// <item><c>PromotePriority</c> → 线程 <c>AboveNormal</c></item>
/// <item><c>WaitDispatchFinished</c>/<c>WaitProcedureFree</c> → <see cref="WaitForIdle"/></item>
/// <item><c>AddPbData2Pack</c>/<c>ReportPbResult</c> → 等价物：入队托管结果对象，消费后触发回调</item>
/// </list>
///
/// 为什么需要独立线程：原厂结果经服务端线程分发到客户端，客户端回调不在执行线程上；
/// 若在模块执行线程里直接回调，UI 侧的缓存交换与下一次执行会互相阻塞。
/// </summary>
internal static class SevResultDispatcher
{
	private static readonly BlockingCollection<Action> Queue = new BlockingCollection<Action>();

	private static readonly object SyncRoot = new object();

	private static Thread _thread;

	private static int _pending;

	/// <summary>流程 ID → 尚未完成的分发条数（原厂 DispatchProcedureStatus 的 (流程, 执行号) 事件表）。</summary>
	private static readonly System.Collections.Generic.Dictionary<uint, int> ProcedurePending =
		new System.Collections.Generic.Dictionary<uint, int>();

	/// <summary>启动分发线程（原厂 CModuleRstDispatcher::Start）。重复调用无副作用。</summary>
	internal static void Start()
	{
		lock (SyncRoot)
		{
			if (_thread != null)
			{
				return;
			}
			_thread = new Thread(DispatchLoop)
			{
				IsBackground = true,
				Name = "SevResultDispatcher"
			};
			// 原厂 PromotePriority：分发线程优先于普通后台线程，避免结果积压。
			try
			{
				_thread.Priority = ThreadPriority.AboveNormal;
			}
			catch (Exception)
			{
				// 某些运行环境不允许改优先级，属非关键项。
			}
			_thread.Start();
		}
	}

	/// <summary>停止分发线程并排空队列（原厂 Stop + WaitDispatchFinished）。</summary>
	internal static void Stop()
	{
		Thread worker;
		lock (SyncRoot)
		{
			worker = _thread;
			_thread = null;
		}
		if (worker == null)
		{
			return;
		}
		try
		{
			Queue.CompleteAdding();
			worker.Join(3000);
		}
		catch (Exception ex)
		{
			LogHelper.Error($"结果分发线程停止失败:{ex.Message}");
		}
	}

	/// <summary>
	/// 模块结果产生通知（服务端对外推送用）。进程内客户端不走这里——它由既有回调链接收；
	/// 进程外服务宿主订阅此事件，把结果编码后推给客户端（对应原厂服务端向上推送结果）。
	/// </summary>
	internal static Action<SevModule, object, uint> ResultProduced;

	/// <summary>触发结果产生通知；无订阅者时什么也不做。</summary>
	internal static void NotifyResultProduced(SevModule module, object result, uint executeCount)
	{
		// 进程内订阅者（可选）与进程外推送桥互相独立：任一为 null 都不影响另一个。
		ResultProduced?.Invoke(module, result, executeCount);
		SevResultPush.Raise(module.ID, executeCount, result);
	}

	/// <summary>投递一条模块结果分发（原厂 DispatchModuleRst）。</summary>
	/// <param name="processId">所属流程 ID；0 表示不计入流程等待</param>
	/// <param name="dispatch">回调</param>
	internal static void EnqueueModuleResult(uint processId, Action dispatch)
	{
		Enqueue(processId, dispatch);
	}

	/// <summary>
	/// 等待某流程已投递的结果分发全部完成（原厂 WaitProcedureFree）。
	/// 原厂按 (流程, 执行号) 维护事件对象并等待；单进程等价物是按流程计数归零。
	/// </summary>
	internal static bool WaitProcedureFree(uint processId, int timeoutMs)
	{
		int waited = 0;
		while (GetProcedurePending(processId) > 0)
		{
			if (waited >= timeoutMs)
			{
				return false;
			}
			Thread.Sleep(5);
			waited += 5;
		}
		return true;
	}

	private static int GetProcedurePending(uint processId)
	{
		if (processId == 0u)
		{
			return 0;
		}
		lock (SyncRoot)
		{
			return ProcedurePending.TryGetValue(processId, out int count) ? count : 0;
		}
	}

	private static void ChangeProcedurePending(uint processId, int delta)
	{
		if (processId == 0u)
		{
			return;
		}
		lock (SyncRoot)
		{
			ProcedurePending.TryGetValue(processId, out int count);
			count += delta;
			if (count <= 0)
			{
				ProcedurePending.Remove(processId);
			}
			else
			{
				ProcedurePending[processId] = count;
			}
		}
	}

	/// <summary>等待队列排空（原厂 WaitDispatchFinished）。</summary>
	internal static bool WaitForIdle(int timeoutMs)
	{
		int waited = 0;
		while (Volatile.Read(ref _pending) > 0)
		{
			if (waited >= timeoutMs)
			{
				return false;
			}
			Thread.Sleep(5);
			waited += 5;
		}
		return true;
	}

	private static void Enqueue(uint processId, Action dispatch)
	{
		if (dispatch == null)
		{
			return;
		}
		Start();
		ChangeProcedurePending(processId, 1);
		Interlocked.Increment(ref _pending);
		try
		{
			Queue.Add(() =>
			{
				try
				{
					dispatch();
				}
				finally
				{
					ChangeProcedurePending(processId, -1);
				}
			});
		}
		catch (InvalidOperationException)
		{
			// 队列已关闭（停止中）：直接同步执行，结果不丢。
			try
			{
				dispatch();
			}
			finally
			{
				ChangeProcedurePending(processId, -1);
				Interlocked.Decrement(ref _pending);
			}
		}
	}

	private static void DispatchLoop()
	{
		foreach (Action dispatch in Queue.GetConsumingEnumerable())
		{
			try
			{
				dispatch();
			}
			catch (Exception ex)
			{
				LogHelper.Error($"结果分发失败:{ex.Message}\r\n{ex.StackTrace}");
			}
			finally
			{
				Interlocked.Decrement(ref _pending);
			}
		}
	}
}
