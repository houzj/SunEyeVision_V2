using System.Collections;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class IListMethods
{
	internal static MethodInfo GetItem => typeof(IList).GetProperty("Item")?.GetGetMethod();
}
