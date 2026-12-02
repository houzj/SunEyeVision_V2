using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class IInterceptingProxyMethods
{
	internal static MethodInfo AddInterceptionBehavior => StaticReflection.GetMethodInfo((IInterceptingProxy ip) => ip.AddInterceptionBehavior(null));
}
