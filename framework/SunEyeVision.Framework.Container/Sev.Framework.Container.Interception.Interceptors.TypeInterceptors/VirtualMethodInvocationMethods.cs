using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class VirtualMethodInvocationMethods
{
	internal static ConstructorInfo VirtualMethodInvocation => StaticReflection.GetConstructorInfo(() => new VirtualMethodInvocation(null, null));
}
