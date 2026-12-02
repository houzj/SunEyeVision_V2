using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Registration;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Processors;

public class MethodDiagnostic : MethodProcessor
{
	public MethodDiagnostic(IPolicySet policySet, UnityContainer container)
		: base(policySet, container)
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
				if (injectionMember is InjectionMember<MethodInfo, object[]> && memberSet.Add(injectionMember))
				{
					yield return injectionMember;
				}
			}
		}
		foreach (MethodInfo declaredMethod in type.GetDeclaredMethods())
		{
			for (int j = 0; j < AttributeFactories.Length; j++)
			{
				if (declaredMethod.IsDefined(AttributeFactories[j].Type) && memberSet.Add(declaredMethod))
				{
					if (declaredMethod.IsStatic)
					{
						throw new ArgumentException($"Static method {declaredMethod.Name} on type '{declaredMethod.DeclaringType.Name}' is marked for injection. Static methods cannot be injected");
					}
					if (declaredMethod.IsPrivate)
					{
						throw new InvalidOperationException($"Private method '{declaredMethod.Name}' on type '{declaredMethod.DeclaringType.Name}' is marked for injection. Private methods cannot be injected");
					}
					if (declaredMethod.IsFamily)
					{
						throw new InvalidOperationException($"Protected method '{declaredMethod.Name}' on type '{declaredMethod.DeclaringType.Name}' is marked for injection. Protected methods cannot be injected");
					}
					if (declaredMethod.IsGenericMethodDefinition)
					{
						throw new ArgumentException($"Open generic method {declaredMethod.Name} on type '{declaredMethod.DeclaringType.Name}' is marked for injection. Open generic methods cannot be injected.");
					}
					ParameterInfo[] parameters = declaredMethod.GetParameters();
					if (parameters.Any((ParameterInfo param) => param.IsOut))
					{
						throw new ArgumentException($"Method {declaredMethod.Name} on type '{declaredMethod.DeclaringType.Name}' is marked for injection. Methods with 'out' parameters cannot be injected.");
					}
					if (parameters.Any((ParameterInfo param) => param.ParameterType.IsByRef))
					{
						throw new ArgumentException($"Method {declaredMethod.Name} on type '{declaredMethod.DeclaringType.Name}' is marked for injection. Methods with 'ref' parameters cannot be injected.");
					}
					yield return declaredMethod;
					break;
				}
			}
		}
	}

	protected override Expression GetResolverExpression(MethodInfo info, object resolvers)
	{
		ParameterExpression parameterExpression = Expression.Variable(typeof(Exception));
		MemberExpression instance = Expression.MakeMemberAccess(parameterExpression, MemberProcessor.DataProperty);
		BlockExpression body = Expression.Block(typeof(void), Expression.Call(instance, MemberProcessor.AddMethod, Expression.Convert(MemberProcessor.NewGuid, typeof(object)), Expression.Constant(info, typeof(object))), Expression.Rethrow(typeof(void)));
		return Expression.TryCatch(Expression.Call(Expression.Convert(BuilderContextExpression.Existing, info.DeclaringType), info, CreateDiagnosticParameterExpressions(info.GetParameters(), resolvers)), Expression.Catch(parameterExpression, body));
	}

	protected override ResolveDelegate<BuilderContext> GetResolverDelegate(MethodInfo info, object resolvers)
	{
		ResolveDelegate<BuilderContext>[] parameterResolvers = CreateDiagnosticParameterResolvers(info.GetParameters(), resolvers).ToArray();
		return delegate(ref BuilderContext c)
		{
			try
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
			}
			catch (Exception ex)
			{
				ex.Data.Add(Guid.NewGuid(), info);
				throw;
			}
			return c.Existing;
		};
	}
}
