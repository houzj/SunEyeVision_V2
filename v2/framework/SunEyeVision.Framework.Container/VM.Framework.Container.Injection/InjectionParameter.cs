using System;
using System.Diagnostics;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Injection;

[DebuggerDisplay("InjectionParameter: Type={ParameterType.Name ?? \"Any\"} Value={_value ?? \"null\"}")]
public class InjectionParameter : ParameterBase, IResolve
{
	private readonly object _value;

	public InjectionParameter(object value)
		: base((value ?? throw new ArgumentNullException("value")).GetType())
	{
		_value = value;
	}

	public InjectionParameter(Type parameterType, object parameterValue)
		: base(parameterType)
	{
		_value = parameterValue;
	}

	public object Resolve<TContext>(ref TContext context) where TContext : IResolveContext
	{
		return _value;
	}

	public override string ToString()
	{
		return string.Format("InjectionParameter: Type={0} Value={1}", ParameterType.Name, _value ?? "null");
	}
}
public class InjectionParameter<TParameter> : InjectionParameter
{
	public InjectionParameter(TParameter value)
		: base(typeof(TParameter), value)
	{
	}
}
