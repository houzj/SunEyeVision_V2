using System.Reflection;
using VM.Framework.Container.Interception.Utilities;

namespace VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class ObjectMethods
{
	internal static ConstructorInfo Constructor => StaticReflection.GetConstructorInfo(() => new object());
}
