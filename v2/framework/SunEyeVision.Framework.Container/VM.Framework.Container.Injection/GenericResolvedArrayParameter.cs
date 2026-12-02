using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Injection;

[DebuggerDisplay("GenericResolvedArrayParameter: Type={ParameterTypeName}")]
public class GenericResolvedArrayParameter : GenericBase
{
	private delegate object Resolver<TContext>(ref TContext context, object[] values) where TContext : IResolveContext;

	private readonly object[] _values;

	private static readonly MethodInfo ResolverMethod = typeof(GenericResolvedArrayParameter).GetTypeInfo().GetDeclaredMethod("DoResolve");

	public override string ParameterTypeName => base.ParameterTypeName + "[]";

	public GenericResolvedArrayParameter(string genericParameterName, params object[] elementValues)
		: base(genericParameterName)
	{
		_values = elementValues;
	}

	public override bool Equals(Type type)
	{
		if (null == type || !type.IsArray || type.GetArrayRank() != 1)
		{
			return false;
		}
		Type elementType = type.GetElementType();
		if (elementType.GetTypeInfo().IsGenericParameter)
		{
			return elementType.GetTypeInfo().Name == base.ParameterTypeName;
		}
		return false;
	}

	protected override ResolveDelegate<TContext> GetResolver<TContext>(Type type, string name)
	{
		Type elementType = type.GetElementType();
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

	public override string ToString()
	{
		return $"GenericResolvedArrayParameter: Type={ParameterTypeName}";
	}

	public static object DoResolve<TContext, TElement>(ref TContext context, object[] values) where TContext : IResolveContext
	{
		TElement[] array = new TElement[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			array[i] = (TElement)ResolveValue(ref context, values[i]);
		}
		return array;
		static object ResolveValue(ref TContext c, object value)
		{
			if (value != null)
			{
				if (value is ResolveDelegate<TContext> resolveDelegate)
				{
					return resolveDelegate(ref c);
				}
				if (value is IResolve resolve)
				{
					return resolve.Resolve(ref c);
				}
			}
			return value;
		}
	}
}
