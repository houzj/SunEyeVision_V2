using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Exceptions;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Processors;

public class MethodProcessor : ParametersProcessor<MethodInfo>
{
	public MethodProcessor(IPolicySet policySet, UnityContainer container)
		: base(policySet, typeof(InjectionMethodAttribute), container)
	{
	}

	protected override IEnumerable<MethodInfo> DeclaredMembers(Type type)
	{
		return from member in type.GetDeclaredMethods()
			where !member.IsFamily && !member.IsPrivate && !member.IsStatic
			select member;
	}

	protected override Expression GetResolverExpression(MethodInfo info, object resolvers)
	{
		try
		{
			return Expression.Call(Expression.Convert(BuilderContextExpression.Existing, info.DeclaringType), info, CreateParameterExpressions(info.GetParameters(), resolvers));
		}
		catch (ArgumentException exception)
		{
			throw new InvalidRegistrationException("Invalid Argument", exception);
		}
	}

	protected override ResolveDelegate<BuilderContext> GetResolverDelegate(MethodInfo info, object resolvers)
	{
		ResolveDelegate<BuilderContext>[] parameterResolvers = CreateParameterResolvers(info.GetParameters(), resolvers).ToArray();
		return delegate(ref BuilderContext c)
		{
			if (c.Existing == null)
			{
				return c.Existing;
			}
			object[] array = new object[parameterResolvers.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = parameterResolvers[i](ref c);
			}
			info.Invoke(c.Existing, array);
			return c.Existing;
		};
	}
}
