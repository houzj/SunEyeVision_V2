using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Lifetime;

namespace SunEyeVision.Framework.Container;

public static class UnityContainerAsyncExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType<T>(this IUnityContainerAsync container, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, typeof(T), null, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType<T>(this IUnityContainerAsync container, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, typeof(T), null, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType<T>(this IUnityContainerAsync container, string name, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, typeof(T), name, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType<T>(this IUnityContainerAsync container, string name, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, typeof(T), name, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType<TFrom, TTo>(this IUnityContainerAsync container, params InjectionMember[] injectionMembers) where TTo : TFrom
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(new Type[1] { typeof(TFrom) }, typeof(TTo), null, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType<TFrom, TTo>(this IUnityContainerAsync container, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers) where TTo : TFrom
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(new Type[1] { typeof(TFrom) }, typeof(TTo), null, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType<TFrom, TTo>(this IUnityContainerAsync container, string name, params InjectionMember[] injectionMembers) where TTo : TFrom
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(new Type[1] { typeof(TFrom) }, typeof(TTo), name, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType<TFrom, TTo>(this IUnityContainerAsync container, string name, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers) where TTo : TFrom
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(new Type[1] { typeof(TFrom) }, typeof(TTo), name, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterSingleton<T>(this IUnityContainerAsync container, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, typeof(T), null, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterSingleton<T>(this IUnityContainerAsync container, string name, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, typeof(T), name, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterSingleton<TFrom, TTo>(this IUnityContainerAsync container, params InjectionMember[] injectionMembers) where TTo : TFrom
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(new Type[1] { typeof(TFrom) }, typeof(TTo), null, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterSingleton<TFrom, TTo>(this IUnityContainerAsync container, string name, params InjectionMember[] injectionMembers) where TTo : TFrom
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(new Type[1] { typeof(TFrom) }, typeof(TTo), name, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType(this IUnityContainerAsync container, Type t, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, t, null, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType(this IUnityContainerAsync container, Type t, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, t, null, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType(this IUnityContainerAsync container, Type t, string name, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, t, name, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType(this IUnityContainerAsync container, Type t, string name, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, t, name, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType(this IUnityContainerAsync container, IEnumerable<Type> from, Type to, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(from, to, null, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType(this IUnityContainerAsync container, IEnumerable<Type> from, Type to, string name, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(from, to, name, null, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterType(this IUnityContainerAsync container, IEnumerable<Type> from, Type to, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(from, to, null, lifetimeManager, injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterSingleton(this IUnityContainerAsync container, Type t, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, t, null, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterSingleton(this IUnityContainerAsync container, Type t, string name, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(null, t, name, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterSingleton(this IUnityContainerAsync container, IEnumerable<Type> from, Type to, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(from, to, null, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterSingleton(this IUnityContainerAsync container, IEnumerable<Type> from, Type to, string name, params InjectionMember[] injectionMembers)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterType(from, to, name, new ContainerControlledLifetimeManager(), injectionMembers);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterInstance<TInterface>(this IUnityContainerAsync container, TInterface instance)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(new Type[1] { typeof(TInterface) }, null, instance, new ContainerControlledLifetimeManager());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterInstance<TInterface>(this IUnityContainerAsync container, TInterface instance, IInstanceLifetimeManager lifetimeManager)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(new Type[1] { typeof(TInterface) }, null, instance, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterInstance<TInterface>(this IUnityContainerAsync container, string name, TInterface instance)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(new Type[1] { typeof(TInterface) }, name, instance, new ContainerControlledLifetimeManager());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterInstance<TInterface>(this IUnityContainerAsync container, string name, TInterface instance, IInstanceLifetimeManager lifetimeManager)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(new Type[1] { typeof(TInterface) }, name, instance, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterInstance(this IUnityContainerAsync container, Type t, object instance)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(new Type[1] { t }, null, instance, new ContainerControlledLifetimeManager());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterInstance(this IUnityContainerAsync container, Type t, object instance, IInstanceLifetimeManager lifetimeManager)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(new Type[1] { t }, null, instance, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterInstance(this IUnityContainerAsync container, Type t, string name, object instance)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterInstance(new Type[1] { t }, name, instance, new ContainerControlledLifetimeManager());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterFactory<TInterface>(this IUnityContainerAsync container, Func<IUnityContainer, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		if (factory == null)
		{
			throw new ArgumentNullException("factory");
		}
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(new Type[1] { typeof(TInterface) }, null, (IUnityContainer c, Type t, string n) => factory(c), lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterFactory<TInterface>(this IUnityContainerAsync container, Func<IUnityContainer, Type, string, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(new Type[1] { typeof(TInterface) }, null, factory, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterFactory<TInterface>(this IUnityContainerAsync container, string name, Func<IUnityContainer, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		if (factory == null)
		{
			throw new ArgumentNullException("factory");
		}
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(new Type[1] { typeof(TInterface) }, name, (IUnityContainer c, Type t, string n) => factory(c), lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Task RegisterFactory<TInterface>(this IUnityContainerAsync container, string name, Func<IUnityContainer, Type, string, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(new Type[1] { typeof(TInterface) }, name, factory, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainerAsync RegisterFactory(this IUnityContainerAsync container, Type type, Func<IUnityContainerAsync, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(type, null, (IUnityContainerAsync c, Type t, string n) => factory(c), lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainerAsync RegisterFactory(this IUnityContainerAsync container, Type type, Func<IUnityContainerAsync, Type, string, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(type, null, factory, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainerAsync RegisterFactory(this IUnityContainerAsync container, Type type, string name, Func<IUnityContainerAsync, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(type, name, (IUnityContainerAsync c, Type t, string n) => factory(c), lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IUnityContainerAsync RegisterFactory(this IUnityContainerAsync container, Type type, string name, Func<IUnityContainerAsync, Type, string, object> factory, IFactoryLifetimeManager lifetimeManager = null)
	{
		return (container ?? throw new ArgumentNullException("container")).RegisterFactory(type, name, factory, lifetimeManager);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsRegistered(this IUnityContainerAsync container, Type typeToCheck)
	{
		return (container ?? throw new ArgumentNullException("container")).IsRegistered(typeToCheck ?? throw new ArgumentNullException("typeToCheck"), null);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsRegistered<T>(this IUnityContainerAsync container)
	{
		return (container ?? throw new ArgumentNullException("container")).IsRegistered(typeof(T), null);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsRegistered<T>(this IUnityContainerAsync container, string nameToCheck)
	{
		return (container ?? throw new ArgumentNullException("container")).IsRegistered(typeof(T), nameToCheck);
	}
}
