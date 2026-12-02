using System;

namespace SunEyeVision.Framework.Container.Resolution;

public class DependencyOverride : ResolverOverride, IEquatable<NamedType>, IResolve
{
	protected readonly object Value;

	public DependencyOverride(Type typeToConstruct, object dependencyValue)
		: base(null, typeToConstruct, null)
	{
		Value = dependencyValue;
	}

	public DependencyOverride(string name, object dependencyValue)
		: base(null, null, name)
	{
		Value = dependencyValue;
	}

	public DependencyOverride(Type type, string name, object value)
		: base(null, type, name)
	{
		Value = value;
	}

	public DependencyOverride(Type target, Type type, string name, object value)
		: base(target, type, name)
	{
		Value = value;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object other)
	{
		if (other != null)
		{
			if (other is DependencyOverride dependencyOverride)
			{
				DependencyOverride dependencyOverride2 = dependencyOverride;
				if (dependencyOverride2.Type == Type)
				{
					return dependencyOverride2.Name == Name;
				}
				return false;
			}
			if (other is NamedType namedType)
			{
				NamedType other2 = namedType;
				return Equals(other2);
			}
		}
		return false;
	}

	public bool Equals(NamedType other)
	{
		if (other.Type == Type)
		{
			return other.Name == Name;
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
public class DependencyOverride<T> : DependencyOverride
{
	public DependencyOverride(object dependencyValue)
		: base(null, typeof(T), null, dependencyValue)
	{
	}
}
