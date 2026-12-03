using System;

namespace SunEyeVision.Framework.Container.Lifetime;

public class ExternallyControlledLifetimeManager : SynchronizedLifetimeManager, IInstanceLifetimeManager, ITypeLifetimeManager, IFactoryLifetimeManager
{
	private WeakReference _value;

	protected override object SynchronizedGetValue(ILifetimeContainer container = null)
	{
		if (_value == null)
		{
			return LifetimeManager.NoValue;
		}
		object target = _value.Target;
		if (target != null)
		{
			return target;
		}
		_value = null;
		return LifetimeManager.NoValue;
	}

	protected override void SynchronizedSetValue(object newValue, ILifetimeContainer container = null)
	{
		_value = new WeakReference(newValue);
	}

	public override void RemoveValue(ILifetimeContainer container = null)
	{
		_value = null;
	}

	protected override LifetimeManager OnCreateLifetimeManager()
	{
		return new ExternallyControlledLifetimeManager();
	}

	public override string ToString()
	{
		return "Lifetime:External";
	}
}
