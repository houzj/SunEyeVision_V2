using System;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

internal sealed class FallbackServiceProvider : IServiceProvider
{
	private Dictionary<Type, object> fallbackServiceDict = new Dictionary<Type, object>();

	public object GetService(Type serviceType)
	{
		object value;
		lock (fallbackServiceDict)
		{
			if (!fallbackServiceDict.TryGetValue(serviceType, out value))
			{
				object[] customAttributes = serviceType.GetCustomAttributes(typeof(SDServiceAttribute), inherit: false);
				if (customAttributes.Length == 1)
				{
					SDServiceAttribute sDServiceAttribute = (SDServiceAttribute)customAttributes[0];
					if (sDServiceAttribute.FallbackImplementation != null)
					{
						value = Activator.CreateInstance(sDServiceAttribute.FallbackImplementation);
					}
				}
				fallbackServiceDict.Add(serviceType, value);
			}
		}
		return value;
	}
}
