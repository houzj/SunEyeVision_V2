using VM.Framework.Container.Interception.PolicyInjection.Pipeline;

namespace VM.Framework.Container.Interception.InterceptionBehaviors;

public delegate IMethodReturn InvokeInterceptionBehaviorDelegate(IMethodInvocation input, GetNextInterceptionBehaviorDelegate getNext);
