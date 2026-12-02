using System;
using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;
using SunEyeVision.Framework.Container.Interception.Interceptors;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Policies;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection;

public class PolicyInjectionBehavior : IInterceptionBehavior
{
	private readonly PipelineManager _pipelineManager;

	public bool WillExecute => _pipelineManager != null;

	public PolicyInjectionBehavior(PipelineManager pipelineManager)
	{
		_pipelineManager = pipelineManager;
	}

	[InjectionConstructor]
	public PolicyInjectionBehavior(CurrentInterceptionRequest interceptionRequest, InjectionPolicy[] policies, IUnityContainer container)
	{
		Guard.ArgumentNotNull(interceptionRequest, "interceptionRequest");
		PolicySet policySet = new PolicySet(policies);
		bool flag = false;
		PipelineManager pipelineManager = new PipelineManager();
		foreach (MethodImplementationInfo interceptableMethod in interceptionRequest.Interceptor.GetInterceptableMethods(interceptionRequest.TypeToIntercept, interceptionRequest.ImplementationType))
		{
			bool flag2 = pipelineManager.InitializePipeline(interceptableMethod, policySet.GetHandlersFor(interceptableMethod, container));
			flag |= flag2;
		}
		_pipelineManager = (flag ? pipelineManager : null);
	}

	public IMethodReturn Invoke(IMethodInvocation input, GetNextInterceptionBehaviorDelegate getNext)
	{
		Guard.ArgumentNotNull(input, "input");
		Guard.ArgumentNotNull(getNext, "getNext");
		return GetPipeline(input.MethodBase).Invoke(input, (IMethodInvocation policyInjectionInput, GetNextHandlerDelegate policyInjectionInputGetNext) =>
		{
			try
			{
				return getNext()(policyInjectionInput, getNext);
			}
			catch (TargetInvocationException ex)
			{
				return policyInjectionInput.CreateExceptionMethodReturn(ex.InnerException);
			}
		});
	}

	private HandlerPipeline GetPipeline(MethodBase method)
	{
		return _pipelineManager.GetPipeline(method);
	}

	public IEnumerable<Type> GetRequiredInterfaces()
	{
		return Type.EmptyTypes;
	}
}
