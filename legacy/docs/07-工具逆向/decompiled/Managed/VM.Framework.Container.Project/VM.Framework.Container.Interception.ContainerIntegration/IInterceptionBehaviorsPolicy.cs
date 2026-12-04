using System;
using System.Collections.Generic;
using VM.Framework.Container.Builder;
using VM.Framework.Container.Interception.InterceptionBehaviors;
using VM.Framework.Container.Interception.Interceptors;

namespace VM.Framework.Container.Interception.ContainerIntegration;

public interface IInterceptionBehaviorsPolicy
{
	IEnumerable<NamedTypeBuildKey> BehaviorKeys { get; }

	IEnumerable<IInterceptionBehavior> GetEffectiveBehaviors(IUnityContainer container, IInterceptor interceptor, Type typeToIntercept, Type implementationType);
}
