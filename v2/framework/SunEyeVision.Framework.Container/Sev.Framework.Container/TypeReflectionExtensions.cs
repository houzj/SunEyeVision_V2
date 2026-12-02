using System;
using System.Collections.Generic;
using System.Reflection;

namespace SunEyeVision.Framework.Container;

internal static class TypeReflectionExtensions
{
	public static Type GetArrayParameterType(this Type typeToReflect, Type[] genericArguments)
	{
		int arrayRank = typeToReflect.GetArrayRank();
		Type elementType = typeToReflect.GetElementType();
		Type type = (elementType.IsArray ? elementType.GetArrayParameterType(genericArguments) : genericArguments[elementType.GenericParameterPosition]);
		if (1 != arrayRank)
		{
			return type.MakeArrayType(arrayRank);
		}
		return type.MakeArrayType();
	}

	public static IEnumerable<FieldInfo> GetDeclaredFields(this Type type)
	{
		TypeInfo info = type.GetTypeInfo();
		while (null != info)
		{
			foreach (FieldInfo declaredField in info.DeclaredFields)
			{
				yield return declaredField;
			}
			info = info.BaseType?.GetTypeInfo();
		}
	}

	public static IEnumerable<PropertyInfo> GetDeclaredProperties(this Type type)
	{
		TypeInfo info = type.GetTypeInfo();
		while (null != info)
		{
			foreach (PropertyInfo declaredProperty in info.DeclaredProperties)
			{
				yield return declaredProperty;
			}
			info = info.BaseType?.GetTypeInfo();
		}
	}

	public static IEnumerable<MethodInfo> GetDeclaredMethods(this Type type)
	{
		TypeInfo info = type.GetTypeInfo();
		while (null != info)
		{
			foreach (MethodInfo declaredMethod in info.DeclaredMethods)
			{
				yield return declaredMethod;
			}
			info = info.BaseType?.GetTypeInfo();
		}
	}
}
