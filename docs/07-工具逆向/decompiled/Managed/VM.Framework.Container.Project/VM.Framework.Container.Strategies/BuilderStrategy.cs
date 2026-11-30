using System;
using VM.Framework.Container.Builder;
using VM.Framework.Container.Injection;
using VM.Framework.Container.Registration;

namespace VM.Framework.Container.Strategies;

public abstract class BuilderStrategy
{
	public virtual void PreBuildUp(ref BuilderContext context)
	{
	}

	public virtual void PostBuildUp(ref BuilderContext context)
	{
	}

	public virtual bool RequiredToBuildType(IUnityContainer container, Type type, InternalRegistration registration, params InjectionMember[] injectionMembers)
	{
		return true;
	}

	public virtual bool RequiredToResolveInstance(IUnityContainer container, InternalRegistration registration)
	{
		return false;
	}

	public static TPolicyInterface GetPolicy<TPolicyInterface>(ref BuilderContext context)
	{
		return (TPolicyInterface)(context.Get(context.RegistrationType, context.Name, typeof(TPolicyInterface)) ?? (context.RegistrationType.IsGenericType ? (context.Get(context.RegistrationType.GetGenericTypeDefinition(), context.Name, typeof(TPolicyInterface)) ?? context.Get(null, null, typeof(TPolicyInterface))) : context.Get(null, null, typeof(TPolicyInterface))));
	}
}
