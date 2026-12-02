using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Injection;

[DebuggerDisplay("ResolvedArrayParameter: Type={ParameterType.Name}")]
public class ResolvedArrayParameter : ParameterBase, IResolverFactory<Type>, IResolverFactory<ParameterInfo>
{
	private delegate object Resolver<TContext>(ref TContext context, object[] values) where TContext : IResolveContext;

	private readonly object[] _values;

	private readonly Type _elementType;

	private static readonly MethodInfo ResolverMethod = typeof(GenericResolvedArrayParameter).GetTypeInfo().GetDeclaredMethod("DoResolve");

	public ResolvedArrayParameter(Type elementType, params object[] elementValues)
		: this(elementType.MakeArrayType(), elementType, elementValues)
	{
	}

	protected ResolvedArrayParameter(Type arrayParameterType, Type elementType, params object[] elementValues)
		: base(arrayParameterType)
	{
		_elementType = elementType ?? throw new ArgumentNullException("elementType");
		_values = elementValues;
		foreach (object obj in elementValues)
		{
			if ((!(obj is IEquatable<Type> equatable) || !equatable.Equals(elementType)) && (!(obj is Type type) || !(type == _elementType)) && !_elementType.IsAssignableFrom(obj?.GetType()))
			{
				throw new InvalidOperationException($"The type {obj?.GetType()} cannot be assigned to variables of type {elementType}.");
			}
		}
	}

	public ResolveDelegate<TContext> GetResolver<TContext>(Type type) where TContext : IResolveContext
	{
		Type elementType = ((!_elementType.IsArray) ? _elementType : _elementType.GetArrayParameterType(type.GetTypeInfo().GenericTypeArguments));
		Resolver<TContext> resolverMethod = (Resolver<TContext>)ResolverMethod.MakeGenericMethod(typeof(TContext), elementType).CreateDelegate(typeof(Resolver<TContext>));
		object[] values = _values.Select((object value) =>
		{
			if (value != null)
			{
				if (value is IResolverFactory<Type> resolverFactory)
				{
					return resolverFactory.GetResolver<TContext>(elementType);
				}
				if (value is Type && typeof(Type) != elementType)
				{
					return (ResolveDelegate<TContext>)delegate(ref TContext context)
					{
						Type type2 = elementType;
						return context.Resolve(type2, null);
					};
				}
			}
			return value;
		}).ToArray();
		return delegate(ref TContext context)
		{
			return resolverMethod(ref context, values);
		};
	}

	public ResolveDelegate<TContext> GetResolver<TContext>(ParameterInfo info) where TContext : IResolveContext
	{
		Type elementType = (info.ParameterType.IsArray ? info.ParameterType.GetElementType() : _elementType);
		Resolver<TContext> resolverMethod = (Resolver<TContext>)ResolverMethod.MakeGenericMethod(typeof(TContext), elementType).CreateDelegate(typeof(Resolver<TContext>));
		object[] values = _values.Select((object value) =>
		{
			if (value != null)
			{
				if (value is IResolverFactory<Type> resolverFactory)
				{
					return resolverFactory.GetResolver<TContext>(elementType);
				}
				if (value is Type && typeof(Type) != elementType)
				{
					return (ResolveDelegate<TContext>)delegate(ref TContext context)
					{
						Type type = elementType;
						return context.Resolve(type, null);
					};
				}
			}
			return value;
		}).ToArray();
		return delegate(ref TContext context)
		{
			return resolverMethod(ref context, values);
		};
	}

	public override string ToString()
	{
		return $"ResolvedArrayParameter: Type={ParameterType.Name}";
	}
}
public class ResolvedArrayParameter<TElement> : ResolvedArrayParameter
{
	public ResolvedArrayParameter(params object[] elementValues)
		: base(typeof(TElement[]), typeof(TElement), elementValues)
	{
	}
}
