using System;
using System.Collections.Generic;

namespace SunEyeVision.Framework.Container.Interception.Interceptors;

public interface IInterceptor
{
	bool CanIntercept(Type t);

	IEnumerable<MethodImplementationInfo> GetInterceptableMethods(Type interceptedType, Type implementationType);
}
