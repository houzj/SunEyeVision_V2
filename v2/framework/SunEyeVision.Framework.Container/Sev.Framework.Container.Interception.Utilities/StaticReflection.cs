using System;
using System.Linq.Expressions;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Interception.Utilities;

public static class StaticReflection
{
	public static MethodInfo GetMethodInfo(Expression<Action> expression)
	{
		return GetMethodInfo((LambdaExpression)expression);
	}

	public static MethodInfo GetMethodInfo<T>(Expression<Action<T>> expression)
	{
		return GetMethodInfo((LambdaExpression)expression);
	}

	private static MethodInfo GetMethodInfo(LambdaExpression lambda)
	{
		GuardProperExpressionForm(lambda.Body);
		return ((MethodCallExpression)lambda.Body).Method;
	}

	public static MethodInfo GetPropertyGetMethodInfo<T, TProperty>(Expression<Func<T, TProperty>> expression)
	{
		MethodInfo getMethod = GetPropertyInfo<T, TProperty>(expression).GetGetMethod(nonPublic: true);
		if (getMethod == null)
		{
			throw new InvalidOperationException("Invalid expression form passed");
		}
		return getMethod;
	}

	public static MethodInfo GetPropertySetMethodInfo<T, TProperty>(Expression<Func<T, TProperty>> expression)
	{
		MethodInfo setMethod = GetPropertyInfo<T, TProperty>(expression).GetSetMethod(nonPublic: true);
		if (setMethod == null)
		{
			throw new InvalidOperationException("Invalid expression form passed");
		}
		return setMethod;
	}

	private static PropertyInfo GetPropertyInfo<T, TProperty>(LambdaExpression lambda)
	{
		PropertyInfo obj = ((lambda.Body as MemberExpression) ?? throw new InvalidOperationException("Invalid expression form passed")).Member as PropertyInfo;
		if (obj == null)
		{
			throw new InvalidOperationException("Invalid expression form passed");
		}
		return obj;
	}

	public static MemberInfo GetMemberInfo<T, TProperty>(Expression<Func<T, TProperty>> expression)
	{
		Guard.ArgumentNotNull(expression, "expression");
		MemberInfo member = ((expression.Body as MemberExpression) ?? throw new InvalidOperationException("invalid expression form passed")).Member;
		if (member == null)
		{
			throw new InvalidOperationException("Invalid expression form passed");
		}
		return member;
	}

	public static ConstructorInfo GetConstructorInfo<T>(Expression<Func<T>> expression)
	{
		Guard.ArgumentNotNull(expression, "expression");
		return ((expression.Body as NewExpression) ?? throw new InvalidOperationException("Invalid expression form passed")).Constructor;
	}

	private static void GuardProperExpressionForm(Expression expression)
	{
		if (expression.NodeType != ExpressionType.Call)
		{
			throw new InvalidOperationException("Invalid expression form passed");
		}
	}
}
