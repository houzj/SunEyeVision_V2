using System;
using SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public interface ITypeInterceptionPolicy
{
	Type ProxyType { get; set; }

	ITypeInterceptor GetInterceptor(IUnityContainer container);
}
