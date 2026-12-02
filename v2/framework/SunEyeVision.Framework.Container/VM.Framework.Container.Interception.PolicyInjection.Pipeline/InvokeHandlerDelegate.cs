namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;

public delegate IMethodReturn InvokeHandlerDelegate(IMethodInvocation input, GetNextHandlerDelegate getNext);
