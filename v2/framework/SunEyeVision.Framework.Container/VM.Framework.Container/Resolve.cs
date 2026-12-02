using System;
using System.Runtime.CompilerServices;
using SunEyeVision.Framework.Container.Injection;

namespace SunEyeVision.Framework.Container;

public static class Resolve
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Dependency<TTarget>()
	{
		return new ResolvedParameter(typeof(TTarget), null);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Dependency<TTarget>(string name)
	{
		return new ResolvedParameter(typeof(TTarget), name);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Parameter()
	{
		return new ResolvedParameter();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Parameter(string name)
	{
		return new ResolvedParameter(name);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Parameter(Type type)
	{
		return new ResolvedParameter(type);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Parameter<TTarget>()
	{
		return new ResolvedParameter(typeof(TTarget));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Parameter(Type type, string name)
	{
		return new ResolvedParameter(type, name);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Parameter<TTarget>(string name)
	{
		return new ResolvedParameter(typeof(TTarget), name);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static GenericParameter Generic(string genericParameterName)
	{
		return new GenericParameter(genericParameterName);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static GenericParameter Generic(string genericParameterName, string registrationName)
	{
		return new GenericParameter(genericParameterName, registrationName);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Optional()
	{
		return new OptionalParameter();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Optional(string name)
	{
		return new OptionalParameter(name);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Optional(Type type)
	{
		return new OptionalParameter(type);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Optional<TTarget>()
	{
		return new OptionalParameter(typeof(TTarget));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Optional(Type type, string name)
	{
		return new OptionalParameter(type, name);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Optional<TTarget>(string name)
	{
		return new OptionalParameter(typeof(TTarget), name);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Field(string name)
	{
		return new InjectionField(name);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember OptionalField(string name)
	{
		return new InjectionField(name, ResolutionOption.Optional);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Property(string name)
	{
		return new InjectionProperty(name ?? throw new ArgumentNullException("name"));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember OptionalProperty(string name)
	{
		return new InjectionProperty(name ?? throw new ArgumentNullException("name"), ResolutionOption.Optional);
	}
}
