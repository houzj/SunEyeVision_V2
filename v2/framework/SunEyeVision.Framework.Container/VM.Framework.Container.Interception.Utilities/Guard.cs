using System;
using System.Globalization;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Interception.Utilities;

internal static class Guard
{
	public static void ArgumentNotNull(object argumentValue, string argumentName)
	{
		if (argumentValue == null)
		{
			throw new ArgumentNullException(argumentName);
		}
	}

	public static void ArgumentNotNullOrEmpty(string argumentValue, string argumentName)
	{
		if (argumentValue == null)
		{
			throw new ArgumentNullException(argumentName);
		}
		if (argumentValue.Length == 0)
		{
			throw new ArgumentException("The provided string argument must not be empty.", argumentName);
		}
	}

	public static void TypeIsAssignable(Type assignmentTargetType, Type assignmentValueType, string argumentName)
	{
		if (assignmentTargetType == null)
		{
			throw new ArgumentNullException("assignmentTargetType");
		}
		if (assignmentValueType == null)
		{
			throw new ArgumentNullException("assignmentValueType");
		}
		if (!assignmentTargetType.GetTypeInfo().IsAssignableFrom(assignmentValueType.GetTypeInfo()))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "The type {1} cannot be assigned to variables of type {0}.", new object[2] { assignmentTargetType, assignmentValueType }), argumentName);
		}
	}

	public static void InstanceIsAssignable(Type assignmentTargetType, object assignmentInstance, string argumentName)
	{
		if (assignmentTargetType == null)
		{
			throw new ArgumentNullException("assignmentTargetType");
		}
		if (assignmentInstance == null)
		{
			throw new ArgumentNullException("assignmentInstance");
		}
		if (!assignmentTargetType.GetTypeInfo().IsAssignableFrom(assignmentInstance.GetType().GetTypeInfo()))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "The type {1} cannot be assigned to variables of type {0}.", new object[2]
			{
				assignmentTargetType,
				GetTypeName(assignmentInstance)
			}), argumentName);
		}
	}

	private static string GetTypeName(object assignmentInstance)
	{
		try
		{
			return assignmentInstance.GetType().FullName;
		}
		catch (Exception)
		{
			return "<unknown>";
		}
	}
}
