using System.Reflection;
using VM.Framework.Container.Interception.PolicyInjection.Pipeline;
using VM.Framework.Container.Interception.Utilities;

namespace VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class IMethodInvocationMethods
{
	internal static MethodInfo CreateExceptionMethodReturn => StaticReflection.GetMethodInfo((IMethodInvocation mi) => mi.CreateExceptionMethodReturn(null));

	internal static MethodInfo CreateReturn => typeof(IMethodInvocation).GetMethod("CreateMethodReturn");

	internal static MethodInfo GetArguments => StaticReflection.GetPropertyGetMethodInfo((IMethodInvocation mi) => mi.Arguments);
}
