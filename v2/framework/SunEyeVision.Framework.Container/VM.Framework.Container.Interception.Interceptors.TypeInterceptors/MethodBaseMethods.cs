using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class MethodBaseMethods
{
	internal static MethodInfo GetMethodFromHandle => StaticReflection.GetMethodInfo(() => MethodBase.GetMethodFromHandle(default));

	internal static MethodInfo GetMethodForGenericFromHandle => StaticReflection.GetMethodInfo(() => MethodBase.GetMethodFromHandle(default, default));
}
