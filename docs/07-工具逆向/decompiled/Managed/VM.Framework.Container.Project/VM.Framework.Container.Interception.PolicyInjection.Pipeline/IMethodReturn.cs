using System;
using System.Collections.Generic;

namespace VM.Framework.Container.Interception.PolicyInjection.Pipeline;

public interface IMethodReturn
{
	IParameterCollection Outputs { get; }

	object ReturnValue { get; set; }

	Exception Exception { get; set; }

	IDictionary<string, object> InvocationContext { get; }
}
