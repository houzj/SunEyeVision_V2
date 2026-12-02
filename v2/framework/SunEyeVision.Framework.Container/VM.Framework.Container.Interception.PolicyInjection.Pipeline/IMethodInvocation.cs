using System;
using System.Collections.Generic;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;

public interface IMethodInvocation
{
	IParameterCollection Inputs { get; }

	IParameterCollection Arguments { get; }

	IDictionary<string, object> InvocationContext { get; }

	object Target { get; }

	MethodBase MethodBase { get; }

	IMethodReturn CreateMethodReturn(object returnValue, params object[] outputs);

	IMethodReturn CreateExceptionMethodReturn(Exception ex);
}
