using System;
using System.Runtime.Remoting.Proxies;

namespace SunEyeVision.Controls.Interface.CustomAttribute;

public class LazyLoadAttribute : ProxyAttribute
{
	public override MarshalByRefObject CreateInstance(Type serverType)
	{
		AopProxy aopProxy = new AopProxy(serverType, base.CreateInstance(serverType));
		return aopProxy.GetTransparentProxy() as MarshalByRefObject;
	}
}
