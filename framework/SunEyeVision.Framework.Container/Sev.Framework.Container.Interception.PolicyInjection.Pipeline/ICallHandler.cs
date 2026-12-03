namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;

public interface ICallHandler
{
	int Order { get; set; }

	IMethodReturn Invoke(IMethodInvocation input, GetNextHandlerDelegate getNext);
}
