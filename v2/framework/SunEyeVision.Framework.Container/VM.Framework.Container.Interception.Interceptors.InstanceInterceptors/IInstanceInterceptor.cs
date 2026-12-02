using System;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

public interface IInstanceInterceptor : IInterceptor
{
	IInterceptingProxy CreateProxy(Type t, object target, params Type[] additionalInterfaces);
}
