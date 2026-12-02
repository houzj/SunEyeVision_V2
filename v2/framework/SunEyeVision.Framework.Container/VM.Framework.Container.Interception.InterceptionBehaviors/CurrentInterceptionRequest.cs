using System;
using SunEyeVision.Framework.Container.Interception.Interceptors;

namespace SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;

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
