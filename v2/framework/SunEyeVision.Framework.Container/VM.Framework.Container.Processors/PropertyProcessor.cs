using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Processors;

public class PropertyProcessor : MemberProcessor<PropertyInfo, object>
{
	public PropertyProcessor(IPolicySet policySet)
		: base(policySet)
	{
	}

	protected override Type MemberType(PropertyInfo info)
	{
		return info.PropertyType;
	}

	protected override IEnumerable<PropertyInfo> DeclaredMembers(Type type)
	{
		foreach (PropertyInfo declaredProperty in type.GetDeclaredProperties())
		{
			if (declaredProperty.CanWrite && declaredProperty.GetIndexParameters().Length == 0)
			{
				MethodInfo setMethod = declaredProperty.GetSetMethod(nonPublic: true);
				if (!setMethod.IsPrivate && !setMethod.IsFamily)
				{
					yield return declaredProperty;
				}
			}
		}
	}

	protected override Expression GetResolverExpression(PropertyInfo info, object resolver)
	{
		return Expression.Assign(Expression.Property(Expression.Convert(BuilderContextExpression.Existing, info.DeclaringType), info), Expression.Convert(Expression.Call(IResolveContextExpression<BuilderContext>.Context, BuilderContextExpression.ResolvePropertyMethod, Expression.Constant(info, typeof(PropertyInfo)), Expression.Constant(PreProcessResolver(info, resolver), typeof(object))), info.PropertyType));
	}

	protected override ResolveDelegate<BuilderContext> GetResolverDelegate(PropertyInfo info, object resolver)
	{
		object value = PreProcessResolver(info, resolver);
		return delegate(ref BuilderContext context)
		{
			info.SetValue(context.Existing, context.Resolve(info, value));
			return context.Existing;
		};
	}
}
