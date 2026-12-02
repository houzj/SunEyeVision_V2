using System;
using System.Collections.Generic;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;
using SunEyeVision.Framework.Container.Interception.Interceptors;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public static class InterceptionBehaviorsPolicyExtension
{
	public static IEnumerable<IInterceptionBehavior> GetEffectiveBehaviors(this IInterceptionBehaviorsPolicy policy, ref BuilderContext context, IInterceptor interceptor, Type typeToIntercept, Type implementationType)
	{
		return policy.GetEffectiveBehaviors(context.Container, interceptor, typeToIntercept, implementationType);
	}
}
