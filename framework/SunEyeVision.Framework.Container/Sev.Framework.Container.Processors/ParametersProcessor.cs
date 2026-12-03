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

public abstract class ParametersProcessor<TMemberInfo> : MemberProcessor<TMemberInfo, object[]> where TMemberInfo : MethodBase
{
	protected readonly UnityContainer Container;

	private static readonly TypeInfo DelegateType = typeof(Delegate).GetTypeInfo();

	protected virtual IEnumerable<Expression> CreateDiagnosticParameterExpressions(ParameterInfo[] parameters, object injectors = null)
	{
		object[] resolvers = ((injectors != null && injectors is object[] array && array.Length != 0) ? array : null);
		for (int i = 0; i < parameters.Length; i++)
		{
			ParameterInfo parameterInfo = parameters[i];
			object value = ((resolvers == null) ? FromAttribute(parameterInfo) : PreProcessResolver(parameterInfo, resolvers[i]));
			ConstantExpression right = (parameterInfo.HasDefaultValue ? Expression.Constant(parameterInfo.DefaultValue, parameterInfo.ParameterType) : null);
			if (!parameterInfo.HasDefaultValue)
			{
				ParameterExpression parameterExpression = Expression.Variable(typeof(Exception));
				MemberExpression instance = Expression.MakeMemberAccess(parameterExpression, MemberProcessor.DataProperty);
				BlockExpression body = Expression.Block(parameterInfo.ParameterType, Expression.Call(instance, MemberProcessor.AddMethod, Expression.Convert(MemberProcessor.NewGuid, typeof(object)), Expression.Constant(parameterInfo, typeof(object))), Expression.Rethrow(parameterInfo.ParameterType));
				UnaryExpression body2 = Expression.Convert(Expression.Call(IResolveContextExpression<BuilderContext>.Context, BuilderContextExpression.ResolveParameterMethod, Expression.Constant(parameterInfo, typeof(ParameterInfo)), Expression.Constant(value, typeof(object))), parameterInfo.ParameterType);
				yield return Expression.TryCatch(body2, Expression.Catch(parameterExpression, body));
			}
			else
			{
				ParameterExpression parameterExpression2 = Expression.Variable(parameterInfo.ParameterType);
				UnaryExpression right2 = Expression.Convert(Expression.Call(IResolveContextExpression<BuilderContext>.Context, BuilderContextExpression.ResolveParameterMethod, Expression.Constant(parameterInfo, typeof(ParameterInfo)), Expression.Constant(value, typeof(object))), parameterInfo.ParameterType);
				yield return Expression.Block(new ParameterExpression[1] { parameterExpression2 }, Expression.TryCatch(Expression.Assign(parameterExpression2, right2), Expression.Catch(typeof(Exception), Expression.Assign(parameterExpression2, right))), parameterExpression2);
			}
		}
	}

	protected virtual IEnumerable<ResolveDelegate<BuilderContext>> CreateDiagnosticParameterResolvers(ParameterInfo[] parameters, object injectors = null)
	{
		object[] resolvers = ((injectors != null && injectors is object[] array && array.Length != 0) ? array : null);
		for (int i = 0; i < parameters.Length; i++)
		{
			ParameterInfo parameter = parameters[i];
			object resolver = ((resolvers == null) ? FromAttribute(parameter) : PreProcessResolver(parameter, resolvers[i]));
			if (!parameter.HasDefaultValue)
			{
				yield return delegate(ref BuilderContext context)
				{
					try
					{
						return context.Resolve(parameter, resolver);
					}
					catch (Exception ex)
					{
						ex.Data.Add(Guid.NewGuid(), parameter);
						throw;
					}
				};
				continue;
			}
			object defaultValue = (parameter.HasDefaultValue ? parameter.DefaultValue : null);
			yield return delegate(ref BuilderContext context)
			{
				try
				{
					return context.Resolve(parameter, resolver);
				}
				catch
				{
					return defaultValue;
				}
			};
		}
	}

	protected ParametersProcessor(IPolicySet policySet, Type attribute, UnityContainer container)
		: base(policySet, attribute)
	{
		Container = container;
	}

	protected override Type MemberType(TMemberInfo info)
	{
		return info.DeclaringType;
	}

	protected virtual IEnumerable<Expression> CreateParameterExpressions(ParameterInfo[] parameters, object injectors = null)
	{
		object[] resolvers = ((injectors != null && injectors is object[] array && array.Length != 0) ? array : null);
		for (int i = 0; i < parameters.Length; i++)
		{
			ParameterInfo parameterInfo = parameters[i];
			object value = ((resolvers == null) ? FromAttribute(parameterInfo) : PreProcessResolver(parameterInfo, resolvers[i]));
			ConstantExpression right = (parameterInfo.HasDefaultValue ? Expression.Constant(parameterInfo.DefaultValue, parameterInfo.ParameterType) : null);
			if (!parameterInfo.HasDefaultValue)
			{
				yield return Expression.Convert(Expression.Call(IResolveContextExpression<BuilderContext>.Context, BuilderContextExpression.ResolveParameterMethod, Expression.Constant(parameterInfo, typeof(ParameterInfo)), Expression.Constant(value, typeof(object))), parameterInfo.ParameterType);
				continue;
			}
			ParameterExpression parameterExpression = Expression.Variable(parameterInfo.ParameterType);
			UnaryExpression right2 = Expression.Convert(Expression.Call(IResolveContextExpression<BuilderContext>.Context, BuilderContextExpression.ResolveParameterMethod, Expression.Constant(parameterInfo, typeof(ParameterInfo)), Expression.Constant(value, typeof(object))), parameterInfo.ParameterType);
			yield return Expression.Block(new ParameterExpression[1] { parameterExpression }, Expression.TryCatch(Expression.Assign(parameterExpression, right2), Expression.Catch(typeof(Exception), Expression.Assign(parameterExpression, right))), parameterExpression);
		}
	}

