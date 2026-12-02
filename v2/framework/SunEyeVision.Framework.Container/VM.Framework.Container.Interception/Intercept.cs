using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;
using SunEyeVision.Framework.Container.Interception.Interceptors;
using SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;
using SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;
using SunEyeVision.Framework.Container.Interception.Properties;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception;

public static class Intercept
{
	public static T ThroughProxyWithAdditionalInterfaces<T>(T target, IInstanceInterceptor interceptor, IEnumerable<IInterceptionBehavior> interceptionBehaviors, IEnumerable<Type> additionalInterfaces) where T : class
	{
		return (T)ThroughProxyWithAdditionalInterfaces(typeof(T), target, interceptor, interceptionBehaviors, additionalInterfaces);
	}

	public static T ThroughProxy<T>(T target, IInstanceInterceptor interceptor, IEnumerable<IInterceptionBehavior> interceptionBehaviors) where T : class
	{
		return (T)ThroughProxyWithAdditionalInterfaces(typeof(T), target, interceptor, interceptionBehaviors, Type.EmptyTypes);
	}

	public static object ThroughProxyWithAdditionalInterfaces(Type interceptedType, object target, IInstanceInterceptor interceptor, IEnumerable<IInterceptionBehavior> interceptionBehaviors, IEnumerable<Type> additionalInterfaces)
	{
		Guard.ArgumentNotNull(interceptedType, "interceptedType");
		Guard.ArgumentNotNull(target, "target");
		Guard.ArgumentNotNull(interceptor, "interceptor");
		Guard.ArgumentNotNull(interceptionBehaviors, "interceptionBehaviors");
		Guard.ArgumentNotNull(additionalInterfaces, "additionalInterfaces");
		if (!interceptor.CanIntercept(interceptedType))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.InterceptionNotSupported, new object[1] { interceptedType.FullName }), "interceptedType");
		}
		List<IInterceptionBehavior> source = interceptionBehaviors.ToList();
		if (source.Where((IInterceptionBehavior ib) => ib == null).Count() > 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.NullBehavior), "interceptionBehaviors");
		}
		List<IInterceptionBehavior> list = source.Where((IInterceptionBehavior ib) => ib.WillExecute).ToList();
		List<Type> list2 = GetAllAdditionalInterfaces(list, additionalInterfaces).ToList();
		if (list.Count == 0 && list2.Count == 0)
		{
			return target;
		}
		IInterceptingProxy interceptingProxy = interceptor.CreateProxy(interceptedType, target, list2.ToArray());
		foreach (IInterceptionBehavior item in list)
		{
			interceptingProxy.AddInterceptionBehavior(item);
		}
		return interceptingProxy;
	}

	public static object ThroughProxy(Type interceptedType, object target, IInstanceInterceptor interceptor, IEnumerable<IInterceptionBehavior> interceptionBehaviors)
	{
		return ThroughProxyWithAdditionalInterfaces(interceptedType, target, interceptor, interceptionBehaviors, Type.EmptyTypes);
	}

	public static T NewInstanceWithAdditionalInterfaces<T>(ITypeInterceptor interceptor, IEnumerable<IInterceptionBehavior> interceptionBehaviors, IEnumerable<Type> additionalInterfaces, params object[] constructorParameters) where T : class
	{
		return (T)NewInstanceWithAdditionalInterfaces(typeof(T), interceptor, interceptionBehaviors, additionalInterfaces, constructorParameters);
	}

	public static T NewInstance<T>(ITypeInterceptor interceptor, IEnumerable<IInterceptionBehavior> interceptionBehaviors, params object[] constructorParameters) where T : class
	{
		return (T)NewInstanceWithAdditionalInterfaces(typeof(T), interceptor, interceptionBehaviors, Type.EmptyTypes, constructorParameters);
	}

	public static object NewInstanceWithAdditionalInterfaces(Type type, ITypeInterceptor interceptor, IEnumerable<IInterceptionBehavior> interceptionBehaviors, IEnumerable<Type> additionalInterfaces, params object[] constructorParameters)
	{
		Guard.ArgumentNotNull(type, "type");
		Guard.ArgumentNotNull(interceptor, "interceptor");
		Guard.ArgumentNotNull(interceptionBehaviors, "interceptionBehaviors");
		Guard.ArgumentNotNull(additionalInterfaces, "additionalInterfaces");
		if (!interceptor.CanIntercept(type))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.InterceptionNotSupported, new object[1] { type.FullName }), "type");
		}
		List<IInterceptionBehavior> source = interceptionBehaviors.ToList();
		if (source.Where((IInterceptionBehavior ib) => ib == null).Count() > 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.NullBehavior), "interceptionBehaviors");
		}
		IEnumerable<IInterceptionBehavior> enumerable = source.Where((IInterceptionBehavior ib) => ib.WillExecute);
		Type[] allAdditionalInterfaces = GetAllAdditionalInterfaces(enumerable, additionalInterfaces);
		IInterceptingProxy interceptingProxy = (IInterceptingProxy)Activator.CreateInstance(interceptor.CreateProxyType(type, allAdditionalInterfaces), constructorParameters);
		foreach (IInterceptionBehavior item in enumerable)
		{
			interceptingProxy.AddInterceptionBehavior(item);
		}
		return interceptingProxy;
	}

	public static object NewInstance(Type type, ITypeInterceptor interceptor, IEnumerable<IInterceptionBehavior> interceptionBehaviors, params object[] constructorParameters)
	{
		return NewInstanceWithAdditionalInterfaces(type, interceptor, interceptionBehaviors, Type.EmptyTypes, constructorParameters);
	}

	public static Type[] GetAllAdditionalInterfaces(IEnumerable<IInterceptionBehavior> interceptionBehaviors, IEnumerable<Type> additionalInterfaces)
	{
		IEnumerable<Type> first = interceptionBehaviors.SelectMany((IInterceptionBehavior ib) =>
		{
			if (ib == null)
			{
				throw new ArgumentException(Resources.ExceptionContainsNullElement, "interceptionBehaviors");
			}
			return CheckInterfaces(ib.GetRequiredInterfaces(), "interceptionBehaviors", (string error) => string.Format(CultureInfo.CurrentCulture, Resources.ExceptionRequiredInterfacesInvalid, new object[2]
			{
				error,
				ib.GetType().Name
			}));
		});
		IEnumerable<Type> second = CheckInterfaces(additionalInterfaces, "additionalInterfaces", (string error) => string.Format(CultureInfo.CurrentCulture, Resources.ExceptionAdditionalInterfacesInvalid, new object[1] { error }));
		return first.Concat(second).ToArray();
	}

	private static IEnumerable<Type> CheckInterfaces(IEnumerable<Type> interfaces, string argumentName, Func<string, string> messageFormatter)
	{
		if (interfaces == null)
		{
			throw new ArgumentException(messageFormatter(Resources.ExceptionNullInterfacesCollection));
		}
		return interfaces.Select((Type type) =>
		{
			if (type == null)
			{
				throw new ArgumentException(messageFormatter(Resources.ExceptionContainsNullElement), argumentName);
			}
			if (!type.IsInterface)
			{
				throw new ArgumentException(messageFormatter(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionTypeIsNotInterface, new object[1] { type.Name })), argumentName);
			}
			if (type.IsGenericTypeDefinition)
			{
				throw new ArgumentException(messageFormatter(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionTypeIsOpenGeneric, new object[1] { type.Name })), argumentName);
			}
			return type;
		});
	}
}
