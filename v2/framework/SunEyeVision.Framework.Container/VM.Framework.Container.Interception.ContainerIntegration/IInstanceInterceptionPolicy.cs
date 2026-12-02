using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public interface IInstanceInterceptionPolicy
{
	IInstanceInterceptor GetInterceptor(ref BuilderContext context);
}
