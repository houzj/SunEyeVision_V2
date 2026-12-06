using System;
using System.Collections.Generic;
using System.Threading;
using SunEyeVision.Log;

namespace SunEyeVision.ModuleFrame;

/// <summary>
/// 结果分发器（服务端等价物）。
///
/// 原厂位置：<c>ModuleFrame.dll</c> 的 <c>CModuleRstDispatcher</c>。
/// 原厂按 <b>(流程, 执行号)</b> 成批：投递模块结果时先为该键准备一个完成事件，
/// 工作项进队列后唤醒分发线程；流程侧按同一个键等待整批分发完成
/// （ModuleFrame/02348_1800d3830:24-71 建/复位 (流程,执行号) 事件并压队列，
/// ModuleFrame/02355_1800d5750:37-160 按 (流程,执行号) 等事件、50ms 一片循环等待）。
///
/// 为什么必须离开执行线程回调：原厂结果由服务端线程分发到客户端，客户端回调不在执行线程上
/// （ModuleFrame/02348_1800d3830:115-135 入队后 SetEvent 唤醒），
/// 若在模块执行线程里直接回调，UI 侧的结果缓存交换会与下一轮执行互相阻塞。
/// </summary>
internal static class SevResultDispatcher
{
	private static readonly object SyncRoot = new object();

	/// <summary>待分发工作项（原厂队列 list，ModuleFrame/02348_1800d3830:115-125）。</summary>
	private static readonly Queue<Action> PendingWork = new Queue<Action>();

	/// <summary>唤醒分发线程的事件（原厂 SetEvent(param_1 + 0x10)，ModuleFrame/02348_1800d3830:131）。</summary>
	private static readonly AutoResetEvent WorkArrived = new AutoResetEvent(false);

	/// <summary>
	/// (流程, 执行号) → 该批次的完成信号。原厂对应 param_1 + 0x20 的
	/// map&lt;(processId, executeCount), HANDLE&gt;（ModuleFrame/02348_1800d3830:50-71）。
	/// </summary>
	private static readonly Dictionary<BatchKey, BatchState> Batches = new Dictionary<BatchKey, BatchState>();

	private static Thread _thread;

	private readonly struct BatchKey : IEquatable<BatchKey>
	{
		internal readonly uint ProcessId;

		internal readonly uint ExecuteCount;

		internal BatchKey(uint processId, uint executeCount)
		{
			ProcessId = processId;
			ExecuteCount = executeCount;
		}

		public bool Equals(BatchKey other)
		{
			return ProcessId == other.ProcessId && ExecuteCount == other.ExecuteCount;
		}

		public override bool Equals(object obj)
		{
			return obj is BatchKey other && Equals(other);
		}

		public override int GetHashCode()
		{
			return (int)(ProcessId * 397u ^ ExecuteCount);
		}
	}

	private sealed class BatchState
	{
		/// <summary>本批次尚未分发完的工作项数。</summary>
		internal int Pending;

		/// <summary>批次分发完成信号（原厂 CreateEvent/ResetEvent/SetEvent）。</summary>
		internal readonly ManualResetEventSlim Done = new ManualResetEventSlim(false);
	}

	/// <summary>
	/// 投递一条模块结果分发（原厂 CModuleRstDispatcher::DispatchModuleRst）。
	/// </summary>
	/// <param name="processId">所属流程 ID</param>
	/// <param name="executeCount">本次执行号；与流程 ID 一起构成批次键</param>
	/// <param name="dispatch">回调</param>
	internal static void EnqueueModuleResult(uint processId, uint executeCount, Action dispatch)
	{
		if (dispatch == null)
		{
			return;
		}
		Start();
		lock (SyncRoot)
		{
			BatchState batch = GetOrCreateBatchLocked(new BatchKey(processId, executeCount));
			// 原厂：批次已有事件时 ResetEvent，保证等待方等的是「本批全部到齐」
			// （ModuleFrame/02348_1800d3830:65-71）。
			batch.Done.Reset();
			batch.Pending++;
			PendingWork.Enqueue(() =>
			{
				try
				{
					dispatch();
				}
				finally
				{
					CompleteOne(processId, executeCount);
				}
			});
		}
		WorkArrived.Set();
	}

