namespace System.Reflection;

internal static class UnityIntrospectionExtensions
{
	public static MethodInfo GetGetMethod(this PropertyInfo info, bool _)
	{
		return info.GetMethod;
	}

	public static MethodInfo GetSetMethod(this PropertyInfo info, bool _)
	{
		return info.SetMethod;
	}
}
