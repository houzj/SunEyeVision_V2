using System.Collections;
using System.Reflection;

namespace VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class IListMethods
{
	internal static MethodInfo GetItem => typeof(IList).GetProperty("Item")?.GetGetMethod();
}
