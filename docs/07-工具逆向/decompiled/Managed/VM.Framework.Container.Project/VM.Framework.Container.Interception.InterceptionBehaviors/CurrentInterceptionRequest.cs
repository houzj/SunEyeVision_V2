using System;
using VM.Framework.Container.Interception.Interceptors;

namespace VM.Framework.Container.Interception.InterceptionBehaviors;

public class CurrentInterceptionRequest
{
	public IInterceptor Interceptor { get; set; }

	public Type TypeToIntercept { get; set; }

	public Type ImplementationType { get; set; }

	public CurrentInterceptionRequest(IInterceptor interceptor, Type typeToIntercept, Type implementationType)
	{
		Interceptor = interceptor;
		TypeToIntercept = typeToIntercept;
		ImplementationType = implementationType;
	}
}
