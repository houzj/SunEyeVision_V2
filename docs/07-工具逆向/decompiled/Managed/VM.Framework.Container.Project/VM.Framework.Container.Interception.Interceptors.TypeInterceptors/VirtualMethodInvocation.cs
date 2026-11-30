using System;
using System.Collections.Generic;
using System.Reflection;
using VM.Framework.Container.Interception.PolicyInjection.Pipeline;
using VM.Framework.Container.Interception.Utilities;

namespace VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

public class VirtualMethodInvocation : IMethodInvocation
{
	private readonly ParameterCollection _inputs;

	private readonly ParameterCollection _arguments;

	private readonly Dictionary<string, object> _context;

	public IParameterCollection Inputs => _inputs;

	public IParameterCollection Arguments => _arguments;

	public IDictionary<string, object> InvocationContext => _context;

	public object Target { get; }

	public MethodBase MethodBase { get; }

	public VirtualMethodInvocation(object target, MethodBase targetMethod, params object[] parameterValues)
	{
		Guard.ArgumentNotNull(targetMethod, "targetMethod");
		Target = target;
		MethodBase = targetMethod;
		_context = new Dictionary<string, object>();
		ParameterInfo[] parameters = targetMethod.GetParameters();
		_arguments = new ParameterCollection(parameterValues, parameters, (ParameterInfo param) => true);
		_inputs = new ParameterCollection(parameterValues, parameters, (ParameterInfo param) => !param.IsOut);
	}

	public IMethodReturn CreateMethodReturn(object returnValue, params object[] outputs)
	{
		return new VirtualMethodReturn(this, returnValue, outputs);
	}

	public IMethodReturn CreateExceptionMethodReturn(Exception ex)
	{
		return new VirtualMethodReturn(this, ex);
	}
}
