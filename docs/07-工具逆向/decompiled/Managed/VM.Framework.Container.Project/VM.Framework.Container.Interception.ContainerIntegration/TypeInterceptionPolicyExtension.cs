using VM.Framework.Container.Builder;
using VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

namespace VM.Framework.Container.Interception.ContainerIntegration;

public static class TypeInterceptionPolicyExtension
{
	public static ITypeInterceptor GetInterceptor(this ITypeInterceptionPolicy policy, ref BuilderContext context)
	{
		return policy.GetInterceptor(context.Container);
	}
}
