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

public class PropertyDiagnostic : PropertyProcessor
{
	public PropertyDiagnostic(IPolicySet policySet)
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
				if (injectionMember is InjectionMember<PropertyInfo, object> && memberSet.Add(injectionMember))
				{
					yield return injectionMember;
				}
			}
		}
		foreach (PropertyInfo declaredProperty in type.GetDeclaredProperties())
		{
			for (int j = 0; j < AttributeFactories.Length; j++)
			{
				if (declaredProperty.IsDefined(AttributeFactories[j].Type) && memberSet.Add(declaredProperty))
				{
					if (!declaredProperty.CanWrite)
					{
						throw new InvalidOperationException($"Readonly property '{declaredProperty.Name}' on type '{type?.Name}' is marked for injection. Readonly properties cannot be injected");
					}
					if (declaredProperty.GetIndexParameters().Length != 0)
					{
						throw new InvalidOperationException($"Indexer '{declaredProperty.Name}' on type '{type?.Name}' is marked for injection. Indexers cannot be injected");
					}
					MethodInfo setMethod = declaredProperty.GetSetMethod(nonPublic: true);
					if (setMethod.IsStatic)
					{
						throw new InvalidOperationException($"Static property '{declaredProperty.Name}' on type '{type?.Name}' is marked for injection. Static properties cannot be injected");
					}
					if (setMethod.IsPrivate)
					{
						throw new InvalidOperationException($"Private property '{declaredProperty.Name}' on type '{type?.Name}' is marked for injection. Private properties cannot be injected");
					}
					if (setMethod.IsFamily)
					{
						throw new InvalidOperationException($"Protected property '{declaredProperty.Name}' on type '{type?.Name}' is marked for injection. Protected properties cannot be injected");
					}
					yield return declaredProperty;
					break;
				}
			}
		}
	}

	protected override Expression GetResolverExpression(PropertyInfo property, object resolver)
	{
		ParameterExpression parameterExpression = Expression.Variable(typeof(Exception));
		MemberExpression instance = Expression.MakeMemberAccess(parameterExpression, MemberProcessor.DataProperty);
		BlockExpression body = Expression.Block(property.PropertyType, Expression.Call(instance, MemberProcessor.AddMethod, Expression.Convert(MemberProcessor.NewGuid, typeof(object)), Expression.Constant(property, typeof(object))), Expression.Rethrow(property.PropertyType));
		return Expression.TryCatch(base.GetResolverExpression(property, resolver), Expression.Catch(parameterExpression, body));
	}

	protected override ResolveDelegate<BuilderContext> GetResolverDelegate(PropertyInfo info, object resolver)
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
