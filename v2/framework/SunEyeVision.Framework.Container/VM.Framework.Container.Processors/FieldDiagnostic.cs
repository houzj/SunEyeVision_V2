using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Registration;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Processors;

public class FieldDiagnostic : FieldProcessor
{
	public FieldDiagnostic(IPolicySet policySet)
		: base(policySet)
	{
	}

	public override IEnumerable<object> Select(Type type, IPolicySet registration)
	{
		HashSet<object> memberSet = new HashSet<object>();
		if (((InternalRegistration)registration).InjectionMembers != null)
		{
			InjectionMember[] injectionMembers = ((InternalRegistration)registration).InjectionMembers;
			foreach (InjectionMember injectionMember in injectionMembers)
			{
				if (injectionMember is InjectionMember<FieldInfo, object> && memberSet.Add(injectionMember))
				{
					yield return injectionMember;
				}
			}
		}
		foreach (FieldInfo declaredField in type.GetDeclaredFields())
		{
			for (int j = 0; j < AttributeFactories.Length; j++)
			{
				if (declaredField.IsDefined(AttributeFactories[j].Type) && memberSet.Add(declaredField))
				{
					if (declaredField.IsStatic)
					{
						throw new InvalidOperationException($"Static field '{declaredField.Name}' on type '{type?.Name}' is marked for injection. Static fields cannot be injected");
					}
					if (declaredField.IsInitOnly)
					{
						throw new InvalidOperationException($"Readonly field '{declaredField.Name}' on type '{type?.Name}' is marked for injection. Readonly fields cannot be injected");
					}
					if (declaredField.IsPrivate)
					{
						throw new InvalidOperationException($"Private field '{declaredField.Name}' on type '{type?.Name}' is marked for injection. Private fields cannot be injected");
					}
					if (declaredField.IsFamily)
					{
						throw new InvalidOperationException($"Protected field '{declaredField.Name}' on type '{type?.Name}' is marked for injection. Protected fields cannot be injected");
					}
					yield return declaredField;
					break;
				}
			}
		}
	}

	protected override Expression GetResolverExpression(FieldInfo field, object resolver)
	{
		ParameterExpression parameterExpression = Expression.Variable(typeof(Exception));
		MemberExpression instance = Expression.MakeMemberAccess(parameterExpression, MemberProcessor.DataProperty);
		BlockExpression body = Expression.Block(field.FieldType, Expression.Call(instance, MemberProcessor.AddMethod, Expression.Convert(MemberProcessor.NewGuid, typeof(object)), Expression.Constant(field, typeof(object))), Expression.Rethrow(field.FieldType));
		return Expression.TryCatch(base.GetResolverExpression(field, resolver), Expression.Catch(parameterExpression, body));
	}

	protected override ResolveDelegate<BuilderContext> GetResolverDelegate(FieldInfo info, object resolver)
	{
		object value = PreProcessResolver(info, resolver);
		return delegate(ref BuilderContext context)
		{
			try
			{
				info.SetValue(context.Existing, context.Resolve(info, value));
				return context.Existing;
			}
			catch (Exception ex)
			{
				ex.Data.Add(Guid.NewGuid(), info);
				throw;
			}
		};
	}
}
