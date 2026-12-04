using System;
using VM.Framework.Container.Interception.PolicyInjection.Pipeline;

namespace VM.Framework.Container.Interception.PolicyInjection.Policies;

public abstract class HandlerAttribute : Attribute
{
	public int Order { get; set; }

	public abstract ICallHandler CreateHandler(IUnityContainer container);
}
