using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

public class TransparentProxyInterceptor : IInstanceInterceptor, IInterceptor
{
	public bool CanIntercept(Type t)
	{
		Guard.ArgumentNotNull(t, "t");
		if (!typeof(MarshalByRefObject).IsAssignableFrom(t))
		{
			return t.IsInterface;
		}
		return true;
	}

	public IEnumerable<MethodImplementationInfo> GetInterceptableMethods(Type interceptedType, Type implementationType)
	{
		if (typeof(MarshalByRefObject).IsAssignableFrom(implementationType))
		{
			return GetMBROMethods(implementationType);
		}
		return GetImplementedInterfaceMethods(implementationType);
	}

	private static IEnumerable<MethodImplementationInfo> GetMBROMethods(Type t)
	{
		Dictionary<MethodInfo, bool> haveSeenMethod = new Dictionary<MethodInfo, bool>();
		foreach (MethodImplementationInfo implementedInterfaceMethod in GetImplementedInterfaceMethods(t))
		{
			haveSeenMethod[implementedInterfaceMethod.ImplementationMethodInfo] = true;
			yield return implementedInterfaceMethod;
		}
		MethodInfo[] methods = t.GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			if (IsNotSystemMethod(methodInfo) && !haveSeenMethod.ContainsKey(methodInfo))
			{
				yield return new MethodImplementationInfo(null, methodInfo);
			}
		}
	}

	private static IEnumerable<MethodImplementationInfo> GetImplementedInterfaceMethods(Type t)
	{
		Type[] interfaces = t.GetInterfaces();
		foreach (Type interfaceType in interfaces)
		{
			InterfaceMapping mapping = t.GetInterfaceMap(interfaceType);
			int i2 = 0;
			while (i2 < mapping.InterfaceMethods.Length)
			{
				yield return new MethodImplementationInfo(mapping.InterfaceMethods[i2], mapping.TargetMethods[i2]);
				int num = i2 + 1;
				i2 = num;
			}
		}
	}

	private static bool IsNotSystemMethod(MethodInfo method)
	{
		if (method.DeclaringType != typeof(MarshalByRefObject))
		{
			return method.DeclaringType != typeof(object);
		}
		return false;
	}

	[SecuritySafeCritical]
	public IInterceptingProxy CreateProxy(Type t, object target, params Type[] additionalInterfaces)
	{
		Guard.ArgumentNotNull(t, "t");
		Guard.ArgumentNotNull(target, "target");
		return (IInterceptingProxy)new InterceptingRealProxy(target, t, additionalInterfaces).GetTransparentProxy();
	}
}
