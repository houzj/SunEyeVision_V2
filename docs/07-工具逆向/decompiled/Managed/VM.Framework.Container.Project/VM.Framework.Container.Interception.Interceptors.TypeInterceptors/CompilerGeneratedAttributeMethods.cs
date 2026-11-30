using System.Reflection;
using System.Runtime.CompilerServices;
using VM.Framework.Container.Interception.Utilities;

namespace VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class CompilerGeneratedAttributeMethods
{
	public static ConstructorInfo CompilerGeneratedAttribute => StaticReflection.GetConstructorInfo(() => new CompilerGeneratedAttribute());
}
