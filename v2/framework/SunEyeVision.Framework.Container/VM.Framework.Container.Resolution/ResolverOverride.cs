using System;

namespace SunEyeVision.Framework.Container.Resolution;

public abstract class ResolverOverride
{
	protected Type Target;

	protected readonly Type Type;

	protected readonly string Name;

	protected ResolverOverride(string name)
	{
		Name = name;
	}

	protected ResolverOverride(Type target, Type type, string name)
	{
		Target = target;
		Type = type;
		Name = name;
	}

	public ResolverOverride OnType<T>()
	{
		Target = typeof(T);
		return this;
	}

	public ResolverOverride OnType(Type targetType)
	{
		Target = targetType;
		return this;
	}

	public virtual ResolveDelegate<TContext> GetResolver<TContext>(Type type) where TContext : IResolveContext
	{
		if (!(this is IResolve resolve))
		{
			throw new InvalidCastException("Derived type does not implement IResolve policy");
		}
		return resolve.Resolve;
	}

	public override int GetHashCode()
	{
		return ((Target?.GetHashCode() ?? 0) + (Name?.GetHashCode() ?? 0)) ^ GetType().GetHashCode();
	}

	public override bool Equals(object obj)
	{
		return this == obj as ResolverOverride;
	}

	public static bool operator ==(ResolverOverride left, ResolverOverride right)
	{
		return left?.GetHashCode() == right?.GetHashCode();
	}

	public static bool operator !=(ResolverOverride left, ResolverOverride right)
	{
		return !(left == right);
	}
}
