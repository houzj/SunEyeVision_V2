using System;
using System.Diagnostics;
using System.Reflection;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Injection;

[DebuggerDisplay("ResolvedParameter: Type={ParameterType?.Name ?? \"Any\"} Name={_name ?? \"null\"}")]
public class ResolvedParameter : ParameterBase, IResolverFactory<Type>, IResolverFactory<ParameterInfo>
{
	private readonly string _name;

	public ResolvedParameter()
	{
	}

	public ResolvedParameter(Type parameterType)
		: base(parameterType)
	{
	}

	public ResolvedParameter(string name)
	{
		_name = name;
	}

	public ResolvedParameter(Type parameterType, string name)
		: base(parameterType)
	{
		_name = name;
	}

	public ResolveDelegate<TContext> GetResolver<TContext>(Type type) where TContext : IResolveContext
	{
		if (null == ParameterType || (ParameterType.IsGenericType && ParameterType.ContainsGenericParameters) || (ParameterType.IsArray && ParameterType.GetElementType().IsGenericParameter) || ParameterType.IsGenericParameter)
		{
			return delegate(ref TContext c)
			{
				Type type2 = type;
				string name = _name;
				return c.Resolve(type2, name);
			};
		}
		return delegate(ref TContext c)
		{
			Type parameterType = ParameterType;
			string name = _name;
			return c.Resolve(parameterType, name);
		};
	}

	public ResolveDelegate<TContext> GetResolver<TContext>(ParameterInfo info) where TContext : IResolveContext
	{
		if (null == ParameterType || (ParameterType.IsGenericType && ParameterType.ContainsGenericParameters) || (ParameterType.IsArray && ParameterType.GetElementType().IsGenericParameter) || ParameterType.IsGenericParameter)
		{
			Type type = info.ParameterType;
			return delegate(ref TContext c)
			{
				Type type2 = type;
				string name = _name;
				return c.Resolve(type2, name);
			};
		}
		return delegate(ref TContext c)
		{
			Type parameterType = ParameterType;
			string name = _name;
			return c.Resolve(parameterType, name);
		};
	}

	public override string ToString()
	{
		return string.Format("ResolvedParameter: Type={0} Name={1}", ParameterType?.Name ?? "Any", _name ?? "null");
	}
}
public class ResolvedParameter<TParameter> : ResolvedParameter
{
	public ResolvedParameter()
		: base(typeof(TParameter))
	{
	}

	public ResolvedParameter(string name)
		: base(typeof(TParameter), name)
	{
	}
}
