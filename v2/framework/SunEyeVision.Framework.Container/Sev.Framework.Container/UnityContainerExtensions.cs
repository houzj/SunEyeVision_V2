using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container;

public static class UnityContainerExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType<T>(this IUnityContainer container, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, typeof(T), null, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType<T>(this IUnityContainer container, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, typeof(T), null, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType<T>(this IUnityContainer container, string name, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, typeof(T), name, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType<T>(this IUnityContainer container, string name, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, typeof(T), name, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType<TFrom, TTo>(this IUnityContainer container, params InjectionMember[] injectionMembers) where TTo : TFrom
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(typeof(TFrom), typeof(TTo), null, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType<TFrom, TTo>(this IUnityContainer container, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers) where TTo : TFrom
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(typeof(TFrom), typeof(TTo), null, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType<TFrom, TTo>(this IUnityContainer container, string name, params InjectionMember[] injectionMembers) where TTo : TFrom
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(typeof(TFrom), typeof(TTo), name, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType<TFrom, TTo>(this IUnityContainer container, string name, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers) where TTo : TFrom
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(typeof(TFrom), typeof(TTo), name, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterSingleton<T>(this IUnityContainer container, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, typeof(T), null, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterSingleton<T>(this IUnityContainer container, string name, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, typeof(T), name, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterSingleton<TFrom, TTo>(this IUnityContainer container, params InjectionMember[] injectionMembers) where TTo : TFrom
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(typeof(TFrom), typeof(TTo), null, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterSingleton<TFrom, TTo>(this IUnityContainer container, string name, params InjectionMember[] injectionMembers) where TTo : TFrom
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(typeof(TFrom), typeof(TTo), name, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType(this IUnityContainer container, Type t, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, t, null, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType(this IUnityContainer container, Type t, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, t, null, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType(this IUnityContainer container, Type t, string name, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, t, name, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType(this IUnityContainer container, Type t, string name, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, t, name, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType(this IUnityContainer container, Type from, Type to, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(from, to, null, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType(this IUnityContainer container, Type from, Type to, string name, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(from, to, name, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterType(this IUnityContainer container, Type from, Type to, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(from, to, null, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterSingleton(this IUnityContainer container, Type t, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, t, null, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterSingleton(this IUnityContainer container, Type t, string name, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, t, name, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterSingleton(this IUnityContainer container, Type from, Type to, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(from, to, null, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterSingleton(this IUnityContainer container, Type from, Type to, string name, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(from, to, name, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterInstance<TInterface>(this IUnityContainer container, TInterface instance)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(typeof(TInterface), null, instance, new ContainerControlledLifetimeManager());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterInstance<TInterface>(this IUnityContainer container, TInterface instance, IInstanceLifetimeManager lifetimeManager)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(typeof(TInterface), null, instance, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterInstance<TInterface>(this IUnityContainer container, string name, TInterface instance)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(typeof(TInterface), name, instance, new ContainerControlledLifetimeManager());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterInstance<TInterface>(this IUnityContainer container, string name, TInterface instance, IInstanceLifetimeManager lifetimeManager)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(typeof(TInterface), name, instance, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterInstance(this IUnityContainer container, Type t, object instance)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(t, null, instance, new ContainerControlledLifetimeManager());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterInstance(this IUnityContainer container, Type t, object instance, IInstanceLifetimeManager lifetimeManager)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(t, null, instance, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterInstance(this IUnityContainer container, Type t, string name, object instance)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(t, name, instance, new ContainerControlledLifetimeManager());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterFactory<TInterface>(this IUnityContainer container, Func<IUnityContainer, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		if (factory == null)
		{
			throw new ArgumentNullException("factory");
		}
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(typeof(TInterface), null, (IUnityContainer c, Type t, string n) => factory(c), lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterFactory<TInterface>(this IUnityContainer container, Func<IUnityContainer, Type, string, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(typeof(TInterface), null, factory, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterFactory<TInterface>(this IUnityContainer container, string name, Func<IUnityContainer, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		if (factory == null)
		{
			throw new ArgumentNullException("factory");
		}
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(typeof(TInterface), name, (IUnityContainer c, Type t, string n) => factory(c), lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterFactory<TInterface>(this IUnityContainer container, string name, Func<IUnityContainer, Type, string, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(typeof(TInterface), name, factory, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterFactory(this IUnityContainer container, Type type, Func<IUnityContainer, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(type, null, (IUnityContainer c, Type t, string n) => factory(c), lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterFactory(this IUnityContainer container, Type type, Func<IUnityContainer, Type, string, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(type, null, factory, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterFactory(this IUnityContainer container, Type type, string name, Func<IUnityContainer, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(type, name, (IUnityContainer c, Type t, string n) => factory(c), lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainer RegisterFactory(this IUnityContainer container, Type type, string name, Func<IUnityContainer, Type, string, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(type, name, factory, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T Resolve<T>(this IUnityContainer container, params ResolverOverride[] overrides)
	{
		return (T)(container ?? throw new ArgumentNullException("container")).Resolve(typeof(T), null, overrides);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T Resolve<T>(this IUnityContainer container, string name, params ResolverOverride[] overrides)
	{
		return (T)(container ?? throw new ArgumentNullException("container")).Resolve(typeof(T), name, overrides);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static object Resolve(this IUnityContainer container, Type t, params ResolverOverride[] overrides)
	{
		return (container ?? throw new ArgumentNullException("container")).Resolve(t, null, overrides);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IEnumerable<object> ResolveAll(this IUnityContainer container, Type type, params ResolverOverride[] resolverOverrides)
	{
		object obj = (container ?? throw new ArgumentNullException("container")).Resolve((type ?? throw new ArgumentNullException("type")).MakeArrayType(), resolverOverrides);
		if (!(obj is IEnumerable<object> result))
		{
			return ((Array)obj).Cast<object>();
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IEnumerable<T> ResolveAll<T>(this IUnityContainer container, params ResolverOverride[] resolverOverrides)
	{
		return (container ?? throw new ArgumentNullException("container")).ResolveAll(typeof(T), resolverOverrides).Cast<T>();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T BuildUp<T>(this IUnityContainer container, T existing, params ResolverOverride[] resolverOverrides)
	{
		if (existing == null)
		{
			throw new ArgumentNullException("existing");
		}
		return (T)(container ?? throw new ArgumentNullException("container")).BuildUp(typeof(T), existing, null, resolverOverrides);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T BuildUp<T>(this IUnityContainer container, T existing, string name, params ResolverOverride[] resolverOverrides)
	{
		if (existing == null)
		{
			throw new ArgumentNullException("existing");
		}
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		return (T)container.BuildUp(typeof(T), existing, name, resolverOverrides);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static object BuildUp(this IUnityContainer container, Type t, object existing, params ResolverOverride[] resolverOverrides)
	{
		return (container ?? throw new ArgumentNullException("container")).BuildUp(t, existing, null, resolverOverrides);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsRegistered(this IUnityContainer container, Type typeToCheck)
	{
		return (container ?? throw new ArgumentNullException("container")).IsRegistered(typeToCheck ?? throw new ArgumentNullException("typeToCheck"), null);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsRegistered<T>(this IUnityContainer container)
	{
		return (container ?? throw new ArgumentNullException("container")).IsRegistered(typeof(T), null);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsRegistered<T>(this IUnityContainer container, string nameToCheck)
	{
		return (container ?? throw new ArgumentNullException("container")).IsRegistered(typeof(T), nameToCheck);
	}
}