	protected virtual IEnumerable<ResolveDelegate<BuilderContext>> CreateParameterResolvers(ParameterInfo[] parameters, object injectors = null)
	{
		object[] resolvers = ((injectors != null && injectors is object[] array && array.Length != 0) ? array : null);
		for (int i = 0; i < parameters.Length; i++)
		{
			ParameterInfo parameter = parameters[i];
			object resolver = ((resolvers == null) ? FromAttribute(parameter) : PreProcessResolver(parameter, resolvers[i]));
			if (!parameter.HasDefaultValue)
			{
				yield return delegate(ref BuilderContext context)
				{
					return context.Resolve(parameter, resolver);
				};
				continue;
			}
			object defaultValue = (parameter.HasDefaultValue ? parameter.DefaultValue : null);
			yield return delegate(ref BuilderContext context)
			{
				try
				{
					return context.Resolve(parameter, resolver);
				}
				catch
				{
					return defaultValue;
				}
			};
		}
	}

	private object PreProcessResolver(ParameterInfo parameter, object resolver)
	{
		if (resolver != null)
		{
			if (resolver is IResolve resolve)
			{
				return new ResolveDelegate<BuilderContext>(resolve.Resolve);
			}
			if (resolver is IResolverFactory<ParameterInfo> resolverFactory)
			{
				return resolverFactory.GetResolver<BuilderContext>(parameter);
			}
			if (resolver is Type type)
			{
				Type type2 = type;
				if (!(typeof(Type) == parameter.ParameterType))
				{
					if (!(type2 == parameter.ParameterType))
					{
						return FromType(type2);
					}
					return FromAttribute(parameter);
				}
				return type2;
			}
		}
		return resolver;
	}

	private object FromType(Type type)
	{
		return (ResolveDelegate<BuilderContext>)delegate(ref BuilderContext context)
		{
			return context.Resolve(type, null);
		};
	}

	private object FromAttribute(ParameterInfo info)
	{
		object arg = (info.HasDefaultValue ? info.DefaultValue : null);
		AttributeFactoryNode[] attributeFactories = AttributeFactories;
		for (int i = 0; i < attributeFactories.Length; i++)
		{
			AttributeFactoryNode attributeFactoryNode = attributeFactories[i];
			if (attributeFactoryNode.Factory != null)
			{
				Attribute customAttribute = info.GetCustomAttribute(attributeFactoryNode.Type);
				if (customAttribute != null)
				{
					return attributeFactoryNode.Factory(customAttribute, info, arg);
				}
			}
		}
		return info;
	}

	protected bool CanResolve(ParameterInfo info)
	{
		AttributeFactoryNode[] attributeFactories = AttributeFactories;
		for (int i = 0; i < attributeFactories.Length; i++)
		{
			AttributeFactoryNode attributeFactoryNode = attributeFactories[i];
			if (attributeFactoryNode.Factory != null)
			{
				Attribute customAttribute = info.GetCustomAttribute(attributeFactoryNode.Type);
				if (customAttribute != null)
				{
					return CanResolve(info.ParameterType, attributeFactoryNode.Name(customAttribute));
				}
			}
		}
		return CanResolve(info.ParameterType, null);
	}

	protected bool CanResolve(Type type, string name)
	{
		if (type.IsClass)
		{
			if (type.IsArray)
			{
				if (!Container._isExplicitlyRegistered(type, name))
				{
					return CanResolve(type.GetElementType(), name);
				}
				return true;
			}
			if (DelegateType.IsAssignableFrom(type) || typeof(string) == type || type.IsEnum || type.IsPrimitive || type.IsAbstract || !type.GetTypeInfo().DeclaredConstructors.Any((ConstructorInfo c) => !c.IsFamily && !c.IsPrivate))
			{
				return Container._isExplicitlyRegistered(type, name);
			}
			return true;
		}
		if (type.IsGenericType)
		{
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			if (genericTypeDefinition == typeof(IEnumerable<>) || Container._isExplicitlyRegistered(genericTypeDefinition, name))
			{
				return true;
			}
		}
		return Container._isExplicitlyRegistered(type, name);
	}

	protected override ResolveDelegate<BuilderContext> DependencyResolverFactory(Attribute attribute, object info, object value = null)
	{
		return delegate(ref BuilderContext context)
		{
			return context.Resolve(((ParameterInfo)info).ParameterType, ((DependencyResolutionAttribute)attribute).Name);
		};
	}

	protected override ResolveDelegate<BuilderContext> OptionalDependencyResolverFactory(Attribute attribute, object info, object value = null)
	{
		return delegate(ref BuilderContext context)
		{
			try
			{
				return context.Resolve(((ParameterInfo)info).ParameterType, ((DependencyResolutionAttribute)attribute).Name);
			}
			catch (Exception ex) when (!(ex.InnerException is CircularDependencyException))
			{
				return value;
			}
		};
	}
}
