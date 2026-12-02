using System;
using System.Collections.Generic;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;

namespace SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;

public interface IInterceptionBehavior
{
	bool WillExecute { get; }

	IMethodReturn Invoke(IMethodInvocation input, GetNextInterceptionBehaviorDelegate getNext);

	IEnumerable<Type> GetRequiredInterfaces();
}
