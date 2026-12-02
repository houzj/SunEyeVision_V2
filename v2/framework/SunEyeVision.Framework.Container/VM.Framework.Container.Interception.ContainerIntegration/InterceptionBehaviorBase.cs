using System;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;
using SunEyeVision.Framework.Container.Interception.Utilities;
using SunEyeVision.Framework.Container.Policy;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public abstract class InterceptionBehaviorBase : InterceptionMember
{
	private readonly NamedTypeBuildKey _behaviorKey;

	private readonly IInterceptionBehavior _explicitBehavior;

	protected InterceptionBehaviorBase(IInterceptionBehavior interceptionBehavior)
	{
		_explicitBehavior = interceptionBehavior ?? throw new ArgumentNullException("interceptionBehavior");
	}

	protected InterceptionBehaviorBase(Type behaviorType, string name)
	{
		Guard.ArgumentNotNull(behaviorType, "behaviorType");
		Guard.TypeIsAssignable(typeof(IInterceptionBehavior), behaviorType, "behaviorType");
		_behaviorKey = new NamedTypeBuildKey(behaviorType, name);
	}

	protected InterceptionBehaviorBase(Type behaviorType)
		: this(behaviorType, null)
	{
	}

	public override void AddPolicies<TContext, TPolicySet>(Type registeredType, Type mappedToType, string name, ref TPolicySet policies)
	{
		if (_explicitBehavior != null)
		{
			GetBehaviorsPolicy(ref policies).AddBehavior(_explicitBehavior);
		}
		else
		{
			GetBehaviorsPolicy(ref policies).AddBehaviorKey(_behaviorKey);
		}
	}

	protected abstract InterceptionBehaviorsPolicy GetBehaviorsPolicy<TPolicySet>(ref TPolicySet policies) where TPolicySet : IPolicySet;
}
