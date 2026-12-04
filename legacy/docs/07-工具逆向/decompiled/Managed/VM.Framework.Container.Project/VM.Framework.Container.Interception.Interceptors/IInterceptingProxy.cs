using VM.Framework.Container.Interception.InterceptionBehaviors;

namespace VM.Framework.Container.Interception.Interceptors;

public interface IInterceptingProxy
{
	void AddInterceptionBehavior(IInterceptionBehavior interceptor);
}
