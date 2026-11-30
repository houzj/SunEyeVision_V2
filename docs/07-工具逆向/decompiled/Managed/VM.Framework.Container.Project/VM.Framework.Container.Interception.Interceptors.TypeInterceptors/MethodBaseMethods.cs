using System.Reflection;
using VM.Framework.Container.Interception.Utilities;

namespace VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class MethodBaseMethods
{
	internal static MethodInfo GetMethodFromHandle => StaticReflection.GetMethodInfo(() => MethodBase.GetMethodFromHandle(default));

	internal static MethodInfo GetMethodForGenericFromHandle => StaticReflection.GetMethodInfo(() => MethodBase.GetMethodFromHandle(default, default));
}
