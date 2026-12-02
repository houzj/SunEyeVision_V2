using System.Reflection;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class IMethodInvocationMethods
{
	internal static MethodInfo CreateExceptionMethodReturn => StaticReflection.GetMethodInfo((IMethodInvocation mi) => mi.CreateExceptionMethodReturn(null));

	internal static MethodInfo CreateReturn => typeof(IMethodInvocation).GetMethod("CreateMethodReturn");

	internal static MethodInfo GetArguments => StaticReflection.GetPropertyGetMethodInfo((IMethodInvocation mi) => mi.Arguments);
}
