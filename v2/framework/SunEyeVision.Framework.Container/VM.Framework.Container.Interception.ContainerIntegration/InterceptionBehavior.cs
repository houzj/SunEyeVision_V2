using System;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public class InterceptionBehavior : InterceptionBehaviorBase
{
	public InterceptionBehavior(IInterceptionBehavior interceptionBehavior)
		: base(interceptionBehavior)
	{
	}

	public InterceptionBehavior(Type behaviorType, string name)
		: base(behaviorType, name)
	{
	}

	public InterceptionBehavior(Type behaviorType)
		: base(behaviorType)
	{
	}

	protected override InterceptionBehaviorsPolicy GetBehaviorsPolicy<TPolicySet>(ref TPolicySet policies)
	{
		return InterceptionBehaviorsPolicy.GetOrCreate(ref policies);
	}
}
public class InterceptionBehavior<TBehavior> : InterceptionBehavior where TBehavior : IInterceptionBehavior
{
	public InterceptionBehavior()
		: base(typeof(TBehavior))
	{
	}

	public InterceptionBehavior(string name)
		: base(typeof(TBehavior), name)
	{
	}
}
