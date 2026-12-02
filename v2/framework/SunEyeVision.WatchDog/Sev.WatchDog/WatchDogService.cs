using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using SunEyeVision.Utility;

namespace SunEyeVision.WatchDog;

public class WatchDogService : IDisposable
{
	private static SmartThreadPool _DogPool;

	private bool _dispose = false;

	public bool IsRunning = false;

	private IProduceWork _produceWork = new ProduceWork();

	private Queue<IWorkBase> _AliveWorks = new Queue<IWorkBase>();

	private static readonly WatchDogService instance;

	public static WatchDogService Instance => instance;

	static WatchDogService()
	{
		instance = new WatchDogService();
	}

	private WatchDogService()
	{
		_DogPool = ThreadService.CreateNewPool(20, 1);
	}

	~WatchDogService()
	{
		Dispose(dispose: false);
	}

	public void Register(MonitorOperator monitorOper, RecordOperator[] recordOpers, int seconds = 8000)
	{
		if (monitorOper == MonitorOperator.UIStuckMonitor)
		{
			RegisterIndependent(monitorOper, recordOpers, seconds);
			return;
		}
		IWorkBase item = _produceWork.CreateWorkerBase(monitorOper, recordOpers, seconds);
		_AliveWorks.Enqueue(item);
	}

	private void RegisterIndependent(MonitorOperator monitorOper, RecordOperator[] recordOpers, int seconds = 8000)
	{
		IWorkBase baseWork = _produceWork.CreateWorkerBase(monitorOper, recordOpers, seconds);
		baseWork.IndependentWork = true;
		_AliveWorks.Enqueue(baseWork);
		Thread thread = new Thread(() =>
		{
			baseWork.Work();
		})
		{
			IsBackground = true,
			Priority = ThreadPriority.Highest
		};
		thread.Start();
	}

	public void Start()
	{
		foreach (IWorkBase item in _AliveWorks.ToList())
		{
			if (!item.IndependentWork)
			{
				_DogPool.QueueWorkItem((IWorkBase x) =>
				{
					x.Work();
				}, item);
			}
		}
		IsRunning = true;
	}

	public void Stop()
	{
		while (_AliveWorks.Count > 0)
		{
			IWorkBase workBase = _AliveWorks.Dequeue();
			workBase.Dispose();
		}
		IsRunning = false;
	}

	private void Dispose(bool dispose)
	{
		if (!_dispose)
		{
			_dispose = true;
			Stop();
			_DogPool.Shutdown();
		}
	}

	public void Dispose()
	{
		Dispose(dispose: true);
		GC.SuppressFinalize(this);
	}
}
