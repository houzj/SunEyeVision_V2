using System;

namespace VM.Framework.Container.Interception.Interceptors.InstanceInterceptors;

public interface IInstanceInterceptor : IInterceptor
{
	IInterceptingProxy CreateProxy(Type t, object target, params Type[] additionalInterfaces);
}
