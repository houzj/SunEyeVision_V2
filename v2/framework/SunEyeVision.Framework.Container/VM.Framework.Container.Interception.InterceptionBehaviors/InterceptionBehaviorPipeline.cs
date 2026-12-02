using System;
using System.Collections.Generic;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;

namespace SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;

public class InterceptionBehaviorPipeline
{
	private readonly List<IInterceptionBehavior> _interceptionBehaviors;

	public int Count => _interceptionBehaviors.Count;

	public InterceptionBehaviorPipeline()
	{
		_interceptionBehaviors = new List<IInterceptionBehavior>();
	}

	public InterceptionBehaviorPipeline(IEnumerable<IInterceptionBehavior> interceptionBehaviors)
	{
		_interceptionBehaviors = new List<IInterceptionBehavior>(interceptionBehaviors ?? throw new ArgumentNullException("interceptionBehaviors"));
	}

	public IMethodReturn Invoke(IMethodInvocation input, InvokeInterceptionBehaviorDelegate target)
	{
		if (_interceptionBehaviors.Count == 0)
		{
			return target(input, null);
		}
		int interceptorIndex = 0;
		return _interceptionBehaviors[0].Invoke(input, () =>
		{
			int num = interceptorIndex + 1;
			interceptorIndex = num;
			return (interceptorIndex < _interceptionBehaviors.Count) ? new InvokeInterceptionBehaviorDelegate(_interceptionBehaviors[interceptorIndex].Invoke) : target;
		});
	}

	public void Add(IInterceptionBehavior interceptionBehavior)
	{
		_interceptionBehaviors.Add(interceptionBehavior ?? throw new ArgumentNullException("interceptionBehavior"));
	}
}