	/// <summary>
	/// 等待某流程某次执行的结果分发全部完成（原厂 CModuleRstDispatcher::WaitProcedureFree）。
	/// </summary>
	/// <remarks>
	/// 原厂按 (流程, 执行号) 取完成事件并以 50ms 超时循环等待，直到事件置位
	/// （ModuleFrame/02355_1800d5750:157-160）。没有该批次（本次执行没有投递过结果）视为已完成，
	/// 避免删除流程时在无批次键上永久阻塞。
	/// </remarks>
	/// <returns>true 表示已分发完；false 表示超时。</returns>
	internal static bool WaitProcedureFree(uint processId, uint executeCount, int timeoutMs)
	{
		BatchState batch;
		lock (SyncRoot)
		{
			if (!Batches.TryGetValue(new BatchKey(processId, executeCount), out batch))
			{
				return true;
			}
		}
		int waited = 0;
		while (true)
		{
			if (batch.Done.Wait(50))
			{
				return true;
			}
			waited += 50;
			if (waited >= timeoutMs)
			{
				return false;
			}
		}
	}

	private static BatchState GetOrCreateBatchLocked(BatchKey key)
	{
		if (Batches.TryGetValue(key, out BatchState batch))
		{
			return batch;
		}
		// 原厂键表在流程结束/删除时回收（CModuleRstCache 的 (流程,执行号) 表同源）。
		// 单进程等价物：同一流程只保留「未完成批次 + 当前批次」，避免长循环累积键。
		PruneCompletedBatchesLocked(key.ProcessId, key.ExecuteCount);
		batch = new BatchState();
		Batches[key] = batch;
		return batch;
	}

	private static void PruneCompletedBatchesLocked(uint processId, uint executeCount)
	{
		List<BatchKey> stale = null;
		foreach (KeyValuePair<BatchKey, BatchState> pair in Batches)
		{
			if (pair.Key.ProcessId == processId
				&& pair.Key.ExecuteCount != executeCount
				&& pair.Value.Pending == 0)
			{
				stale ??= new List<BatchKey>();
				stale.Add(pair.Key);
			}
		}
		if (stale == null)
		{
			return;
		}
		foreach (BatchKey key in stale)
		{
			// 不 Dispose：可能仍有等待方持有该批次引用，交给 GC 回收，避免等待方命中已释放对象。
			Batches.Remove(key);
		}
	}

	private static void CompleteOne(uint processId, uint executeCount)
	{
		lock (SyncRoot)
		{
			if (!Batches.TryGetValue(new BatchKey(processId, executeCount), out BatchState batch))
			{
				return;
			}
			batch.Pending--;
			if (batch.Pending <= 0)
			{
				batch.Pending = 0;
				// 原厂分发线程处理完该批次后置位完成事件（ModuleFrame/02355_1800d5750:157 等到的就是它）。
				batch.Done.Set();
			}
		}
	}

	/// <summary>启动分发线程（原厂 CModuleRstDispatcher::Start）。重复调用无副作用。</summary>
	private static void Start()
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
			catch (Exception ex)
			{
				LogHelper.Error($"结果分发线程设置优先级失败:{ex.Message}");
			}
			_thread.Start();
		}
	}

	private static void DispatchLoop()
	{
		while (true)
		{
			WorkArrived.WaitOne();
			while (true)
			{
				Action work;
				lock (SyncRoot)
				{
					if (PendingWork.Count == 0)
					{
						break;
					}
					work = PendingWork.Dequeue();
				}
				try
				{
					work();
				}
				catch (Exception ex)
				{
					LogHelper.Error($"结果分发失败:{ex.Message}\r\n{ex.StackTrace}");
				}
			}
		}
	}
}
