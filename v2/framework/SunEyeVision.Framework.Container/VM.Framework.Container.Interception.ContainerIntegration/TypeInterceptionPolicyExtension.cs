using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public static class TypeInterceptionPolicyExtension
{
	public static ITypeInterceptor GetInterceptor(this ITypeInterceptionPolicy policy, ref BuilderContext context)
	{
		return policy.GetInterceptor(context.Container);
	}
}
