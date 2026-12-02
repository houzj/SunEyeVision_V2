using System;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Resolution;

[Obsolete("This type has been deprecated as degrading performance. Use DependencyOverride instead.", false)]
public class TypeBasedOverride : ResolverOverride, IEquatable<ParameterInfo>, IEquatable<PropertyInfo>
{
	private readonly ResolverOverride _innerOverride;

	public TypeBasedOverride(Type targetType, ResolverOverride innerOverride)
		: base(targetType, null, null)
	{
		_innerOverride = (innerOverride ?? throw new ArgumentNullException("innerOverride")).OnType(targetType ?? throw new ArgumentNullException("targetType"));
	}

	public override ResolveDelegate<TContext> GetResolver<TContext>(Type type)
	{
		return _innerOverride.GetResolver<TContext>(type);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		return _innerOverride.Equals(obj);
	}

	public bool Equals(PropertyInfo other)
	{
		if (_innerOverride is IEquatable<PropertyInfo> equatable)
		{
			return equatable.Equals(other);
		}
		return false;
	}

	public bool Equals(ParameterInfo other)
	{
		if (_innerOverride is IEquatable<ParameterInfo> equatable)
		{
			return equatable.Equals(other);
		}
		return false;
	}
}
[Obsolete("This type has been deprecated as degrading performance. Use DependencyOverride instead.", false)]
public class TypeBasedOverride<T> : TypeBasedOverride
{
	public TypeBasedOverride(ResolverOverride innerOverride)
		: base(typeof(T), innerOverride)
	{
	}
}
