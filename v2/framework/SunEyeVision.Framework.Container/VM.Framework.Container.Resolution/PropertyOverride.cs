using System;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Resolution;

public class PropertyOverride : ResolverOverride, IEquatable<PropertyInfo>, IResolve
{
	protected readonly object Value;

	public PropertyOverride(string propertyName, object propertyValue)
		: base(propertyName)
	{
		Value = propertyValue;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object other)
	{
		if (other != null)
		{
			if (other is PropertyInfo propertyInfo)
			{
				PropertyInfo other2 = propertyInfo;
				return Equals(other2);
			}
			if (other is PropertyOverride propertyOverride)
			{
				PropertyOverride propertyOverride2 = propertyOverride;
				if ((null == Target || propertyOverride2.Target == Target) && (null == Type || propertyOverride2.Type == Type))
				{
					if (Name != null)
					{
						return propertyOverride2.Name == Name;
					}
					return true;
				}
				return false;
			}
		}
		return base.Equals(other);
	}

	public bool Equals(PropertyInfo other)
	{
		if (null != other && (null == Target || other.DeclaringType == Target) && (null == Type || other.PropertyType == Type))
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
