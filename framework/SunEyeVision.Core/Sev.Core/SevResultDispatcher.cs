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
/// <item><c>DispatchProcedureStatus</c> → <see cref="EnqueueProcedureStatus"/></item>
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

	/// <summary>投递一条模块结果分发（原厂 DispatchModuleRst）。</summary>
	internal static void EnqueueModuleResult(Action dispatch)
	{
		Enqueue(dispatch);
	}

	/// <summary>投递一条流程状态分发（原厂 DispatchProcedureStatus）。</summary>
	internal static void EnqueueProcedureStatus(Action dispatch)
	{
		Enqueue(dispatch);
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

	private static void Enqueue(Action dispatch)
	{
		if (dispatch == null)
		{
			return;
		}
		Start();
		Interlocked.Increment(ref _pending);
		try
		{
			Queue.Add(dispatch);
		}
		catch (InvalidOperationException)
		{
			// 队列已关闭（停止中）：直接同步执行，结果不丢。
			Interlocked.Decrement(ref _pending);
			dispatch();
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
