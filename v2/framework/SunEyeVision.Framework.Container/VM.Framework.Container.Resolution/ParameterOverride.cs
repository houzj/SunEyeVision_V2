using System;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Resolution;

public class ParameterOverride : ResolverOverride, IEquatable<ParameterInfo>, IResolve
{
	protected readonly object Value;

	public ParameterOverride(string parameterName, object parameterValue)
		: base(null, null, parameterName)
	{
		Value = parameterValue;
	}

	public ParameterOverride(Type parameterType, object parameterValue)
		: base(null, parameterType, null)
	{
		Value = parameterValue;
	}

	public ParameterOverride(Type parameterType, string parameterName, object parameterValue)
		: base(null, parameterType, parameterName)
	{
		Value = parameterValue;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object other)
	{
		if (other != null)
		{
			if (other is ParameterInfo parameterInfo)
			{
				ParameterInfo other2 = parameterInfo;
				return Equals(other2);
			}
			if (other is ParameterOverride parameterOverride)
			{
				ParameterOverride parameterOverride2 = parameterOverride;
				if ((null == Target || parameterOverride2.Target == Target) && (null == Type || parameterOverride2.Type == Type))
				{
					if (Name != null)
					{
						return parameterOverride2.Name == Name;
					}
					return true;
				}
				return false;
			}
		}
		return base.Equals(other);
	}

	public bool Equals(ParameterInfo other)
	{
		if (other != null && (null == Target || other.Member.DeclaringType == Target) && (null == Type || other.ParameterType == Type))
		{
			if (Name != null)
			{
				return other.Name == Name;
			}
			return true;
		}
		return false;
	}

	public object Resolve<TContext>(ref TContext context) where TContext : IResolveContext
	{
		if (Value is IResolve resolve)
		{
			return resolve.Resolve(ref context);
		}
		if (Value is IResolverFactory<Type> resolverFactory)
		{
			return resolverFactory.GetResolver<TContext>(Type)(ref context);
		}
		return Value;
	}
}
