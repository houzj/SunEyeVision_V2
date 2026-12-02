using System;

namespace SunEyeVision.Framework.Container.Lifetime;

public class ContainerControlledLifetimeManager : SynchronizedLifetimeManager, IInstanceLifetimeManager, IFactoryLifetimeManager, ITypeLifetimeManager
{
	protected object Value = LifetimeManager.NoValue;

	public object Scope { get; set; }

	public ContainerControlledLifetimeManager()
	{
		Set = base.SetValue;
		Get = base.GetValue;
		TryGet = base.TryGetValue;
	}

	public override object GetValue(ILifetimeContainer container = null)
	{
		return Get(container);
	}

	public override void SetValue(object newValue, ILifetimeContainer container = null)
	{
		Set(newValue, container);
		Set = (object o, ILifetimeContainer c) =>
		{
			throw new InvalidOperationException("ContainerControlledLifetimeManager can only be set once");
		};
		Get = SynchronizedGetValue;
		TryGet = SynchronizedGetValue;
	}

	protected override object SynchronizedGetValue(ILifetimeContainer container = null)
	{
		return Value;
	}

	protected override void SynchronizedSetValue(object newValue, ILifetimeContainer container = null)
	{
		Value = newValue;
	}

	public override void RemoveValue(ILifetimeContainer container = null)
	{
		Dispose();
	}

	protected override LifetimeManager OnCreateLifetimeManager()
	{
		return new ContainerControlledLifetimeManager
		{
			Scope = Scope
		};
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (LifetimeManager.NoValue != Value)
			{
				if (Value is IDisposable disposable)
				{
					disposable.Dispose();
				}
				Value = LifetimeManager.NoValue;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	public override string ToString()
	{
		return "Lifetime:PerContainer";
	}
}
