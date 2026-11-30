using System.Reflection;
using VM.Framework.Container.Interception.Utilities;

namespace VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class IInterceptingProxyMethods
{
	internal static MethodInfo AddInterceptionBehavior => StaticReflection.GetMethodInfo((IInterceptingProxy ip) => ip.AddInterceptionBehavior(null));
}
