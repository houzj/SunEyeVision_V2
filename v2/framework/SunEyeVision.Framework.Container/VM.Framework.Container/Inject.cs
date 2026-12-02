using System;
using System.Runtime.CompilerServices;
using SunEyeVision.Framework.Container.Injection;

namespace SunEyeVision.Framework.Container;

public static class Inject
{
	public static ParameterBase Array(Type elementType, params object[] elementValues)
	{
		return new ResolvedArrayParameter(elementType, elementValues);
	}

	public static ParameterBase Array<TElement>(params object[] elementValues)
	{
		return new ResolvedArrayParameter(typeof(TElement), elementValues);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Parameter(object value)
	{
		return new InjectionParameter(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Parameter(Type type, object value)
	{
		return new InjectionParameter(type ?? throw new ArgumentNullException("type"), value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ParameterBase Parameter<TTarget>(object value)
	{
		return new InjectionParameter(typeof(TTarget), value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Field(string name, object value)
	{
		return new InjectionField(name ?? throw new ArgumentNullException("name"), value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Property(string name, object value)
	{
		return new InjectionProperty(name ?? throw new ArgumentNullException("name"), value);
	}
}
