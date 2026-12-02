using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Security.Permissions;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

[SecurityCritical]
[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.Infrastructure)]
internal class TransparentProxyMethodReturn : IMethodReturn
{
	private readonly IMethodCallMessage _callMessage;

	private readonly ParameterCollection _outputs;

	private readonly IDictionary<string, object> _invocationContext;

	private readonly object[] _arguments;

	private object _returnValue;

	private Exception _exception;

	public IParameterCollection Outputs
	{
		[SecuritySafeCritical]
		get
		{
			return _outputs;
		}
	}

	public object ReturnValue
	{
		[SecuritySafeCritical]
		get
		{
			return _returnValue;
		}
		[SecuritySafeCritical]
		set
		{
			_returnValue = value;
		}
	}

	public Exception Exception
	{
		[SecuritySafeCritical]
		get
		{
			return _exception;
		}
		[SecuritySafeCritical]
		set
		{
			_exception = value;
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

	public TransparentProxyMethodReturn(IMethodCallMessage callMessage, object returnValue, object[] arguments, IDictionary<string, object> invocationContext)
	{
		_callMessage = callMessage;
		_invocationContext = invocationContext;
		_arguments = arguments;
		_returnValue = returnValue;
		_outputs = new TransparentProxyOutputParameterCollection(callMessage, arguments);
	}

	public TransparentProxyMethodReturn(Exception ex, IMethodCallMessage callMessage, IDictionary<string, object> invocationContext)
	{
		_callMessage = callMessage;
		_invocationContext = invocationContext;
		_exception = ex;
		_arguments = new object[0];
		_outputs = new ParameterCollection(_arguments, new ParameterInfo[0], (ParameterInfo pi) => false);
	}

	[SecurityCritical]
	public IMethodReturnMessage ToMethodReturnMessage()
	{
		if (_exception == null)
		{
			return new ReturnMessage(_returnValue, _arguments, _arguments.Length, _callMessage.LogicalCallContext, _callMessage);
		}
		return new ReturnMessage(_exception, _callMessage);
	}
}
