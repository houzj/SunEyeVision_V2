using System;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Resolution;

public class FieldOverride : ResolverOverride, IEquatable<FieldInfo>, IResolve
{
	protected readonly object Value;

	public FieldOverride(string fieldName, object fieldValue)
		: base(fieldName)
	{
		Value = fieldValue;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object other)
	{
		if (other != null)
		{
			if (other is FieldInfo fieldInfo)
			{
				FieldInfo other2 = fieldInfo;
				return Equals(other2);
			}
			if (other is FieldOverride fieldOverride)
			{
				FieldOverride fieldOverride2 = fieldOverride;
				if ((null == Target || fieldOverride2.Target == Target) && (null == Type || fieldOverride2.Type == Type))
				{
					if (Name != null)
					{
						return fieldOverride2.Name == Name;
					}
					return true;
				}
				return false;
			}
		}
		return base.Equals(other);
	}

	public bool Equals(FieldInfo other)
	{
		if (null != other && (null == Target || other.DeclaringType == Target) && (null == Type || other.FieldType == Type))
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
