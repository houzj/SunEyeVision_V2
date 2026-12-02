using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class ObjectMethods
{
	internal static ConstructorInfo Constructor => StaticReflection.GetConstructorInfo(() => new object());
}
