using System;
using System.Threading;

namespace SunEyeVision.Framework.Container.Lifetime;

public abstract class SynchronizedLifetimeManager : LifetimeManager, IDisposable
{
	private readonly object _lock = new object();

	public static int ResolveTimeout = -1;

	public override object TryGetValue(ILifetimeContainer container = null)
	{
		if (Monitor.TryEnter(_lock))
		{
			object result = SynchronizedGetValue(container);
			Monitor.Exit(_lock);
			return result;
		}
		return LifetimeManager.NoValue;
	}

	public override object GetValue(ILifetimeContainer container = null)
	{
		if (Monitor.TryEnter(_lock, ResolveTimeout))
		{
			object obj = SynchronizedGetValue(container);
			if (LifetimeManager.NoValue != obj)
			{
				Monitor.Exit(_lock);
			}
			return obj;
		}
		throw new TimeoutException("Failed to enter a monitor");
	}

	protected abstract object SynchronizedGetValue(ILifetimeContainer container);

	public override void SetValue(object newValue, ILifetimeContainer container = null)
	{
		SynchronizedSetValue(newValue, container);
		TryExit();
	}

	protected abstract void SynchronizedSetValue(object newValue, ILifetimeContainer container);

	public void Recover()
	{
		TryExit();
	}

	protected virtual void TryExit()
	{
		if (!Monitor.IsEntered(_lock))
		{
			return;
		}
		try
		{
			Monitor.Exit(_lock);
		}
		catch (SynchronizationLockException)
		{
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		TryExit();
	}
}
