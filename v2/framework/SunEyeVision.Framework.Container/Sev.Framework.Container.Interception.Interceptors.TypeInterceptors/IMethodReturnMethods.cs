using System.Reflection;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class IMethodReturnMethods
{
	internal static MethodInfo GetException => StaticReflection.GetPropertyGetMethodInfo((IMethodReturn imr) => imr.Exception);

	internal static MethodInfo GetReturnValue => StaticReflection.GetPropertyGetMethodInfo((IMethodReturn imr) => imr.ReturnValue);

	internal static MethodInfo GetOutputs => StaticReflection.GetPropertyGetMethodInfo((IMethodReturn imr) => imr.Outputs);
}
