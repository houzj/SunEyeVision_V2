using System;
using System.Diagnostics;
using System.Reflection;
using SunEyeVision.Framework.Container.Exceptions;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Injection;

[DebuggerDisplay("OptionalParameter: Type={ParameterType?.Name ?? \"Any\"} Name={_name ?? \"null\"}")]
public class OptionalParameter : ParameterBase, IResolverFactory<Type>, IResolverFactory<ParameterInfo>
{
	private readonly string _name;

	public OptionalParameter()
	{
	}

	public OptionalParameter(Type type)
		: base(type)
	{
	}

	public OptionalParameter(string name)
	{
		_name = name;
	}

	public OptionalParameter(Type type, string name)
		: base(type)
	{
		_name = name;
	}

	public ResolveDelegate<TContext> GetResolver<TContext>(Type type) where TContext : IResolveContext
	{
		return delegate(ref TContext c)
		{
			try
			{
				Type type2 = ParameterType ?? type;
				string name = _name;
				return c.Resolve(type2, name);
			}
			catch (Exception ex) when (!(ex is CircularDependencyException))
			{
				return (object)null;
			}
		};
	}

	public ResolveDelegate<TContext> GetResolver<TContext>(ParameterInfo info) where TContext : IResolveContext
	{
		object value = (info.HasDefaultValue ? info.DefaultValue : null);
		if (null == ParameterType || (ParameterType.IsGenericType && ParameterType.ContainsGenericParameters) || (ParameterType.IsArray && ParameterType.GetElementType().IsGenericParameter) || ParameterType.IsGenericParameter)
		{
			Type type = info.ParameterType;
			return delegate(ref TContext c)
			{
				try
				{
					Type type2 = type;
					string name = _name;
					return c.Resolve(type2, name);
				}
				catch (Exception ex) when (!(ex is CircularDependencyException))
				{
					return value;
				}
			};
		}
		return delegate(ref TContext c)
		{
			try
			{
				Type parameterType = ParameterType;
				string name = _name;
				return c.Resolve(parameterType, name);
			}
			catch (Exception ex) when (!(ex is CircularDependencyException))
			{
				return value;
			}
		};
	}

	public override string ToString()
	{
		return string.Format("OptionalParameter: Type={0} Name={1}", ParameterType?.Name ?? "Any", _name ?? "null");
	}
}
public class OptionalParameter<T> : OptionalParameter
{
	public OptionalParameter()
		: base(typeof(T))
	{
	}

	public OptionalParameter(string name)
		: base(typeof(T), name)
	{
	}
}
