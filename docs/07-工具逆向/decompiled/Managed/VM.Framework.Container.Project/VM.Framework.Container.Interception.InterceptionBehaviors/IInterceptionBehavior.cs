using System;
using System.Collections.Generic;
using VM.Framework.Container.Interception.PolicyInjection.Pipeline;

namespace VM.Framework.Container.Interception.InterceptionBehaviors;

public interface IInterceptionBehavior
{
	bool WillExecute { get; }

	IMethodReturn Invoke(IMethodInvocation input, GetNextInterceptionBehaviorDelegate getNext);

	IEnumerable<Type> GetRequiredInterfaces();
}
