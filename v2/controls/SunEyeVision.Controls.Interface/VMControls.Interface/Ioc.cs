using System;
using SunEyeVision.Framework.Container;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Controls.Interface;

public static class Ioc
{
	public static IUnityContainer _unityContainer;

	static Ioc()
	{
		_unityContainer = new UnityContainer();
	}

	public static T HotGet<T>()
	{
		if (CheckAdditionExist.IsExistAddition && _unityContainer.IsRegistered<T>())
		{
			return _unityContainer.Resolve<T>(new ResolverOverride[0]);
		}
		return default;
	}

	public static T Get<T>()
	{
		if (_unityContainer.IsRegistered<T>())
		{
			return _unityContainer.Resolve<T>(new ResolverOverride[0]);
		}
		return default;
	}

	public static T Get<T>(string name)
	{
		if (_unityContainer.IsRegistered<T>(name))
		{
			return _unityContainer.Resolve<T>(name, new ResolverOverride[0]);
		}
		return default;
	}

	public static bool IsRegistered<T>()
	{
		return _unityContainer.IsRegistered<T>();
	}

	public static bool IsRegistered<T>(string name)
	{
		return _unityContainer.IsRegistered<T>(name);
	}

	public static bool IsRegistered(Type type)
	{
		return _unityContainer.IsRegistered(type);
	}

	public static object Get(Type type, string name = null)
	{
		if (_unityContainer.IsRegistered(type, name))
		{
			return _unityContainer.Resolve(type, name);
		}
		return null;
	}

	private static void SetInternal(Type from, Type to, bool isSingle, string name, Type behavior)
	{
		ITypeLifetimeManager lifetimeManager = ((!isSingle) ? TypeLifetime.Transient : TypeLifetime.Singleton);
		// AOP 行为注入依赖 .NET Remoting 透明代理，.NET Core 起不可用；显式拒绝而不是静默忽略。
		if (behavior != null)
		{
			throw new NotSupportedException("AOP 行为注入依赖 .NET Remoting 拦截，本版本不支持。");
		}
		_unityContainer.RegisterType(from, to, name, lifetimeManager, null);
	}

	private static void SetInternal(Type type, bool isSingle, string name, Type behavior)
	{
		ITypeLifetimeManager lifetimeManager = ((!isSingle) ? TypeLifetime.Transient : TypeLifetime.Singleton);
		if (behavior != null)
		{
			throw new NotSupportedException("AOP 行为注入依赖 .NET Remoting 拦截，本版本不支持。");
		}
		_unityContainer.RegisterType(type, name, lifetimeManager, null);
	}

	public static void Set<TClass, TClassImp>(bool isSingle = true, string name = null, Type behavior = null)
	{
		SetInternal(typeof(TClass), typeof(TClassImp), isSingle, name, behavior);
	}

	public static void Set(Type type, Type typeto, bool isSingle = true, string name = null, Type behavior = null)
	{
		SetInternal(type, typeto, isSingle, name, behavior);
	}

	public static void Set<T>(bool isSingle = true, string name = null, Type behavior = null)
	{
		SetInternal(typeof(T), isSingle, name, behavior);
	}

	public static void Set(Type type, bool isSingle = true, string name = null, Type behavior = null)
	{
		SetInternal(type, isSingle, name, behavior);
	}

	public static void Set<T>(object instance, string name = null)
	{
		_unityContainer.RegisterInstance(typeof(T), name, instance, InstanceLifetime.Singleton);
	}
}
