using System;
using System.Threading;

namespace SunEyeVision.SourceCommon.VMUtility;

public class STPStartInfo : WIGStartInfo
{
	private int _idleTimeout = 60000;

	private int _minWorkerThreads = 0;

	private int _maxWorkerThreads = 25;

	private ThreadPriority _threadPriority = ThreadPriority.Normal;

	private string _performanceCounterInstanceName = SmartThreadPool.DefaultPerformanceCounterInstanceName;

	private bool _areThreadsBackground = true;

	private bool _enableLocalPerformanceCounters;

	private string _threadPoolName = "SmartThreadPool";

	private int? _maxStackSize = SmartThreadPool.DefaultMaxStackSize;

	private int? _maxQueueLength = SmartThreadPool.DefaultMaxQueueLength;

	private ApartmentState _apartmentState = ApartmentState.Unknown;

	public virtual int IdleTimeout
	{
		get
		{
			return _idleTimeout;
		}
		set
		{
			ThrowIfReadOnly();
			_idleTimeout = value;
		}
	}

	public virtual int MinWorkerThreads
	{
		get
		{
			return _minWorkerThreads;
		}
		set
		{
			ThrowIfReadOnly();
			_minWorkerThreads = value;
		}
	}

	public virtual int MaxWorkerThreads
	{
		get
		{
			return _maxWorkerThreads;
		}
		set
		{
			ThrowIfReadOnly();
			_maxWorkerThreads = value;
		}
	}

	public virtual ThreadPriority ThreadPriority
	{
		get
		{
			return _threadPriority;
		}
		set
		{
			ThrowIfReadOnly();
			_threadPriority = value;
		}
	}

	public virtual string ThreadPoolName
	{
		get
		{
			return _threadPoolName;
		}
		set
		{
			ThrowIfReadOnly();
			_threadPoolName = value;
		}
	}

	public virtual string PerformanceCounterInstanceName
	{
		get
		{
			return _performanceCounterInstanceName;
		}
		set
		{
			ThrowIfReadOnly();
			_performanceCounterInstanceName = value;
		}
	}

	public virtual bool EnableLocalPerformanceCounters
	{
		get
		{
			return _enableLocalPerformanceCounters;
		}
		set
		{
			ThrowIfReadOnly();
			_enableLocalPerformanceCounters = value;
		}
	}

	public virtual bool AreThreadsBackground
	{
		get
		{
			return _areThreadsBackground;
		}
		set
		{
			ThrowIfReadOnly();
			_areThreadsBackground = value;
		}
	}

	public virtual int? MaxQueueLength
	{
		get
		{
			return _maxQueueLength;
		}
		set
		{
			ThrowIfReadOnly();
			_maxQueueLength = value;
		}
	}

	public ApartmentState ApartmentState
	{
		get
		{
			return _apartmentState;
		}
		set
		{
			ThrowIfReadOnly();
			_apartmentState = value;
		}
	}

	public int? MaxStackSize
	{
		get
		{
			return _maxStackSize;
		}
		set
		{
			ThrowIfReadOnly();
			if (value.HasValue && value.Value < 0)
			{
				throw new ArgumentOutOfRangeException("value", "Value must be greater than 0.");
			}
			_maxStackSize = value;
		}
	}

	public STPStartInfo()
	{
		_performanceCounterInstanceName = SmartThreadPool.DefaultPerformanceCounterInstanceName;
		_threadPriority = ThreadPriority.Normal;
		_maxWorkerThreads = 25;
		_idleTimeout = 60000;
		_minWorkerThreads = 0;
	}

	public STPStartInfo(STPStartInfo stpStartInfo)
		: base(stpStartInfo)
	{
		_idleTimeout = stpStartInfo.IdleTimeout;
		_minWorkerThreads = stpStartInfo.MinWorkerThreads;
		_maxWorkerThreads = stpStartInfo.MaxWorkerThreads;
		_threadPriority = stpStartInfo.ThreadPriority;
		_performanceCounterInstanceName = stpStartInfo.PerformanceCounterInstanceName;
		_enableLocalPerformanceCounters = stpStartInfo._enableLocalPerformanceCounters;
		_threadPoolName = stpStartInfo._threadPoolName;
		_areThreadsBackground = stpStartInfo.AreThreadsBackground;
		_maxQueueLength = stpStartInfo.MaxQueueLength;
		_apartmentState = stpStartInfo._apartmentState;
		_maxStackSize = stpStartInfo._maxStackSize;
	}

	public new STPStartInfo AsReadOnly()
	{
		return new STPStartInfo(this)
		{
			_readOnly = true
		};
	}
}
