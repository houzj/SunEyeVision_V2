using System;

namespace VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

public interface ITypeInterceptor : IInterceptor
{
	Type CreateProxyType(Type t, params Type[] additionalInterfaces);
}
