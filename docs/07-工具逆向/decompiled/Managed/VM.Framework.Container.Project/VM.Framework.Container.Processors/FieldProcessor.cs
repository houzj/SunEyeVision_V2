using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using VM.Framework.Container.Builder;
using VM.Framework.Container.Policy;
using VM.Framework.Container.Resolution;

namespace VM.Framework.Container.Processors;

public class FieldProcessor : MemberProcessor<FieldInfo, object>
{
	public FieldProcessor(IPolicySet policySet)
		: base(policySet)
	{
	}

	protected override IEnumerable<FieldInfo> DeclaredMembers(Type type)
	{
		return from member in type.GetDeclaredFields()
			where !member.IsFamily && !member.IsPrivate && !member.IsInitOnly && !member.IsStatic
			select member;
	}

	protected override Type MemberType(FieldInfo info)
	{
		return info.FieldType;
	}

	protected override Expression GetResolverExpression(FieldInfo info, object resolver)
	{
		return Expression.Assign(Expression.Field(Expression.Convert(BuilderContextExpression.Existing, info.DeclaringType), info), Expression.Convert(Expression.Call(IResolveContextExpression<BuilderContext>.Context, BuilderContextExpression.ResolveFieldMethod, Expression.Constant(info, typeof(FieldInfo)), Expression.Constant(PreProcessResolver(info, resolver), typeof(object))), info.FieldType));
	}

	protected override ResolveDelegate<BuilderContext> GetResolverDelegate(FieldInfo info, object resolver)
	{
		object value = PreProcessResolver(info, resolver);
		return delegate(ref BuilderContext context)
		{
			info.SetValue(context.Existing, context.Resolve(info, value));
			return context.Existing;
		};
	}
}
