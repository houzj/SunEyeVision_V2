using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Interception.Utilities;

public static class ReflectionHelper
{
	public static readonly MethodInfo ExceptionDispatchInfoCaptureMethod;

	public static readonly MethodInfo ExceptionDispatchInfoThrowMethod;

	public static PropertyInfo GetPropertyFromMethod(MethodBase method)
	{
		Guard.ArgumentNotNull(method, "method");
		MethodInfo methodInfo = method as MethodInfo;
		if (methodInfo != null)
		{
			return GetPropertyFromMethod(methodInfo);
		}
		return null;
	}

	public static PropertyInfo GetPropertyFromMethod(MethodInfo method)
	{
		Guard.ArgumentNotNull(method, "method");
		PropertyInfo result = null;
		if (method.IsSpecialName)
		{
			Type declaringType = method.DeclaringType;
			if (declaringType != null)
			{
				bool flag = method.Name.StartsWith("get_", StringComparison.Ordinal);
				if (method.Name.StartsWith("set_", StringComparison.Ordinal) | flag)
				{
					string name = method.Name.Substring(4);
					GetPropertyTypes(method, flag, out var propertyType, out var indexerTypes);
					result = declaringType.GetProperty(name, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public, null, propertyType, indexerTypes, null);
				}
			}
		}
		return result;
	}

	private static void GetPropertyTypes(MethodInfo method, bool isGetter, out Type propertyType, out Type[] indexerTypes)
	{
		ParameterInfo[] parameters = method.GetParameters();
		if (isGetter)
		{
			propertyType = method.ReturnType;
			indexerTypes = ((parameters.Length == 0) ? Type.EmptyTypes : parameters.Select((ParameterInfo pi) => pi.ParameterType).ToArray());
		}
		else
		{
			propertyType = parameters[^1].ParameterType;
			indexerTypes = ((parameters.Length == 1) ? Type.EmptyTypes : (from pi in parameters.Take(parameters.Length - 1)
				select pi.ParameterType).ToArray());
		}
	}

	public static TAttribute[] GetAttributes<TAttribute>(MemberInfo member, bool inherits) where TAttribute : Attribute
	{
		Guard.ArgumentNotNull(member, "member");
		object[] customAttributes = member.GetCustomAttributes(typeof(TAttribute), inherits);
		TAttribute[] attributes = new TAttribute[customAttributes.Length];
		int index = 0;
		Array.ForEach(customAttributes, (object o) =>
		{
			attributes[index++] = (TAttribute)o;
		});
		return attributes;
	}

	public static TAttribute[] GetAllAttributes<TAttribute>(MemberInfo member, bool inherits) where TAttribute : Attribute
	{
		Guard.ArgumentNotNull(member, "member");
		List<TAttribute> list = new List<TAttribute>();
		if (member.DeclaringType != null)
		{
			list.AddRange(GetAttributes<TAttribute>(member.DeclaringType, inherits));
			MethodInfo methodInfo = member as MethodInfo;
			if (methodInfo != null)
			{
				PropertyInfo propertyFromMethod = GetPropertyFromMethod(methodInfo);
				if (propertyFromMethod != null)
				{
					list.AddRange(GetAttributes<TAttribute>(propertyFromMethod, inherits));
				}
			}
		}
		list.AddRange(GetAttributes<TAttribute>(member, inherits));
		return list.ToArray();
	}

	static ReflectionHelper()
	{
		Assembly assembly = typeof(int).Assembly;
		ExceptionDispatchInfoCaptureMethod = assembly?.GetType("System.Runtime.ExceptionServices.ExceptionDispatchInfo")?.GetMethod("Capture", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(Exception) }, null);
		ExceptionDispatchInfoThrowMethod = assembly?.GetType("System.Runtime.ExceptionServices.ExceptionDispatchInfo")?.GetMethod("Throw", BindingFlags.Instance | BindingFlags.Public, null, new Type[0], null);
	}
}
