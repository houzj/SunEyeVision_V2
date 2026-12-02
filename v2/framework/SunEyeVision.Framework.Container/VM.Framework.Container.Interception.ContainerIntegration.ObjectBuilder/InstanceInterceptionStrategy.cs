using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;
using SunEyeVision.Framework.Container.Interception.Interceptors;
using SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;
using SunEyeVision.Framework.Container.Strategies;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration.ObjectBuilder;

public class InstanceInterceptionStrategy : BuilderStrategy
{
	public override void PostBuildUp(ref BuilderContext context)
	{
		if (context.Existing is IInterceptingProxy)
		{
			return;
		}
		IInstanceInterceptionPolicy instanceInterceptionPolicy = FindInterceptionPolicy<IInstanceInterceptionPolicy>(ref context, probeOriginalKey: true);
		if (instanceInterceptionPolicy == null)
		{
			return;
		}
		IInstanceInterceptor interceptor = instanceInterceptionPolicy.GetInterceptor(ref context);
		IInterceptionBehaviorsPolicy interceptionBehaviorsPolicy = FindInterceptionPolicy<IInterceptionBehaviorsPolicy>(ref context, probeOriginalKey: true);
		if (interceptionBehaviorsPolicy != null)
		{
			IAdditionalInterfacesPolicy additionalInterfacesPolicy = FindInterceptionPolicy<IAdditionalInterfacesPolicy>(ref context, probeOriginalKey: false);
			IEnumerable<Type> enumerable;
			if (additionalInterfacesPolicy == null)
			{
				IEnumerable<Type> emptyTypes = Type.EmptyTypes;
				enumerable = emptyTypes;
			}
			else
			{
				enumerable = additionalInterfacesPolicy.AdditionalInterfaces;
			}
			IEnumerable<Type> additionalInterfaces = enumerable;
			Type registrationType = context.RegistrationType;
			Type type = context.Existing.GetType();
			IInterceptionBehavior[] array = interceptionBehaviorsPolicy.GetEffectiveBehaviors(ref context, interceptor, registrationType, type).ToArray();
			if (array.Length != 0)
			{
				context.Existing = Intercept.ThroughProxyWithAdditionalInterfaces(registrationType, context.Existing, interceptor, array, additionalInterfaces);
			}
		}
	}

	private static T FindInterceptionPolicy<T>(ref BuilderContext context, bool probeOriginalKey) where T : class
	{
		T policyOrDefault = GetPolicyOrDefault<T>(ref context);
		if (policyOrDefault != null)
		{
			return policyOrDefault;
		}
		if (!probeOriginalKey)
		{
			return null;
		}
		return GetPolicyOrDefault<T>(ref context);
	}

	public static TPolicyInterface GetPolicyOrDefault<TPolicyInterface>(ref BuilderContext context)
	{
		return (TPolicyInterface)(GetNamedPolicy(ref context, context.RegistrationType, context.Name) ?? GetNamedPolicy(ref context, context.RegistrationType, "ALL"));
		static object GetNamedPolicy(ref BuilderContext c, Type t, string n)
		{
			object obj = c.Get(t, n, typeof(TPolicyInterface));
			if (obj == null)
			{
				if (!t.IsGenericType)
				{
					return c.Get(null, null, typeof(TPolicyInterface));
				}
				obj = c.Get(t.GetGenericTypeDefinition(), n, typeof(TPolicyInterface)) ?? c.Get(null, null, typeof(TPolicyInterface));
			}
			return obj;
		}
	}
}
