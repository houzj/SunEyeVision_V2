using System;

namespace SunEyeVision.Framework.Container.Lifetime;

public class ContainerControlledTransientManager : LifetimeManager, IFactoryLifetimeManager, ITypeLifetimeManager
{
	public override bool InUse
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override void SetValue(object newValue, ILifetimeContainer container = null)
	{
		if (newValue is IDisposable item)
		{
			container?.Add(item);
		}
	}

	protected override LifetimeManager OnCreateLifetimeManager()
	{
		return this;
	}

	public override string ToString()
	{
		return "Lifetime:PerContainerTransient";
	}
}
