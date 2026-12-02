using System;
using System.Runtime.CompilerServices;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container;

public static class Override
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Property(string name, object value)
	{
		return new PropertyOverride(name, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Field(string name, object value)
	{
		return new FieldOverride(name, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Parameter(object value)
	{
		return new ParameterOverride(value?.GetType() ?? throw new ArgumentNullException("value"), value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Parameter(string name, object value)
	{
		return new ParameterOverride(name, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Parameter(Type type, object value)
	{
		return new ParameterOverride(type, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Parameter(Type type, string name, object value)
	{
		return new ParameterOverride(type, name, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Parameter<TType>(object value)
	{
		return new ParameterOverride(typeof(TType), value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Parameter<TType>(string name, object value)
	{
		return Parameter(typeof(TType), name, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Dependency(object value)
	{
		return Dependency(value?.GetType() ?? throw new ArgumentNullException("value"), null, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Dependency(string name, object value)
	{
		return Dependency(value?.GetType() ?? throw new ArgumentNullException("value"), name, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Dependency(Type type, object value)
	{
		return new DependencyOverride(type, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Dependency(Type type, string name, object value)
	{
		return new DependencyOverride(type, name, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Dependency<TType>(object value)
	{
		return new DependencyOverride(typeof(TType), value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ResolverOverride Dependency<TType>(string name, object value)
	{
		return new DependencyOverride(typeof(TType), name, value);
	}
}
