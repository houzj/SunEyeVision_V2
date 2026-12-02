using System;
using SunEyeVision.Framework.Container.Extension;
using SunEyeVision.Framework.Container.Lifetime;

namespace SunEyeVision.Framework.Container;

public class DefaultLifetime : UnityContainerExtension
{
	public ITypeLifetimeManager TypeDefaultLifetime
	{
		get
		{
			return (ITypeLifetimeManager)((UnityContainer)Container).TypeLifetimeManager;
		}
		set
		{
			((UnityContainer)Container).TypeLifetimeManager = ((LifetimeManager)value) ?? throw new ArgumentNullException("Type Lifetime Manager can not be null");
		}
	}

	public IInstanceLifetimeManager InstanceDefaultLifetime
	{
		get
		{
			return (IInstanceLifetimeManager)((UnityContainer)Container).InstanceLifetimeManager;
		}
		set
		{
			((UnityContainer)Container).InstanceLifetimeManager = ((LifetimeManager)value) ?? throw new ArgumentNullException("Instance Lifetime Manager can not be null");
		}
	}

	public IFactoryLifetimeManager FactoryDefaultLifetime
	{
		get
		{
			return (IFactoryLifetimeManager)((UnityContainer)Container).FactoryLifetimeManager;
		}
		set
		{
			((UnityContainer)Container).FactoryLifetimeManager = ((LifetimeManager)value) ?? throw new ArgumentNullException("Factory Lifetime Manager can not be null");
		}
	}

	protected override void Initialize()
	{
	}
}
