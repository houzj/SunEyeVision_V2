using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using SunEyeVision.Framework.Container.Injection;

namespace SunEyeVision.Framework.Container;

public static class Invoke
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Ctor()
	{
		return new InjectionConstructor();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Ctor(params object[] parameters)
	{
		return new InjectionConstructor(parameters);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Ctor(params Type[] parameters)
	{
		return new InjectionConstructor(parameters);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Ctor(ConstructorInfo info, params object[] parameters)
	{
		return new InjectionConstructor(info, parameters);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Constructor()
	{
		return new InjectionConstructor();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Constructor(params object[] parameters)
	{
		return new InjectionConstructor(parameters);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Constructor(params Type[] parameters)
	{
		return new InjectionConstructor(parameters);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Constructor(ConstructorInfo info, params object[] parameters)
	{
		return new InjectionConstructor(info, parameters);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static InjectionMember Method(string name, params object[] parameters)
	{
		return new InjectionMethod(name, parameters);
	}
}
