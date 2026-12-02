using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Injection;

public static class InjectionMatching
{
	public static bool MatchMemberInfo(this object[] data, MethodBase info)
	{
		ParameterInfo[] parameters = info.GetParameters();
		if ((data?.Length ?? 0) != parameters.Length)
		{
			return false;
		}
		for (int i = 0; i < (data?.Length ?? 0); i++)
		{
			if (!data[i].Matches(parameters[i].ParameterType))
			{
				return false;
			}
		}
		return true;
	}

	public static bool Matches(this object data, Type match)
	{
		if (data != null)
		{
			if (data is IEquatable<Type> equatable)
			{
				return equatable.Equals(match);
			}
			if (data is Type type)
			{
				return type.MatchesType(match);
			}
		}
		return data.MatchesObject(match);
	}

	public static bool MatchesType(this Type type, Type match)
	{
		if (null == type)
		{
			return true;
		}
		if (match.IsAssignableFrom(type))
		{
			return true;
		}
		if ((type.IsArray || typeof(Array) == type) && (match.IsArray || match == typeof(Array)))
		{
			return true;
		}
		if (type.IsGenericType && type.IsGenericTypeDefinition && match.IsGenericType && type.GetGenericTypeDefinition() == match.GetGenericTypeDefinition())
		{
			return true;
		}
		return false;
	}

	public static bool MatchesObject(this object parameter, Type match)
	{
		Type type = ((parameter is Type) ? typeof(Type) : parameter?.GetType());
		if (null == type)
		{
			return true;
		}
		if (match.IsAssignableFrom(type))
		{
			return true;
		}
		if ((type.IsArray || typeof(Array) == type) && (match.IsArray || match == typeof(Array)))
		{
			return true;
		}
		if (type.IsGenericType && type.IsGenericTypeDefinition && match.IsGenericType && type.GetGenericTypeDefinition() == match.GetGenericTypeDefinition())
		{
			return true;
		}
		return false;
	}

	public static string Signature(this object[] data)
	{
		return string.Join(", ", data?.Select((object d) => d.ToString()) ?? Enumerable.Empty<string>());
	}

	public static string Signature(this MethodBase selection)
	{
		List<string> list = new List<string>();
		ParameterInfo[] parameters = selection.GetParameters();
		foreach (ParameterInfo parameterInfo in parameters)
		{
			list.Add($"{parameterInfo.ParameterType} {parameterInfo.Name}");
		}
		return string.Join(", ", list);
	}
}
