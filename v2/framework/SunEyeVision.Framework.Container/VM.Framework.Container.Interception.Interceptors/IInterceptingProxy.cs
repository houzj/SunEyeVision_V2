using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;

namespace SunEyeVision.Framework.Container.Interception.Interceptors;

public interface IInterceptingProxy
{
	void AddInterceptionBehavior(IInterceptionBehavior interceptor);
}
