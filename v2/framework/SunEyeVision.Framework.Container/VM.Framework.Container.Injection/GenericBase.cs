using System;
using System.Reflection;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Injection;

public abstract class GenericBase : ParameterValue, IResolverFactory<Type>, IResolverFactory<ParameterInfo>
{
	private readonly string _name;

	private readonly bool _isArray;

	private readonly string _genericParameterName;

	public virtual string ParameterTypeName => _genericParameterName;

	protected GenericBase(string genericParameterName)
		: this(genericParameterName, null)
	{
	}

	protected GenericBase(string genericParameterName, string resolutionName)
	{
		if (genericParameterName == null)
		{
			throw new ArgumentNullException("genericParameterName");
		}
		if (genericParameterName.EndsWith("[]", StringComparison.Ordinal) || genericParameterName.EndsWith("()", StringComparison.Ordinal))
		{
			_genericParameterName = genericParameterName.Replace("[]", string.Empty).Replace("()", string.Empty);
			_isArray = true;
		}
		else
		{
			_genericParameterName = genericParameterName;
			_isArray = false;
		}
		_name = resolutionName;
	}

	public override bool Equals(Type type)
	{
		if (null == type)
		{
			return false;
		}
		if (!_isArray)
		{
			if (type.GetTypeInfo().IsGenericParameter)
			{
				return type.GetTypeInfo().Name == _genericParameterName;
			}
			return false;
		}
		if (type.IsArray && type.GetElementType().GetTypeInfo().IsGenericParameter)
		{
			return type.GetElementType().GetTypeInfo().Name == _genericParameterName;
		}
		return false;
	}

	public virtual ResolveDelegate<TContext> GetResolver<TContext>(Type type) where TContext : IResolveContext
	{
		return GetResolver<TContext>(type, _name);
	}

	public virtual ResolveDelegate<TContext> GetResolver<TContext>(ParameterInfo info) where TContext : IResolveContext
	{
		Type parameterType = info.ParameterType;
		return GetResolver<TContext>(parameterType, _name);
	}

	protected virtual ResolveDelegate<TContext> GetResolver<TContext>(Type type, string name) where TContext : IResolveContext
	{
		return delegate(ref TContext context)
		{
			Type type2 = type;
			string name2 = name;
			return context.Resolve(type2, name2);
		};
	}
}
