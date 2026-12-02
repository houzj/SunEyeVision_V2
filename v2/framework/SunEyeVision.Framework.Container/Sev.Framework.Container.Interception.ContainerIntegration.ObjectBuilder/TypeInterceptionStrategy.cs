using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Interception.ContainerIntegration.Selection;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;
using SunEyeVision.Framework.Container.Interception.Interceptors;
using SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Strategies;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration.ObjectBuilder;

public class TypeInterceptionStrategy : BuilderStrategy
{
	private class EffectiveInterceptionBehaviorsPolicy
	{
		public IEnumerable<IInterceptionBehavior> Behaviors { get; set; }

		public EffectiveInterceptionBehaviorsPolicy()
		{
			Behaviors = new List<IInterceptionBehavior>();
		}
	}

	private class DerivedTypeConstructorSelectorPolicy : ISelect<ConstructorInfo>
	{
		internal readonly Type InterceptingType;

		internal readonly ISelect<ConstructorInfo> OriginalConstructorSelectorPolicy;

		internal DerivedTypeConstructorSelectorPolicy(Type interceptingType, ISelect<ConstructorInfo> originalConstructorSelectorPolicy)
		{
			InterceptingType = interceptingType;
			OriginalConstructorSelectorPolicy = originalConstructorSelectorPolicy;
		}

		public IEnumerable<object> Select(Type type, IPolicySet registration)
		{
			object obj = OriginalConstructorSelectorPolicy.Select(type, registration).First();
			if (obj != null)
			{
				if (obj is ConstructorInfo constructorInfo)
				{
					ConstructorInfo info = constructorInfo;
					return new SelectedConstructor[1] { FromConstructorInfo(info, InterceptingType) };
				}
				if (obj is SelectedConstructor selectedConstructor)
				{
					SelectedConstructor selectedConstructor2 = selectedConstructor;
					return new SelectedConstructor[1] { FromSelectedConstructor(selectedConstructor2, InterceptingType) };
				}
				if (obj is MethodBase<ConstructorInfo> methodBase)
				{
					MethodBase<ConstructorInfo> methodBaseMember = methodBase;
					return new SelectedConstructor[1] { FromMethodBaseMember(methodBaseMember, InterceptingType) };
				}
			}
			throw new InvalidOperationException("Unknown type");
		}

		private static SelectedConstructor FromMethodBaseMember(MethodBase<ConstructorInfo> methodBaseMember, Type type)
		{
			ConstructorInfo constructorInfo = methodBaseMember.MemberInfo(type);
			object[] data = methodBaseMember.Data;
			return new SelectedConstructor(type.GetConstructor((from pi in constructorInfo.GetParameters()
				select pi.ParameterType).ToArray()), data);
		}

		private static SelectedConstructor FromSelectedConstructor(SelectedConstructor selectedConstructor, Type interceptingType)
		{
			ParameterInfo[] parameters = selectedConstructor.Constructor.GetParameters();
			ConstructorInfo constructor = interceptingType.GetConstructor(parameters.Select((ParameterInfo pi) => pi.ParameterType).ToArray());
			object[] parameters2 = parameters;
			return new SelectedConstructor(constructor, parameters2);
		}

		private static SelectedConstructor FromConstructorInfo(ConstructorInfo info, Type interceptingType)
		{
			ParameterInfo[] parameters = info.GetParameters();
			return new SelectedConstructor(interceptingType.GetConstructor(parameters.Select((ParameterInfo pi) => pi.ParameterType).ToArray()));
		}

		public static void SetPolicyForInterceptingType(ref BuilderContext context, Type interceptingType)
		{
			ISelect<ConstructorInfo> policy = BuilderStrategy.GetPolicy<ISelect<ConstructorInfo>>(ref context);
			if (!(policy is DerivedTypeConstructorSelectorPolicy derivedTypeConstructorSelectorPolicy))
			{
				context.Registration.Set(typeof(ISelect<ConstructorInfo>), new DerivedTypeConstructorSelectorPolicy(interceptingType, policy));
			}
			else if (derivedTypeConstructorSelectorPolicy.InterceptingType != interceptingType)
			{
				context.Registration.Set(typeof(ISelect<ConstructorInfo>), new DerivedTypeConstructorSelectorPolicy(interceptingType, derivedTypeConstructorSelectorPolicy.OriginalConstructorSelectorPolicy));
			}
		}
	}

	public override void PreBuildUp(ref BuilderContext context)
	{
		if (context.Existing != null)
		{
			return;
		}
		Type type = context.Type;
		ITypeInterceptionPolicy policyOrDefault = GetPolicyOrDefault<ITypeInterceptionPolicy>(ref context);
		if (policyOrDefault == null)
		{
			return;
		}
		ITypeInterceptor interceptor = policyOrDefault.GetInterceptor(ref context);
		if (interceptor.CanIntercept(type))
		{
			IInterceptionBehaviorsPolicy policyOrDefault2 = GetPolicyOrDefault<IInterceptionBehaviorsPolicy>(ref context);
			IEnumerable<IInterceptionBehavior> enumerable = ((policyOrDefault2 == null) ? Enumerable.Empty<IInterceptionBehavior>() : (from ib in policyOrDefault2.GetEffectiveBehaviors(ref context, interceptor, type, type)
				where ib.WillExecute
				select ib));
			IAdditionalInterfacesPolicy policyOrDefault3 = GetPolicyOrDefault<IAdditionalInterfacesPolicy>(ref context);
			IEnumerable<Type> enumerable2;
			if (policyOrDefault3 == null)
			{
				IEnumerable<Type> emptyTypes = Type.EmptyTypes;
				enumerable2 = emptyTypes;
			}
			else
			{
				enumerable2 = policyOrDefault3.AdditionalInterfaces;
			}
			IEnumerable<Type> additionalInterfaces = enumerable2;
			IInterceptionBehavior[] array = (enumerable as IInterceptionBehavior[]) ?? enumerable.ToArray();
			context.Registration.Set(typeof(EffectiveInterceptionBehaviorsPolicy), new EffectiveInterceptionBehaviorsPolicy
			{
				Behaviors = array
			});
			Type[] allAdditionalInterfaces = Intercept.GetAllAdditionalInterfaces(array, additionalInterfaces);
			Type interceptingType = interceptor.CreateProxyType(type, allAdditionalInterfaces);
			DerivedTypeConstructorSelectorPolicy.SetPolicyForInterceptingType(ref context, interceptingType);
		}
	}

	public override void PostBuildUp(ref BuilderContext context)
	{
		if (!(context.Existing is IInterceptingProxy interceptingProxy))
		{
			return;
		}
		EffectiveInterceptionBehaviorsPolicy effectiveInterceptionBehaviorsPolicy = (EffectiveInterceptionBehaviorsPolicy)context.Registration.Get(typeof(EffectiveInterceptionBehaviorsPolicy));
		if (effectiveInterceptionBehaviorsPolicy == null)
		{
			return;
		}
		foreach (IInterceptionBehavior behavior in effectiveInterceptionBehaviorsPolicy.Behaviors)
		{
			interceptingProxy.AddInterceptionBehavior(behavior);
		}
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
