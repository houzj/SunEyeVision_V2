using System;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using System.Security;
using System.Security.Permissions;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;
using SunEyeVision.Framework.Container.Interception.Properties;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

[SecurityCritical]
[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.Infrastructure)]
public class InterceptingRealProxy : RealProxy, IRemotingTypeInfo, IInterceptingProxy
{
	private readonly InterceptionBehaviorPipeline _interceptorsPipeline = new InterceptionBehaviorPipeline();

	private readonly ReadOnlyCollection<Type> _additionalInterfaces;

	public object Target { get; }

	public string TypeName
	{
		[SecurityCritical]
		get;
		[SecurityCritical]
		set;
	}

	public InterceptingRealProxy(object target, Type classToProxy, params Type[] additionalInterfaces)
		: base(classToProxy)
	{
		Guard.ArgumentNotNull(target, "target");
		Target = target;
		_additionalInterfaces = CheckAdditionalInterfaces(additionalInterfaces);
		TypeName = target.GetType().FullName;
	}

	private static ReadOnlyCollection<Type> CheckAdditionalInterfaces(Type[] interfaces)
	{
		return new ReadOnlyCollection<Type>(interfaces);
	}

	[SecuritySafeCritical]
	public void AddInterceptionBehavior(IInterceptionBehavior interceptor)
	{
		Guard.ArgumentNotNull(interceptor, "interceptor");
		_interceptorsPipeline.Add(interceptor);
	}

	[SecurityCritical]
	public bool CanCastTo(Type fromType, object o)
	{
		Guard.ArgumentNotNull(fromType, "fromType");
		Guard.ArgumentNotNull(o, "o");
		if (fromType == typeof(IInterceptingProxy))
		{
			return true;
		}
		if (fromType.IsAssignableFrom(o.GetType()))
		{
			return true;
		}
		foreach (Type additionalInterface in _additionalInterfaces)
		{
			if (fromType.IsAssignableFrom(additionalInterface))
			{
				return true;
			}
		}
		return false;
	}

	[SecurityCritical]
	public override IMessage Invoke(IMessage msg)
	{
		Guard.ArgumentNotNull(msg, "msg");
		IMethodCallMessage callMessage = (IMethodCallMessage)msg;
		if (callMessage.MethodBase.DeclaringType == typeof(IInterceptingProxy))
		{
			return HandleInterceptingProxyMethod(callMessage);
		}
		TransparentProxyMethodInvocation invocation = new TransparentProxyMethodInvocation(callMessage, Target);
		return ((TransparentProxyMethodReturn)_interceptorsPipeline.Invoke(invocation, (IMethodInvocation input, GetNextInterceptionBehaviorDelegate getNext) =>
		{
			if (callMessage.MethodBase.DeclaringType.IsAssignableFrom(Target.GetType()))
			{
				try
				{
					object returnValue = callMessage.MethodBase.Invoke(Target, invocation.Arguments);
					return input.CreateMethodReturn(returnValue, invocation.Arguments);
				}
				catch (TargetInvocationException ex)
				{
					return input.CreateExceptionMethodReturn(ex.InnerException);
				}
			}
			return input.CreateExceptionMethodReturn(new InvalidOperationException(Resources.ExceptionAdditionalInterfaceNotImplemented));
		})).ToMethodReturnMessage();
	}

	private IMessage HandleInterceptingProxyMethod(IMethodCallMessage callMessage)
	{
		string methodName = callMessage.MethodName;
		if (methodName == "AddInterceptionBehavior")
		{
			return ExecuteAddInterceptionBehavior(callMessage);
		}
		throw new InvalidOperationException();
	}

	private IMessage ExecuteAddInterceptionBehavior(IMethodCallMessage callMessage)
	{
		IInterceptionBehavior interceptor = (IInterceptionBehavior)callMessage.InArgs[0];
		AddInterceptionBehavior(interceptor);
		return new ReturnMessage(null, new object[0], 0, callMessage.LogicalCallContext, callMessage);
	}
}
