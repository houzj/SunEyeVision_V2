using System;
using SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public class FixedTypeInterceptionPolicy : ITypeInterceptionPolicy
{
	private readonly ITypeInterceptor _interceptor;

	public Type ProxyType { get; set; }

	public FixedTypeInterceptionPolicy(ITypeInterceptor interceptor)
	{
		_interceptor = interceptor;
	}

	public ITypeInterceptor GetInterceptor(IUnityContainer container)
	{
		return _interceptor;
	}
}
