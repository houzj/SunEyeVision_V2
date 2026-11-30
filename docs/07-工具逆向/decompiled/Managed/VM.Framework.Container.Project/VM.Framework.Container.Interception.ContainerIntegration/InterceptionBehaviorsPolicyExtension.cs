using System;
using System.Collections.Generic;
using VM.Framework.Container.Builder;
using VM.Framework.Container.Interception.InterceptionBehaviors;
using VM.Framework.Container.Interception.Interceptors;

namespace VM.Framework.Container.Interception.ContainerIntegration;

public static class InterceptionBehaviorsPolicyExtension
{
	public static IEnumerable<IInterceptionBehavior> GetEffectiveBehaviors(this IInterceptionBehaviorsPolicy policy, ref BuilderContext context, IInterceptor interceptor, Type typeToIntercept, Type implementationType)
	{
		return policy.GetEffectiveBehaviors(context.Container, interceptor, typeToIntercept, implementationType);
	}
}
