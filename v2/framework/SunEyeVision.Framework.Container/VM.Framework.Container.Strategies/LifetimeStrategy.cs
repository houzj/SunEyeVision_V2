using System;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Registration;

namespace SunEyeVision.Framework.Container.Strategies;

public class LifetimeStrategy : BuilderStrategy
{
	private readonly object _genericLifetimeManagerLock = new object();

	public override void PreBuildUp(ref BuilderContext context)
	{
		LifetimeManager lifetimeManager = null;
		if (context.Registration is ContainerRegistration containerRegistration)
		{
			lifetimeManager = containerRegistration.LifetimeManager;
		}
		if (lifetimeManager == null || lifetimeManager is PerResolveLifetimeManager)
		{
			lifetimeManager = (LifetimeManager)context.Get(typeof(LifetimeManager));
		}
		if (lifetimeManager == null)
		{
			if (!context.RegistrationType.IsGenericType)
			{
				return;
			}
			LifetimeManager lifetimeManager2 = (LifetimeManager)context.Get(context.Type.GetGenericTypeDefinition(), context.Name, typeof(LifetimeManager));
			if (lifetimeManager2 == null)
			{
				return;
			}
			lock (_genericLifetimeManagerLock)
			{
				lifetimeManager = (LifetimeManager)context.Registration.Get(typeof(LifetimeManager));
				if (lifetimeManager == null)
				{
					lifetimeManager = lifetimeManager2.CreateLifetimePolicy();
					context.Registration.Set(typeof(LifetimeManager), lifetimeManager);
					if (lifetimeManager is IDisposable)
					{
						ILifetimeContainer lifetimeContainer;
						if (!(lifetimeManager is ContainerControlledLifetimeManager containerControlledLifetimeManager))
						{
							lifetimeContainer = context.Lifetime;
						}
						else
						{
							ILifetimeContainer lifetimeContainer2 = ((UnityContainer)containerControlledLifetimeManager.Scope)?.LifetimeContainer;
							lifetimeContainer = lifetimeContainer2 ?? context.Lifetime;
						}
						lifetimeContainer.Add(lifetimeManager);
					}
				}
			}
		}
		if (lifetimeManager is SynchronizedLifetimeManager requiresRecovery)
		{
			context.RequiresRecovery = requiresRecovery;
		}
		object value = lifetimeManager.GetValue(context.Lifetime);
		if (LifetimeManager.NoValue != value)
		{
			context.Existing = value;
			context.BuildComplete = true;
		}
	}

	public override void PostBuildUp(ref BuilderContext context)
	{
		LifetimeManager lifetimeManager = null;
		if (context.Registration is ContainerRegistration containerRegistration)
		{
			lifetimeManager = containerRegistration.LifetimeManager;
		}
		if (lifetimeManager == null || lifetimeManager is PerResolveLifetimeManager)
		{
			lifetimeManager = (LifetimeManager)context.Get(typeof(LifetimeManager));
		}
		if (LifetimeManager.NoValue != context.Existing)
		{
			lifetimeManager?.SetValue(context.Existing, context.Lifetime);
		}
	}

	public override bool RequiredToBuildType(IUnityContainer container, Type type, InternalRegistration registration, params InjectionMember[] injectionMembers)
	{
		object obj = registration.Get(typeof(LifetimeManager));
		if (obj != null)
		{
			if (!(obj is TransientLifetimeManager))
			{
				return true;
			}
			return false;
		}
		if (!(registration is ContainerRegistration) && null != type && type.IsGenericType)
		{
			return true;
		}
		return false;
	}

	public override bool RequiredToResolveInstance(IUnityContainer container, InternalRegistration registration)
	{
		return true;
	}
}
