using System.Reflection;
using VM.Framework.Container.Interception.Utilities;

namespace VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class VirtualMethodInvocationMethods
{
	internal static ConstructorInfo VirtualMethodInvocation => StaticReflection.GetConstructorInfo(() => new VirtualMethodInvocation(null, null));
}
