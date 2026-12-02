using System;
using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

public class VirtualMethodReturn : IMethodReturn
{
	private readonly ParameterCollection _outputs;

	public IParameterCollection Outputs => _outputs;

	public object ReturnValue { get; set; }

	public Exception Exception { get; set; }

	public IDictionary<string, object> InvocationContext { get; }

	public VirtualMethodReturn(IMethodInvocation originalInvocation, object returnValue, object[] arguments)
	{
		Guard.ArgumentNotNull(originalInvocation, "originalInvocation");
		InvocationContext = originalInvocation.InvocationContext;
		ReturnValue = returnValue;
		_outputs = new ParameterCollection(arguments, originalInvocation.MethodBase.GetParameters(), (ParameterInfo pi) => pi.ParameterType.IsByRef);
	}

	public VirtualMethodReturn(IMethodInvocation originalInvocation, Exception exception)
	{
		Guard.ArgumentNotNull(originalInvocation, "originalInvocation");
		InvocationContext = originalInvocation.InvocationContext;
		Exception = exception;
		_outputs = new ParameterCollection(new object[0], new ParameterInfo[0], delegate
		{
			return false;
		});
	}
}
