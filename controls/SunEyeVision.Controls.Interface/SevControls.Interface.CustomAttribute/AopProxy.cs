using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Activation;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using System.Runtime.Remoting.Services;

namespace SunEyeVision.Controls.Interface.CustomAttribute;

public class AopProxy : RealProxy
{
	private MarshalByRefObject _target = null;

	private List<string> ExcutedPropertyNames = new List<string>();

	public AopProxy(Type serverType, MarshalByRefObject target)
		: base(serverType)
	{
		_target = target;
	}

	public override IMessage Invoke(IMessage msg)
	{
		if (msg != null)
		{
			if (msg is IConstructionCallMessage)
			{
				IConstructionCallMessage ctorMsg = msg as IConstructionCallMessage;
				RealProxy realProxy = RemotingServices.GetRealProxy(_target);
				realProxy.InitializeServerObject(ctorMsg);
				return EnterpriseServicesHelper.CreateConstructionReturnMessage(ctorMsg, (MarshalByRefObject)GetTransparentProxy());
			}
			IMethodCallMessage methodCallMessage = msg as IMethodCallMessage;
			object[] args = methodCallMessage.Args;
			if (methodCallMessage.MethodName.StartsWith("get_") && args.Length == 0)
			{
				string text = methodCallMessage.MethodName.Substring(4);
				PropertyInfo property = methodCallMessage.MethodBase.ReflectedType.GetProperty(text);
				if (property.IsDefined(typeof(LazyLoadPropertyAttribute), inherit: false) && !ExcutedPropertyNames.Contains(text))
				{
					ExcutedPropertyNames.Add(text);
					LazyLoadPropertyAttribute lazyLoadPropertyAttribute = property.GetCustomAttributes(typeof(LazyLoadPropertyAttribute), inherit: false)[0] as LazyLoadPropertyAttribute;
					MethodInfo method = GetProxiedType().GetMethod(lazyLoadPropertyAttribute.LoadMethodName, BindingFlags.Instance | BindingFlags.NonPublic);
					method.Invoke(_target, null);
				}
			}
			return RemotingServices.ExecuteMessage(_target, methodCallMessage);
		}
		return msg;
	}
}
