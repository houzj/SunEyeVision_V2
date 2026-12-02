using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Properties;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

public class VirtualMethodInterceptor : ITypeInterceptor, IInterceptor
{
	private static readonly Dictionary<GeneratedTypeKey, Type> DerivedClasses = new Dictionary<GeneratedTypeKey, Type>(new GeneratedTypeKey.GeneratedTypeKeyComparer());

	public bool CanIntercept(Type t)
	{
		Guard.ArgumentNotNull(t, "t");
		if (t.IsClass && (t.IsPublic || t.IsNestedPublic) && t.IsVisible)
		{
			return !t.IsSealed;
		}
		return false;
	}

	public IEnumerable<MethodImplementationInfo> GetInterceptableMethods(Type interceptedType, Type implementationType)
	{
		Guard.ArgumentNotNull(implementationType, "implementationType");
		return DoGetInterceptableMethods(implementationType);
	}

	private IEnumerable<MethodImplementationInfo> DoGetInterceptableMethods(Type implementationType)
	{
		Dictionary<MethodInfo, MethodInfo> dictionary = new Dictionary<MethodInfo, MethodInfo>();
		MethodInfo[] methods = implementationType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (MethodInfo methodInfo in methods)
		{
			if (MethodOverride.MethodCanBeIntercepted(methodInfo))
			{
				dictionary[methodInfo] = null;
			}
		}
		Type[] interfaces = implementationType.GetInterfaces();
		foreach (Type interfaceType in interfaces)
		{
			InterfaceMapping interfaceMap = implementationType.GetInterfaceMap(interfaceType);
			for (int j = 0; j < interfaceMap.InterfaceMethods.Length; j++)
			{
				if (dictionary.ContainsKey(interfaceMap.TargetMethods[j]))
				{
					dictionary[interfaceMap.TargetMethods[j]] = interfaceMap.InterfaceMethods[j];
				}
			}
		}
		foreach (KeyValuePair<MethodInfo, MethodInfo> item in dictionary)
		{
			yield return new MethodImplementationInfo(item.Value, item.Key);
		}
	}

	public Type CreateProxyType(Type t, params Type[] additionalInterfaces)
	{
		Guard.ArgumentNotNull(t, "t");
		Guard.ArgumentNotNull(additionalInterfaces, "additionalInterfaces");
		if (!CanIntercept(t))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.InterceptionNotSupported, new object[1] { t.Name }));
		}
		Type type = t;
		bool flag = false;
		if (t.IsGenericType)
		{
			type = t.GetGenericTypeDefinition();
			flag = true;
		}
		GeneratedTypeKey key = new GeneratedTypeKey(type, additionalInterfaces);
		Type value;
		lock (DerivedClasses)
		{
			if (!DerivedClasses.TryGetValue(key, out value))
			{
				value = new InterceptingClassGenerator(type, additionalInterfaces).GenerateType();
				DerivedClasses[key] = value;
			}
		}
		if (flag)
		{
			value = value.MakeGenericType(t.GetGenericArguments());
		}
		return value;
	}
}
