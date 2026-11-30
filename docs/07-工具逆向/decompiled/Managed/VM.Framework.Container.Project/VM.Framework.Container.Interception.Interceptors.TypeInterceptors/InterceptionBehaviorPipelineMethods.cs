using System.Reflection;
using VM.Framework.Container.Interception.InterceptionBehaviors;
using VM.Framework.Container.Interception.Utilities;

namespace VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class InterceptionBehaviorPipelineMethods
{
	internal static ConstructorInfo Constructor => StaticReflection.GetConstructorInfo(() => new InterceptionBehaviorPipeline());

	internal static MethodInfo Add => StaticReflection.GetMethodInfo((InterceptionBehaviorPipeline pip) => pip.Add(null));

	internal static MethodInfo Invoke => StaticReflection.GetMethodInfo((InterceptionBehaviorPipeline pip) => pip.Invoke(null, null));
}
