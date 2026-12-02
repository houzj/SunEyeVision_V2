using System;
using System.Diagnostics;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Storage;

namespace SunEyeVision.Framework.Container.Registration;

[DebuggerDisplay("ContainerRegistration: MappedTo={Type?.Name ?? string.Empty},    {LifetimeManager?.GetType()?.Name}")]
public class ContainerRegistration : InternalRegistration
{
	public virtual Type Type { get; }

	public virtual LifetimeManager LifetimeManager => (LifetimeManager)Value;

	public ContainerRegistration(LinkedNode<Type, object> validators, Type mappedTo, LifetimeManager lifetimeManager, InjectionMember[] injectionMembers = null)
	{
		Type = mappedTo;
		Key = typeof(LifetimeManager);
		Value = lifetimeManager;
		LifetimeManager.InUse = true;
		InjectionMembers = injectionMembers;
		Next = validators;
	}
}
