using System;
using VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

namespace VM.Framework.Container.Interception.ContainerIntegration;

public interface ITypeInterceptionPolicy
{
	Type ProxyType { get; set; }

	ITypeInterceptor GetInterceptor(IUnityContainer container);
}
