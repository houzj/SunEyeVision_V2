using System;
using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

public class InterfaceInterceptor : IInstanceInterceptor, IInterceptor
{
	private static readonly Dictionary<GeneratedTypeKey, Type> InterceptorClasses = new Dictionary<GeneratedTypeKey, Type>(new GeneratedTypeKey.GeneratedTypeKeyComparer());

	public bool CanIntercept(Type t)
	{
		Guard.ArgumentNotNull(t, "t");
		return t.IsInterface;
	}

	public IEnumerable<MethodImplementationInfo> GetInterceptableMethods(Type interceptedType, Type implementationType)
	{
		Guard.ArgumentNotNull(interceptedType, "interceptedType");
		Guard.ArgumentNotNull(implementationType, "implementationType");
		return DoGetInterceptableMethods(interceptedType, implementationType);
	}

	private IEnumerable<MethodImplementationInfo> DoGetInterceptableMethods(Type interceptedType, Type implementationType)
	{
		if (interceptedType.IsInterface && implementationType.IsInterface && interceptedType.IsAssignableFrom(implementationType))
		{
			MethodInfo[] methods = interceptedType.GetMethods();
			int i = 0;
			while (i < methods.Length)
			{
				yield return new MethodImplementationInfo(methods[i], methods[i]);
				int num = i + 1;
				i = num;
			}
		}
		else
		{
			InterfaceMapping mapping = implementationType.GetInterfaceMap(interceptedType);
			int i = 0;
			while (i < mapping.InterfaceMethods.Length)
			{
				yield return new MethodImplementationInfo(mapping.InterfaceMethods[i], mapping.TargetMethods[i]);
				int num = i + 1;
				i = num;
			}
		}
		Type[] interfaces = interceptedType.GetInterfaces();
		foreach (Type interceptedType2 in interfaces)
		{
			foreach (MethodImplementationInfo item in DoGetInterceptableMethods(interceptedType2, implementationType))
			{
				yield return item;
			}
		}
	}

	public IInterceptingProxy CreateProxy(Type t, object target, params Type[] additionalInterfaces)
	{
		Guard.ArgumentNotNull(t, "t");
		Guard.ArgumentNotNull(additionalInterfaces, "additionalInterfaces");
		Type type = t;
		bool flag = false;
		if (t.IsGenericType)
		{
			type = t.GetGenericTypeDefinition();
			flag = true;
		}
		GeneratedTypeKey key = new GeneratedTypeKey(type, additionalInterfaces);
		Type value;
		lock (InterceptorClasses)
		{
			if (!InterceptorClasses.TryGetValue(key, out value))
			{
				value = new InterfaceInterceptorClassGenerator(type, additionalInterfaces).CreateProxyType();
				InterceptorClasses[key] = value;
			}
		}
		if (flag)
		{
			value = value.MakeGenericType(t.GetGenericArguments());
		}
		return (IInterceptingProxy)value.GetConstructors()[0].Invoke(new object[2] { target, t });
	}
}
