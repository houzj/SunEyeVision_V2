using System;
using System.Collections.Generic;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;
using SunEyeVision.Framework.Container.Interception.Interceptors;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public interface IInterceptionBehaviorsPolicy
{
	IEnumerable<NamedTypeBuildKey> BehaviorKeys { get; }

	IEnumerable<IInterceptionBehavior> GetEffectiveBehaviors(IUnityContainer container, IInterceptor interceptor, Type typeToIntercept, Type implementationType);
}
