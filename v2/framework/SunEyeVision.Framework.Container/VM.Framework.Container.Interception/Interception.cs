using System;
using System.Globalization;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Extension;
using SunEyeVision.Framework.Container.Interception.ContainerIntegration;
using SunEyeVision.Framework.Container.Interception.ContainerIntegration.ObjectBuilder;
using SunEyeVision.Framework.Container.Interception.Interceptors;
using SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;
using SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;
using SunEyeVision.Framework.Container.Interception.PolicyInjection;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Policies;
using SunEyeVision.Framework.Container.Interception.Properties;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception;

public class Interception : UnityContainerExtension
{
	protected override void Initialize()
	{
		Context.Strategies.Add(new InstanceInterceptionStrategy(), UnityBuildStage.Lifetime);
		Context.Strategies.Add(new TypeInterceptionStrategy(), UnityBuildStage.PreCreation);
		Context.Container.RegisterInstance(typeof(AttributeDrivenPolicy).AssemblyQualifiedName, (InjectionPolicy)new AttributeDrivenPolicy());
	}

	public Interception SetInterceptorFor(Type typeToIntercept, string name, ITypeInterceptor interceptor)
	{
		Guard.ArgumentNotNull(typeToIntercept, "typeToIntercept");
		Guard.ArgumentNotNull(interceptor, "interceptor");
		GuardTypeInterceptable(typeToIntercept, interceptor);
		NamedTypeBuildKey namedTypeBuildKey = new NamedTypeBuildKey(typeToIntercept, name);
		FixedTypeInterceptionPolicy policy = new FixedTypeInterceptionPolicy(interceptor);
		Context.Policies.Set(namedTypeBuildKey.Type, namedTypeBuildKey.Name, typeof(ITypeInterceptionPolicy), policy);
		InterceptionBehaviorsPolicy interceptionBehaviorsPolicy = new InterceptionBehaviorsPolicy();
		interceptionBehaviorsPolicy.AddBehaviorKey(NamedTypeBuildKey.Make<PolicyInjectionBehavior>());
		Context.Policies.Set(namedTypeBuildKey.Type, namedTypeBuildKey.Name, typeof(IInterceptionBehaviorsPolicy), interceptionBehaviorsPolicy);
		return this;
	}

	public Interception SetInterceptorFor(Type typeToIntercept, ITypeInterceptor interceptor)
	{
		return SetInterceptorFor(typeToIntercept, null, interceptor);
	}

	public Interception SetInterceptorFor<T>(string name, ITypeInterceptor interceptor)
	{
		return SetInterceptorFor(typeof(T), name, interceptor);
	}

	public Interception SetInterceptorFor<T>(ITypeInterceptor interceptor)
	{
		return SetInterceptorFor(typeof(T), null, interceptor);
	}

	public Interception SetInterceptorFor(Type typeToIntercept, string name, IInstanceInterceptor interceptor)
	{
		Guard.ArgumentNotNull(typeToIntercept, "typeToIntercept");
		Guard.ArgumentNotNull(interceptor, "interceptor");
		GuardTypeInterceptable(typeToIntercept, interceptor);
		NamedTypeBuildKey namedTypeBuildKey = new NamedTypeBuildKey(typeToIntercept, name);
		FixedInstanceInterceptionPolicy policy = new FixedInstanceInterceptionPolicy(interceptor);
		Context.Policies.Set(namedTypeBuildKey.Type, namedTypeBuildKey.Name, typeof(IInstanceInterceptionPolicy), policy);
		InterceptionBehaviorsPolicy interceptionBehaviorsPolicy = new InterceptionBehaviorsPolicy();
		interceptionBehaviorsPolicy.AddBehaviorKey(NamedTypeBuildKey.Make<PolicyInjectionBehavior>());
		Context.Policies.Set(namedTypeBuildKey.Type, namedTypeBuildKey.Name, typeof(IInterceptionBehaviorsPolicy), interceptionBehaviorsPolicy);
		return this;
	}

	public Interception SetDefaultInterceptorFor(Type typeToIntercept, ITypeInterceptor interceptor)
	{
		Guard.ArgumentNotNull(typeToIntercept, "typeToIntercept");
		Guard.ArgumentNotNull(interceptor, "interceptor");
		GuardTypeInterceptable(typeToIntercept, interceptor);
		Context.Policies.Set(typeToIntercept, "ALL", typeof(ITypeInterceptionPolicy), new FixedTypeInterceptionPolicy(interceptor));
		InterceptionBehaviorsPolicy interceptionBehaviorsPolicy = new InterceptionBehaviorsPolicy();
		interceptionBehaviorsPolicy.AddBehaviorKey(NamedTypeBuildKey.Make<PolicyInjectionBehavior>());
		Context.Policies.Set(typeToIntercept, "ALL", typeof(IInterceptionBehaviorsPolicy), interceptionBehaviorsPolicy);
		return this;
	}

	public Interception SetDefaultInterceptorFor<TTypeToIntercept>(ITypeInterceptor interceptor)
	{
		return SetDefaultInterceptorFor(typeof(TTypeToIntercept), interceptor);
	}

	public Interception SetInterceptorFor(Type typeToIntercept, IInstanceInterceptor interceptor)
	{
		return SetInterceptorFor(typeToIntercept, null, interceptor);
	}

	public Interception SetInterceptorFor<T>(string name, IInstanceInterceptor interceptor)
	{
		return SetInterceptorFor(typeof(T), name, interceptor);
	}

	public Interception SetInterceptorFor<T>(IInstanceInterceptor interceptor)
	{
		return SetInterceptorFor(typeof(T), null, interceptor);
	}

	public Interception SetDefaultInterceptorFor(Type typeToIntercept, IInstanceInterceptor interceptor)
	{
		Guard.ArgumentNotNull(typeToIntercept, "typeToIntercept");
		Guard.ArgumentNotNull(interceptor, "interceptor");
		GuardTypeInterceptable(typeToIntercept, interceptor);
		Context.Policies.Set(typeToIntercept, "ALL", typeof(IInstanceInterceptionPolicy), new FixedInstanceInterceptionPolicy(interceptor));
		InterceptionBehaviorsPolicy interceptionBehaviorsPolicy = new InterceptionBehaviorsPolicy();
		interceptionBehaviorsPolicy.AddBehaviorKey(NamedTypeBuildKey.Make<PolicyInjectionBehavior>());
		Context.Policies.Set(typeToIntercept, "ALL", typeof(IInterceptionBehaviorsPolicy), interceptionBehaviorsPolicy);
		return this;
	}

	public Interception SetDefaultInterceptorFor<TTypeToIntercept>(IInstanceInterceptor interceptor)
	{
		return SetDefaultInterceptorFor(typeof(TTypeToIntercept), interceptor);
	}

	private static void GuardTypeInterceptable(Type typeToIntercept, IInterceptor interceptor)
	{
		if (!interceptor.CanIntercept(typeToIntercept))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.InterceptionNotSupported, new object[1] { typeToIntercept.FullName }), "typeToIntercept");
		}
	}

	public PolicyDefinition AddPolicy(string policyName)
	{
		Guard.ArgumentNotNullOrEmpty(policyName, "policyName");
		return new PolicyDefinition(policyName, this);
	}
}
