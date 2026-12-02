using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Security.Permissions;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

[SecurityCritical]
[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.Infrastructure)]
public sealed class TransparentProxyMethodInvocation : IMethodInvocation
{
	private readonly IMethodCallMessage _callMessage;

	private readonly TransparentProxyInputParameterCollection _inputParams;

	private readonly ParameterCollection _allParams;

	private readonly Dictionary<string, object> _invocationContext;

	private readonly object _target;

	private readonly object[] _arguments;

	public IParameterCollection Inputs
	{
		[SecuritySafeCritical]
		get
		{
			return _inputParams;
		}
	}

	IParameterCollection IMethodInvocation.Arguments
	{
		[SecuritySafeCritical]
		get
		{
			return _allParams;
		}
	}

	public IDictionary<string, object> InvocationContext
	{
		[SecuritySafeCritical]
		get
		{
			return _invocationContext;
		}
	}

	public object Target
	{
		[SecuritySafeCritical]
		get
		{
			return _target;
		}
	}

	public MethodBase MethodBase
	{
		[SecuritySafeCritical]
		get
		{
			return _callMessage.MethodBase;
		}
	}

	internal object[] Arguments => _arguments;

	public TransparentProxyMethodInvocation(IMethodCallMessage callMessage, object target)
	{
		Guard.ArgumentNotNull(callMessage, "callMessage");
		_callMessage = callMessage;
		_invocationContext = new Dictionary<string, object>();
		_target = target;
		_arguments = callMessage.Args;
		_inputParams = new TransparentProxyInputParameterCollection(callMessage, _arguments);
		_allParams = new ParameterCollection(_arguments, callMessage.MethodBase.GetParameters(), (ParameterInfo info) => true);
	}

	[SecuritySafeCritical]
	public IMethodReturn CreateMethodReturn(object returnValue, params object[] outputs)
	{
		return new TransparentProxyMethodReturn(_callMessage, returnValue, outputs, _invocationContext);
	}

	[SecuritySafeCritical]
	public IMethodReturn CreateExceptionMethodReturn(Exception ex)
	{
		return new TransparentProxyMethodReturn(ex, _callMessage, _invocationContext);
	}
}
