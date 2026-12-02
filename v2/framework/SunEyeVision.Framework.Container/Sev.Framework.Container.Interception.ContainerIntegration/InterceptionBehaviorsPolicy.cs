using System;
using System.Collections.Generic;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;
using SunEyeVision.Framework.Container.Interception.Interceptors;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public class InterceptionBehaviorsPolicy : IInterceptionBehaviorsPolicy
{
	private readonly List<NamedTypeBuildKey> _behaviorKeys = new List<NamedTypeBuildKey>();

	private readonly List<IInterceptionBehavior> _explicitBehaviors = new List<IInterceptionBehavior>();

	public IEnumerable<NamedTypeBuildKey> BehaviorKeys => _behaviorKeys;

	public IEnumerable<IInterceptionBehavior> GetEffectiveBehaviors(IUnityContainer container, IInterceptor interceptor, Type typeToIntercept, Type implementationType)
	{
		CurrentInterceptionRequest interceptionRequest = new CurrentInterceptionRequest(interceptor, typeToIntercept, implementationType);
		foreach (IInterceptionBehavior explicitBehavior in _explicitBehaviors)
		{
			yield return explicitBehavior;
		}
		foreach (NamedTypeBuildKey behaviorKey in BehaviorKeys)
		{
			yield return (IInterceptionBehavior)container.Resolve(behaviorKey.Type, behaviorKey.Name, new DependencyOverride<CurrentInterceptionRequest>(interceptionRequest));
		}
	}

	internal void AddBehaviorKey(NamedTypeBuildKey key)
	{
		_behaviorKeys.Add(key);
	}

	public void AddBehavior(IInterceptionBehavior behavior)
	{
		_explicitBehaviors.Add(behavior);
	}

	internal static InterceptionBehaviorsPolicy GetOrCreate<TPolicySet>(ref TPolicySet policies) where TPolicySet : IPolicySet
	{
		Type typeFromHandle = typeof(IInterceptionBehaviorsPolicy);
		IInterceptionBehaviorsPolicy interceptionBehaviorsPolicy = (IInterceptionBehaviorsPolicy)policies.Get(typeFromHandle);
		if (!(interceptionBehaviorsPolicy is InterceptionBehaviorsPolicy))
		{
			interceptionBehaviorsPolicy = new InterceptionBehaviorsPolicy();
			Type typeFromHandle2 = typeof(IInterceptionBehaviorsPolicy);
			policies.Set(typeFromHandle2, interceptionBehaviorsPolicy);
		}
		return (InterceptionBehaviorsPolicy)interceptionBehaviorsPolicy;
	}
}
