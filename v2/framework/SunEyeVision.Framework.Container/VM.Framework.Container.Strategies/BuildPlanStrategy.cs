using System;
using System.Globalization;
using System.Linq;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Exceptions;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Registration;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Strategies;

public class BuildPlanStrategy : BuilderStrategy
{
	public override bool RequiredToBuildType(IUnityContainer container, Type type, InternalRegistration registration, params InjectionMember[] injectionMembers)
	{
		registration.BuildRequired = (injectionMembers != null && injectionMembers.Any((InjectionMember m) => m.BuildRequired)) || (registration is ContainerRegistration containerRegistration && containerRegistration.LifetimeManager is PerResolveLifetimeManager);
		return true;
	}

	public override void PreBuildUp(ref BuilderContext context)
	{
		ResolveDelegate<BuilderContext> resolveDelegate = context.Registration.Get<ResolveDelegate<BuilderContext>>() ?? ((ResolveDelegate<BuilderContext>)GetGeneric(ref context, typeof(ResolveDelegate<BuilderContext>)));
		if (resolveDelegate == null)
		{
			if (!(context.Registration is ContainerRegistration) && context.RegistrationType.IsGenericTypeDefinition)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "The type {0} is an open generic type. An open generic type cannot be resolved.", new object[1] { context.RegistrationType.FullName }), new InvalidRegistrationException());
			}
			if (context.Type.IsArray && context.Type.GetArrayRank() > 1)
			{
				throw new ArgumentException($"Invalid array {context.Type}. Only arrays of rank 1 are supported", new InvalidRegistrationException());
			}
			ResolveDelegateFactory resolveDelegateFactory = context.Registration.Get<ResolveDelegateFactory>() ?? ((ResolveDelegateFactory)(context.Get(context.Type, "ALL", typeof(ResolveDelegateFactory)) ?? GetGeneric(ref context, typeof(ResolveDelegateFactory)) ?? context.Get(null, null, typeof(ResolveDelegateFactory))));
			if (resolveDelegateFactory == null)
			{
				throw new ResolutionFailedException(context.Type, context.Name, $"Failed to find Resolve Delegate Factory for Type {context.Type}");
			}
			resolveDelegate = resolveDelegateFactory(ref context);
			context.Registration.Set(typeof(ResolveDelegate<BuilderContext>), resolveDelegate);
			context.Existing = resolveDelegate(ref context);
		}
		else
		{
			context.Existing = resolveDelegate(ref context);
		}
	}

	protected static TPolicyInterface Get_Policy<TPolicyInterface>(ref BuilderContext context, Type type, string name)
	{
		return (TPolicyInterface)(GetGeneric(ref context, typeof(TPolicyInterface), type, name) ?? context.Get(null, null, typeof(TPolicyInterface)));
	}

	protected static object GetGeneric(ref BuilderContext context, Type policyInterface)
	{
		if (context.Registration is ContainerRegistration && null != context.Type)
		{
			if (context.Type.IsGenericType)
			{
				Type genericTypeDefinition = context.Type.GetGenericTypeDefinition();
				return context.Get(genericTypeDefinition, context.Name, policyInterface) ?? context.Get(genericTypeDefinition, "ALL", policyInterface);
			}
		}
		else if (context.RegistrationType.IsGenericType)
		{
			Type genericTypeDefinition2 = context.RegistrationType.GetGenericTypeDefinition();
			return context.Get(genericTypeDefinition2, context.Name, policyInterface) ?? context.Get(genericTypeDefinition2, "ALL", policyInterface);
		}
		return null;
	}

	protected static object GetGeneric(ref BuilderContext context, Type policyInterface, Type type, string name)
	{
		if (type.IsGenericType)
		{
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return context.Get(genericTypeDefinition, name, policyInterface) ?? context.Get(genericTypeDefinition, "ALL", policyInterface);
		}
		return null;
	}
}
